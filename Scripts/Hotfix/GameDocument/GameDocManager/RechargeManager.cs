using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using GameClass;
using GPCommon;
using GPPlatform;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Purchasing;

namespace ETHotfix.GameManager
{
    public class RechargeClientInfo
    {
        public int RechargeId;
        public string ImagRes;
        //public string AndroidProductid;
        //public string iOSProductid;
        public int SimulatePayNum;
        public int rechargeAmount;           //充值金额
        public int NumberOfDiamonds;         //钻石数量
        public int giveVipExp;               //vip经验
        public int GiftDiamonds;             //赠送钻石
        public bool recommend;                 //是否推荐
        public bool purchaseLimit;             //是否限购
        public DateTime beginTime;                //开始时间
        public DateTime endTime;                  //结束时间
        public bool soldOut;					//是否售罄
        public int rechargeType;                ////0固定充值 1活动充值
        public int rechargeAmountName;
        public int rechargeProductId;
        private RechargeInfo rechargeInfo;
        private Recharge rechargeConfig;
        public RechargeClientInfo(RechargeInfo rechargeInfo, Recharge rechargeConfig, RechargeProduct rechargeProduct)
        {
            this.rechargeInfo = rechargeInfo;
            this.rechargeConfig = rechargeConfig;
            RechargeId = rechargeInfo.Id;
            rechargeAmount = rechargeInfo.RechargeAmount;
            NumberOfDiamonds = rechargeInfo.NumberOfDiamonds;
            giveVipExp = rechargeInfo.GiveVipExp;
            rechargeType = rechargeInfo.RechargeType;
            GiftDiamonds = rechargeInfo.GiftDiamonds;
            recommend = rechargeInfo.Recommend;
            purchaseLimit = rechargeInfo.PurchaseLimit;
            beginTime = CommonTools.SecTimestampToDateTime((int)rechargeInfo.BeginTime);
            endTime = CommonTools.SecTimestampToDateTime((int)rechargeInfo.EndTime);
            soldOut = rechargeInfo.SoldOut;
            ImagRes = rechargeConfig.icon;
            rechargeProductId = rechargeProduct.id;
            //iOSProductid = rechargeProduct.iosproductid;
            //AndroidProductid = rechargeProduct.googleproductid;
            SimulatePayNum = rechargeConfig.rechargeamount2;
            rechargeAmountName = rechargeConfig.rechargeamount;

        }
    }

    public class RechargeManager : GameDocManagerBase
    {
        public static bool isQuery = true;

        private MultiKeyDictionary<RechargeProduct> rechargeProductConfigs;
        private MultiKeyDictionary<Recharge> rechargeConfigs => GameDoc.ExcelLoader.GetExcelData<Recharge>();
        public StoreListener storeListener;
        private bool _initSucess;
        private InitializationFailureReason _failureReason;

        public List<RechargeClientInfo> RechargeClientInfos;

        private Dictionary<int, string> recharges;

        private string CurProductId;

        public delegate void OnRechargeUpdateHandle();
        public event OnRechargeUpdateHandle OnRechargeUpdate;

        public int RechargeRatio = 10;

        protected override void OnInit()
        {
            RechargeClientInfos = new List<RechargeClientInfo>();
            rechargeProductConfigs = GameDoc.ExcelLoader.GetExcelData<RechargeProduct>();
            recharges = new Dictionary<int, string>();
            foreach (var item in rechargeProductConfigs.ToList())
            {
                if (ApplicationUtils.Platform == RuntimePlatform.Android)
                {
                    if (!item.googleproductid.IsNullOrEmpty())
                    {
                        recharges.Add(item.id, item.googleproductid);
                    }
                }
                else
                {
                    if (!item.iosproductid.IsNullOrEmpty())
                    {
                        recharges.Add(item.id, item.iosproductid);
                    }
                }

                //RechargeClientInfos.Add(new RechargeClientInfo(item));//与服务器调试后需删除
            }

        }

        //登录成功后才初始化 
        public void InitStore()
        {
            switch (Defines.channelType)
            {
                case GameClass.ChannelType.Firebase:
                    if (storeListener == null)
                    {
                        Debug.Log("new StoreListener ");
                        storeListener = new StoreListener(recharges, InitFail, InitSucess);
                        storeListener.OnPurchaseComplete = OnPurchaseComplete;
                        storeListener.CreatePayOrderFailed = CreatePayOrderFailed;
                        storeListener.ReportFailed = ReportFailed;
                        storeListener.OnPurchaseFailedAction = OnPurchaseFailed;
                    }
                    break;
                case GameClass.ChannelType.Hyz:
                    if (Defines.iOSPlatform && storeListener == null)
                    {
                        Debug.Log("new StoreListener ");
                        storeListener = new StoreListener(recharges, InitFail, InitSucess);
                        storeListener.OnPurchaseComplete = OnPurchaseComplete;
                        storeListener.CreatePayOrderFailed = CreatePayOrderFailed;
                        storeListener.ReportFailed = ReportFailed;
                        storeListener.OnPurchaseFailedAction = OnPurchaseFailed;
                    }
                    break;
                default:
                    break;
            }
        }

