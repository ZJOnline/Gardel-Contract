using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;
using System.Threading.Tasks;
using System;

namespace ETHotfix
{
    public class M4399Handler : BaseChannelHandler
    {
        public override UserLoginApproach curApproach => UserLoginApproach.M4399;

        protected override bool isWaitUseChooser => true;

        private M4399Channel m4399Channel;
        public M4399Handler(BaseChannel baseChannel) : base(baseChannel)
        {
            M4399Channel.GAME_KEY = 126080;
            m4399Channel = baseChannel as M4399Channel;
            m4399Channel.OnLogoutAction = OnLogoutAction;
        }

        private void OnLogoutAction()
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

        public override async void Pay(int productId)
        {
            var rmb = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(productId);
            var productIdstr = GameDocument.Instance.RechargeManager.FindProductIdConfigById(productId);
            var serverIndex = -1;
            int.TryParse(LoginManager.CurServInfo.serverIndex, out serverIndex);
            if (serverIndex != -1)
            {
                var response = await PlatformInterface.CreatePayOrder(SDKManager.AccountInfo.UserId, String.Empty, GPPlatform.ChannelType.M4399.ToString(),
                    serverIndex, SDKManager.SourceId, SystemInfo.deviceModel, rmb);
                if (response.IsSuccess())
                {
                    var ret = await SDKManager.Pay(rmb, response.order_uid, productIdstr);
                    if (ret)
                    {
                        GameDocument.Instance.RechargeManager.OnPurchaseComplete(productIdstr);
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
