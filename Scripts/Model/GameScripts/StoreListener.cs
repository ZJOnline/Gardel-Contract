using GPCommon;
using GPPlatform;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

public class StoreListener : IStoreListener
{
    public static string serverIndex = string.Empty;
    public const string PayChanelApple = "APPLE";
    public const string PayChanelGoogle = "GOOGLE";
    private IStoreController _controller;
    private IExtensionProvider _extensions;
    public Action<int, int> OnPurchaseWillComplete; // config id, product id
    public Action<string> OnPurchaseComplete; // 
    public Action<Product, PurchaseFailureReason> OnPurchaseFailedAction;
    public Action<CreatePayOrder.Output> CreatePayOrderFailed;
    public Action ReportFailed;
    public IStoreController Controller { get => _controller; set => _controller = value; }
    private string _curChannel;
    private Dictionary<int, string> _recharges;
    private Action<InitializationFailureReason> _failCall;
    private Action _successCall;
    private ConfigurationBuilder _builder;
    private Dictionary<string, Product> productDic = new Dictionary<string, Product>();

    public string GetLocalStr(string productId)
    {
        if (productDic.ContainsKey(productId))
        {
            return productDic[productId].metadata.localizedPriceString;
        }
        return string.Empty;
    }

    public StoreListener(Dictionary<int, string> recharges, Action<InitializationFailureReason> failCall, Action successCall)
    {
        _failCall = failCall;
        _successCall = successCall;
        _recharges = recharges;
        _builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        string storeName = "";
        if (ApplicationUtils.Platform == RuntimePlatform.Android)
        {
            _curChannel = PayChanelGoogle;
            storeName = GooglePlay.Name;
        }
        else
        {
            _curChannel = PayChanelApple;
            storeName = AppleAppStore.Name;
        }
        foreach (var item in recharges)
        {
            var ids = new IDs { { item.Value, storeName } };
            if (ids != null)
            {
                _builder.AddProduct(item.Value, ProductType.Consumable, ids);
            }
        }
        UnityPurchasing.Initialize(this, _builder);
    }

    public void Restore()
    {
        if (_builder!=null)
        {
            UnityPurchasing.Initialize(this, _builder);
        }
    }

    public void OnInitializeFailed(InitializationFailureReason error)
    {
        _failCall?.Invoke(error);
        Debug.LogError("RechargeManager::OnInitializeFailed " + error.ToString());
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
    {
        //UnityEngine.Purchasing.Security.AppleInAppPurchaseReceipt
        //UnityEngine.Purchasing.Security.GooglePlayReceipt
        Debug.Log($"RechargeManager::ProcessPurchase transactionID:{e.purchasedProduct.transactionID}");
        VerifyOrderToConfirm(e.purchasedProduct);
        return PurchaseProcessingResult.Pending;
    }

    public void OnPurchaseFailed(Product i, PurchaseFailureReason p)
    {
        Debug.LogWarning($"RechargeManager::OnPurchaseFailed PurchaseFailureReason:{p}");
        OnPurchaseFailedAction?.Invoke(i, p);
    }

    private IAppleExtensions m_AppleExtensions;
    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        _controller = controller;
        _extensions = extensions;
        Debug.Log($"RechargeManager::OnInitialized controller:{controller} extensions:{extensions}");
        foreach (var product in controller.products.all)
        {
            string productId = product.definition.id;
            if (!productDic.ContainsKey(productId))
            {
                productDic.Add(product.definition.id, product);
            }
            if (DebugConsole.NeedToLog)
            {
                Debug.Log(
                    $"Add product from store, productId:{productId} name:{product.metadata.localizedTitle} price:{product.metadata.localizedPriceString}");
            }
        }
        _successCall?.Invoke();
    }
    private int ConvertProductInt(string productIdStr)
    {
        try
        {
            return int.Parse(productIdStr);
        }
        catch (Exception e)
        {
            throw new Exception($"GameIAPController::ConvertProductInt:{productIdStr} convert to int failed!");
        }
    }
    public async void VerifyOrderToConfirm(Product product)
    {
        string productId = product.definition.id;

        if (!product.hasReceipt)
        {
            Debug.LogError(
                $"ProcessPurchase::product has no receipt! payChannel:{_curChannel} productId:{productId} transactionId:{product.transactionID}");
            return;
        }
        Debug.Log(product.receipt);
        var config = _recharges.ContainsValue(productId);
        if (config == false)
        {
            Debug.LogError($"ProcessPurchase::Code not found! productId:{productId} channel:{_curChannel}");
            return;
        }
        var productUid = productId;
        // OnPurchaseWillComplete?.Invoke(config.Id, productId);
        var index = -1;
        int.TryParse(serverIndex, out index);
        if (index == -1)
        {
            Debug.LogError($"ProcessPurchase::serverIndex {serverIndex} error!");
        }
        var order = await PlatformInterface.CreatePayOrder(SDKManager.AccountInfo.UserId, productUid, _curChannel,
            index, SDKManager.SourceId, SystemInfo.deviceModel);

        if (!order.IsSuccess())
        {
            CreatePayOrderFailed?.Invoke(order);
            Debug.LogError(
                $"ProcessPurchase::CreatePayOrder failed! productId:{productId} channel:{_curChannel}");
            return;
        }

        ReportPayOrder.Output result;
        if (_curChannel == PayChanelApple)
        {
            string receipt = null;
            try
            {
                var receiptJson = JObject.Parse(product.receipt);
                receipt = receiptJson["Payload"].ToString();
                ////iOS developerPayload use extensions.GetExtension<IAppleExtensions>().SetApplicationUsername(hashedUsername);
            }
            catch (Exception e)
            {
                Debug.LogException(e);

                Debug.LogError(
                    $"ProcessPurchase::parse receipt error, channel:{_curChannel} product.receipt:{product.receipt}");
                return;
            }


            result = await PlatformInterface.ReportPayOrder(order.order_uid, _curChannel, receipt, null,
                null);
        }
        else if (_curChannel == PayChanelGoogle)
        {
            string signature = null;
            string purchaseData = null;

            try
            {
                var receiptJson = JObject.Parse(product.receipt);
                var payload = JObject.Parse(receiptJson["Payload"].ToString());

                // A signature for the json parameter, as provided by Google; INAPP_DATA_SIGNATURE
                signature = payload["signature"].ToString();

                // A JSON encoded string provided by Google; INAPP_PURCHASE_DATA
                purchaseData = payload["json"].ToString();
                //JObject.Parse(purchaseData)["developerPayload"]
            }
            catch (Exception e)
            {
                Debug.LogException(e);

                Debug.LogError(
                    $"ProcessPurchase::parse receipt error, channel:{_curChannel} product.receipt:{product.receipt}");
                return;
            }
            result = await PlatformInterface.ReportPayOrder(order.order_uid, _curChannel, null,
                purchaseData, signature);
        }
        else
        {
            Debug.LogError($"ProcessPurchase::not supported playChannel: {_curChannel}");
            return;
        }

        // 上报订单接口只会成功，然后平台会去校验，如果订单失败则不会重新拉起
        if (result.IsSuccess())
        {
            _controller.ConfirmPendingPurchase(product);
            OnPurchaseComplete?.Invoke(productId);
            Debug.Log($"ProcessPurchase::Confirmed! {productId}");
        }
        else
        {
            ReportFailed?.Invoke();
        }
    }

}