        public string FindProductIdConfigById(int id)
        {
            var config = rechargeProductConfigs["id"][id];
            switch (Defines.channelType)
            {
                case GameClass.ChannelType.Firebase:
                case GameClass.ChannelType.Huawei:
                    if (config != null)
                    {
                        return Defines.AndroidPlatform ? config.googleproductid : config.iosproductid;
                    }
                    break;
                default:
                    if (config != null)
                    {
                        return Defines.AndroidPlatform ? config.hyzproductid : config.iosproductid;
                    }
                    break;
            }
            return string.Empty;
        }

        public int FindProductRmbConfigById(int id)
        {
            var config = rechargeProductConfigs["id"][id];
            if (config != null)
            {
                return config.rmb;
            }
            return 0;
        }
        public int FindProductGameMoneyConfigById(int id)
        {
            var config = rechargeProductConfigs["id"][id];
            if (config != null)
            {
                return config.rechargescore;
            }
            return 0;
        }

        private void OnPurchaseFailed(Product i, PurchaseFailureReason p)
        {
            var strId = 1962;
            switch (p)
            {
                case PurchaseFailureReason.PurchasingUnavailable:
                    strId = 1955;
                    break;
                case PurchaseFailureReason.ExistingPurchasePending:
                    strId = 1956;
                    break;
                case PurchaseFailureReason.ProductUnavailable:
                    strId = 1957;
                    break;
                case PurchaseFailureReason.SignatureInvalid:
                    strId = 1958;
                    break;
                case PurchaseFailureReason.UserCancelled:
                    strId = 1959;
                    break;
                case PurchaseFailureReason.PaymentDeclined:
                    strId = 1960;
                    break;
                case PurchaseFailureReason.DuplicateTransaction:
                    strId = 1961;
                    break;
                case PurchaseFailureReason.Unknown:
                    strId = 1962;
                    break;
            }
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[strId]);
        }

        public void OnPurchaseComplete(string productId)
        {
            _timer.TryKill();
            CurProductId = productId;

            ///限时直购客户端购买后先本地减一次
            TimeLimitPurchaseView timeLimitPurchaseView = GameDoc.UIManager.GetUIViewModel<TimeLimitPurchaseView>();
            if (timeLimitPurchaseView != null && timeLimitPurchaseView.UIState == UIObject.EnumViewState.Shown)
            {
                var info = timeLimitPurchaseView.SelectedItem;
                if (info != null)
                {
                    info.LimitBuy--;
                    if (info.LimitBuy < 0)
                    {
                        info.LimitBuy = 0;
                    }
                }
            }

            var rechargeNewView = GameDoc.UIManager.GetUIViewModel<RechargeNewView>();
            if (rechargeNewView != null && rechargeNewView.UIState == UIObject.EnumViewState.Shown)
            {
                Debug.Log("test1");
                if (rechargeNewView.MonthToggle_Toggle.isOn)
                {
                    Debug.Log("test2");
                    GameDoc.MonthlyCardManager.ClientModifyInfo(productId);
                }
                Debug.Log("test3");
            }

            var featUnlockView = GameDoc.UIManager.GetUIViewModel<FeatUnlockView>();
            if (featUnlockView != null && featUnlockView.UIState == UIObject.EnumViewState.Shown)
            {
                GameDoc.FeatManager.SetFeatsState(featUnlockView.FeatInfo.FeatType);
            }
            EventManager.Dispatch(HotfixEventId.OnPurchaseCompleteAction, productId);
        }

        private void CreatePayOrderFailed(CreatePayOrder.Output output)
        {
            //if (output.HasNetworkIssue())
            //{
            //    TipsView.ShowTipsView(CommonTools.ParsingNetworkIssu(output.RetDesc));
            //}
            //else
            //{
            //    TipsView.ShowTipsView(output.retDes);
            //}
            TimeRestore();
        }
        private const float RestInterval = 3f;
        private GPCommon.Timer _timer;
        private void TimeRestore()
        {
            _timer.TryKill();
            _timer = GPCommon.Timer.DelayAction(RestInterval, Restore);
        }
        private void ReportFailed()
        {
            TimeRestore();
        }


        public List<Recharge> GetAllRecharges()
        {
            return rechargeConfigs.ToList();
        }

        public Recharge RechargesFindById(int id)
        {
            return rechargeConfigs["Id"][id];
        }

        public RechargeProduct RechargeProductFindById(int id)
        {
            return rechargeProductConfigs["Id"][id];
        }

