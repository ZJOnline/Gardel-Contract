using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.IO;

namespace ETHotfix
{

    public class TencentyybHandler : BaseChannelHandler
    {
        protected override bool isWaitUseChooser => true;

        public override bool isSingleLogin => false;

        private YsChannel ysChannel;
        public TencentyybHandler(BaseChannel baseChannel) : base(baseChannel)
        {
            ysChannel = baseChannel as YsChannel;
            ysChannel.AntiAddicBackOnLoginAction = AntiAddicBackOnLoginAction;
        }

        public override void UserChoose(UserLoginApproach iCurApproach)
        {
            base.UserChoose(iCurApproach);
        }

        private void AntiAddicBackOnLoginAction()
        {
            if (GameDocument.Instance.UIManager.IsUIViewShowing<LoginView>())
            {
                var view = GameDocument.Instance.UIManager.GetUIViewModel<LoginView>();
                view.initView();
            }
            else
            {
                GameDocument.Instance.ResetToLoginview();
            }
        }
        public async override void Pay(int productId)
        {
            var serverIndex = -1;
            var rmb = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(productId);
            var productIdStr = GameDocument.Instance.RechargeManager.FindProductIdConfigById(productId);
            int.TryParse(LoginManager.CurServInfo.serverIndex, out serverIndex);
            var payType = curApproach == UserLoginApproach.Ysdk_QQ ? "YSDK_QQ" : " YSDK_WX";
            var zoneId = "1";
            var response = await PlatformInterface.CreatePayOrder(SDKManager.AccountInfo.UserId, productIdStr, payType,
                serverIndex, SDKManager.SourceId, SystemInfo.deviceModel);
            if (response.IsSuccess())
            {
                var unifiedorder = await PlatformInterface.YsdkUnifiedorder(ysChannel.open_id, curApproach == UserLoginApproach.Ysdk_QQ ? ysChannel.getPayToken : ysChannel.getAccessToken, payType, ysChannel.pf, ysChannel.pf_key, zoneId, string.Empty, response.order_uid);
                if (unifiedorder.IsSuccess())
                {
                    /**
                     * 道具直购 — 服务器下单
                     * @param zoneId 大区id
                     * @param goodsTokenUrl 后台下订单返回的urlPara
                     * @param resData 代币图标的二进制数据
                     * @param ysdkExtInfo YSDK透传参数，会在listener中回调给游戏
                     * @param listener 充值回调
                     */
                    var resBytes = UISpriteLoader.GetSpriteBytes(UISpriteLoader.Item._common_huobi_zuanshi);
                    var ret = await SDKManager.Pay(zoneId, unifiedorder.url_params, resBytes.ToStr(), response.order_uid);
                    if (ret)
                    {
                        GameDocument.Instance.RechargeManager.OnPurchaseComplete(productIdStr);
                    }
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
