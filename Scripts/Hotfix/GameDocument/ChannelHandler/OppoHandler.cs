using ETHotfix.GameManager;
using GPPlatform;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class OppoHandler : BaseChannelHandler
    {
        private const string PAY_TYPE = "OPPO";
        public OppoHandler(BaseChannel baseChannel) : base(baseChannel)
        {
            OppoChannel.appSecret = "bc4d240471e44fb9bd04caf89e27ac83";
        }

        public override async void Pay(int productId)
        {
            string productIdStr = GameDocument.Instance.RechargeManager.FindProductIdConfigById(productId);
            int rmb = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(productId) * 100;
            int serverIndex = -1;
            int.TryParse(LoginManager.CurServInfo.serverIndex, out serverIndex);
            if (serverIndex != -1)
            {
                CreatePayOrder.Output response = await PlatformInterface.CreatePayOrder(SDKManager.AccountInfo.UserId, productIdStr, PAY_TYPE,
                    serverIndex, SDKManager.SourceId, SystemInfo.deviceModel);
                if (response.IsSuccess())
                {
                    string orderId = response.order_uid;//订单号

                    OppoSignOrder.OutPut res = await PlatformInterface.OppoSignOrderI(orderId);
                    if (res.IsSuccess())
                    {
                        bool ret = await SDKManager.Pay(orderId, res.amount.ToString(), res.productName,res.productDesc,res.notifyUrl);
                        //if (ret)
                        //{
                        //    GameDocument.Instance.RechargeManager
                        //}

                    }

                }
            }
        }

    }

}