        public async ETTask GetRechargeInfo()
        {
            if (CurProductId != string.Empty)
            {
                GPCommon.Timer.DelayAction(5f, () => { CurProductId = string.Empty; });//购买品项后重连登录
            }
            var response = await MessageSendHelper.CsGetrechargelist(new CS_GetRechargeList());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                RechargeClientInfos.Clear();
                foreach (var item in response.Recharges)
                {
                    var config = RechargesFindById(item.Id);
                    var configProduct = RechargeProductFindById(item.Id);
                    if (config != null && configProduct != null)
                    {
                        RechargeClientInfos.Add(new RechargeClientInfo(item, config, configProduct));
                    }
                    else
                    {
                        Debug.Log($"Recharges config not find id {item.Id}");
                    }
                }
                OnRechargeUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        [MessageHandler(MessageId.SC_UpdateRechargeStatus)]
        private void UpdateRechargeInfo(SC_UpdateRechargeStatus response)
        {
            //if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            // {
            var info = RechargeClientInfos.FirstOrDefault(s => s.RechargeId == response.RechargeId);
            info.GiftDiamonds = response.GiftDiamonds;
            info.soldOut = response.SoldOut;
            CurProductId = string.Empty;
            OnRechargeUpdate?.Invoke();
            //}
            //else
            //{
            //    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            //}
        }

        public async void SimulatePay(int productId)
        {
            if (isQuery)
            {
                bool isOn = await GameDoc.PlayerManager.QueryFunction(EnumFunction.EfRecharge);
                if (isOn == false)
                {
                    return;
                }
            }
            var ServerIndex = PlayerPrefsTool.SERVER_INDEX.GetValue();
            int index = -1;
            int.TryParse(ServerIndex, out index);
            if (index != -1)
            {
                string _curChannel = StoreListener.PayChanelApple;
                string productUid = FindProductIdConfigById(productId);
                var rmb = FindProductRmbConfigById(productId);
                if (ApplicationUtils.Platform == RuntimePlatform.Android)
                {
                    _curChannel = StoreListener.PayChanelGoogle;
                }
                GameDocument.Instance.UIManager.ShowUI<NetWaitingMask>().ShowMask();
                var order = await PlatformInterface.SimulateOrder(SDKManager.AccountInfo.UserId, productUid, _curChannel,
                    index, SDKManager.SourceId, SystemInfo.deviceModel, rmb);
                if (order.IsSuccess())
                {
                    AntiAddictController.Refresh();
                }
                else if (order.HasNetworkIssue())
                {
                    TipsView.ShowTipsView(CommonTools.ParsingNetworkIssu(order.RetDesc));
                }
                else
                {
                    TipsView.ShowTipsView(order.RetDesc);
                }
                GameDocument.Instance.UIManager.HideNetWaitingMask();
            }
        }

        public void Restore()
        {
            Debug.Log($"Restore...");
            if (storeListener != null)
            {
                storeListener.Restore();
            }
            else
            {
                Debug.Log("storeListener is null");
            }
        }

        public Recharge GetRechargesById(int id)
        {
            var config = rechargeConfigs["Id"][id];
            return config;

        }

        public override void Reset()
        {
            RechargeClientInfos.Clear();
            storeListener = null;
            _initSucess = false;
            _failureReason = InitializationFailureReason.NoProductsAvailable;
            CurProductId = string.Empty;
            _timer.TryKill();
        }

        private void InitFail(InitializationFailureReason failureReason)
        {
            _failureReason = failureReason;
            _initSucess = false;
            TimeRestore();
        }
        private void InitSucess()
        {
            _initSucess = true;
        }
        public void Purchase(RechargeClientInfo productInfo)
        {
            PurchaseByRechargeProductConfigId(productInfo.RechargeId);
        }

        public void UnityIapByProductStr(string productIdStr)
        {
            if (_initSucess)
            {
                CurProductId = string.Empty;
                storeListener.Controller.InitiatePurchase(productIdStr);
            }
            else
            {
                var strId = 0;
                switch (_failureReason)
                {
                    case InitializationFailureReason.PurchasingUnavailable:
                        strId = 1952;
                        break;
                    case InitializationFailureReason.NoProductsAvailable:
                        strId = 1953;
                        break;
                    case InitializationFailureReason.AppNotKnown:
                        strId = 1954;
                        break;
                }
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[strId]);
            }
        }
        public void UnityIapById(int rechargeProductConfigId)
        {
            var productIdStr0 = FindProductIdConfigById(rechargeProductConfigId);
            UnityIapByProductStr(productIdStr0);
        }
        public async void PurchaseByRechargeProductConfigId(int rechargeProductConfigId)
        {
            if (isQuery)
            {
                bool isOn = await GameDoc.PlayerManager.QueryFunction(EnumFunction.EfRecharge);
                if (isOn == false)
                {
                    return;
                }
            }
           GameDoc.LoginManager.baseChannelHandler.Pay(rechargeProductConfigId);
        }

    }


}

