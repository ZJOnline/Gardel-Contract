using ETHotfix.GameManager;
using ETModel;
using GPPlatform;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class VivoHandler : BaseChannelHandler
    {
        private VivoChannel vivoChannel;
        private const string PAY_TYPE = "VIVO";
        public VivoHandler(BaseChannel baseChannel) : base(baseChannel)
        {
            VivoChannel.appId = "105553891";
            this.vivoChannel = baseChannel as VivoChannel;
        }

        public override async void Pay(int productId)
        {
            string productIdStr = GameDocument.Instance.RechargeManager.FindProductIdConfigById(productId);
            int rmb = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(productId) * 100;//单位为分
            int serverIndex = -1;
            int.TryParse(LoginManager.CurServInfo.serverIndex,out serverIndex);
            if (serverIndex != -1)
            {
                CreatePayOrder.Output response = await PlatformInterface.CreatePayOrder(SDKManager.AccountInfo.UserId, productIdStr, PAY_TYPE,
                    serverIndex, SDKManager.SourceId, SystemInfo.deviceModel);
                if (response.IsSuccess())
                {
                    string orderId = response.order_uid;//平台订单编号
                    VivoSignOrder.Output res = await PlatformInterface.VivoSignOrderI(orderId);

                    if (res.IsSuccess())
                    {
                        bool ret = await SDKManager.Pay(res.appId, res.cpOrderNumber, res.productName, res.productDesc,
                            res.orderAmount, res.notifyUrl, res.signature, res.signature);
                        if (ret)
                        {
                            GameDocument.Instance.RechargeManager.OnPurchaseComplete(productIdStr);
                            this.vivoChannel.OnPayComplete(orderId);
                        }
                    }
                }
            }
        }

    }

}
