using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;

namespace ETHotfix
{
    public class AligamesHandler : BaseChannelHandler
    {
        public override UserLoginApproach curApproach => UserLoginApproach.AliGame;

        public AligamesHandler(BaseChannel baseChannel) : base(baseChannel)
        {
            AligamesChannel.AliGameId = 1161677;
        }

        public override async void Pay(int productId)
        {
            var rmb = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(productId);
            var serverIndex = -1;
            int.TryParse(LoginManager.CurServInfo.serverIndex, out serverIndex);
            if (serverIndex != -1)
            {
                var response = await PlatformInterface.CreatePayOrder(SDKManager.AccountInfo.UserId, string.Empty, GPPlatform.ChannelType.M4399.ToString(),
                    serverIndex, SDKManager.SourceId, SystemInfo.deviceModel, rmb);
                if (response.IsSuccess())
                {
                    var alisign = await PlatformInterface.AligamesGameSign(response.order_uid);
                    if (alisign.IsSuccess())
                    {
                        var ret = await SDKManager.Pay(alisign.accountId, alisign.cpOrderId, alisign.amount, null, null, alisign.signType, alisign.sign);
                        Debug.Log(ret + "  这里返回true表示支付结束，并不代表支付成功");
                    }
                    else if (alisign.HasNetworkIssue())
                    {
                        TipsView.ShowTipsView(CommonTools.ParsingNetworkIssu(alisign.RetDesc));
                    }
                    else
                    {
                        TipsView.ShowTipsView(alisign.RetDesc);
                    }
                }
                else if (response.HasNetworkIssue())
                {
                    TipsView.ShowTipsView(CommonTools.ParsingNetworkIssu(response.RetDesc));
                }
                else
                {
                    TipsView.ShowTipsView(response.RetDesc);
                }
            }
        }
    }
}
