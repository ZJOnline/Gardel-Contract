using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;

namespace ETHotfix
{
    public class HuaweiHandler : BaseChannelHandler
    {
        protected override bool isWaitUseChooser => true;
        private HuaweiChannel channel;
        public const string payType = "HUAWEI";
        public HuaweiHandler(BaseChannel baseChannel) : base(baseChannel)
        {
            channel = (HuaweiChannel)baseChannel;
        }

        public async override void Pay(int productId)
        {
            var productIdStr = GameDocument.Instance.RechargeManager.FindProductIdConfigById(productId);
            int serverIndex = -1;
            int.TryParse(LoginManager.CurServInfo.serverIndex, out serverIndex);
            if (serverIndex == -1)
            {
                return;
            }

            var response = await PlatformInterface.CreatePayOrder(SDKManager.AccountInfo.UserId, productIdStr, payType,
                serverIndex, SDKManager.SourceId, SystemInfo.deviceModel);
            if (!response.IsSuccess())
            {
                if (response.HasNetworkIssue())
                {
                    TipsView.ShowTipsView(CommonTools.ParsingNetworkIssu(response.RetDesc));
                }
                else
                {
                    TipsView.ShowTipsView(response.RetDesc);
                }
                return;
            }
            
            var isSuccess = await SDKManager.Pay(productIdStr,response.order_uid);
            if (!isSuccess)
            {
                return;
            }
            var r = await PlatformInterface.HuaweiReportPayOrder(response.order_uid, payType,
                channel.PayInAppPurchaseData, channel.PayInAppDataSignature);
            GameDocument.Instance.RechargeManager.OnPurchaseComplete(productIdStr);
            if (!r.IsSuccess())
            {
                if (response.HasNetworkIssue())
                {
                    TipsView.ShowTipsView(CommonTools.ParsingNetworkIssu(response.RetDesc));
                }
                else
                {
                    TipsView.ShowTipsView(response.RetDesc);
                }
                return;
            }
            channel.DonePay(channel.PayInAppPurchaseData);
        }
    }
}
