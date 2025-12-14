using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;
using GPCommon;
using System.Threading.Tasks;
using static ETHotfix.UIObject;

namespace ETHotfix
{
    public class HyzHandler : BaseChannelHandler
    {

        private HyzLoginUserInput _hyzLoginUserInput;
        public override bool isSingleLogin => false;

        protected override bool isWaitUseChooser => Defines.HyzPhoneAccount;

        public override UserLoginApproach curApproach => Defines.HyzPhoneAccount == false ? UserLoginApproach.HyzGuest : base.curApproach;
        private HyzChannel hyzChannel;
        public HyzHandler(BaseChannel baseChannel) : base(baseChannel)
        {

            hyzChannel = baseChannel as HyzChannel;
            hyzChannel.ShowHyzLoginTip = ShowTips;
            hyzChannel.StartHyzLogin = HyzNewAccount;
            hyzChannel.StartHyzGuestLogin = HyzAccount;
            if (Defines.HyzPhoneAccount==false)
            {
                _hyzLoginUserInput = new HyzLoginUserInput() { Account = PlayerPrefsUtils.GetAaccount(), Pass = PlayerPrefsUtils.GetPassWord() };
            }
        }

        private void ShowTips(Login.Output output)
        {
            if (output.RetCode > 0)
            {

                MessageBox.Invoke(GameDocument.Instance.StrLib[333], output.RetDesc, MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
                {
                    _hyzLoginUserInput = null;
                    UserChoose(UserLoginApproach.HyzAccount);
                });
            }
        }

        public void SetHyzLoginUserInput(HyzLoginUserInput input)
        {
            _hyzLoginUserInput = input;
        }
        private async Task<HyzLoginUserInput> HyzNewAccount()
        {
            var account = string.Empty;
            var pass = string.Empty;

            var view = GameDocument.Instance.UIManager.ShowUI<PhoneLoginView>();

            await Awaiters.Until(() => { return view.UIState == EnumViewState.Hidden; });

            return _hyzLoginUserInput;
        }


        private async Task<HyzLoginUserInput> HyzAccount()
        {
            var account = string.Empty;
            var pass = string.Empty;
            //var view = GameDocument.Instance.UIManager.GetUIViewModel<Switchaccount>();
            //以下逻辑在自动注册
            // if (_hyzLoginUserInput == null)
            //{
            account = _hyzLoginUserInput == null ? string.Empty : _hyzLoginUserInput.Account;
            Debug.Log($"Acc:{account}");
            if (account.Equals(string.Empty) || AntiAddictController.Enabled && TouristsRegisterExtension.IsTouristRegisterAccount(account))
            {
                bool isResult = false;
                while (isResult == false)
                {
                    isResult = await GameDocument.Instance.LoginManager.Register();//false 注册会修改_hyzLoginUserInput
                    var isOjbk = false;
                    if (isResult == false)
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[93], MessageBox.MessageBoxStyleFlag.BTN_OK, (flag) =>
                        {
                            isOjbk = true;
                        }, GameDocument.Instance.StrLib[94]);
                        await Awaiters.Until(() => isOjbk);
                    }
                }
            }
            account = _hyzLoginUserInput.Account;
            pass = _hyzLoginUserInput.Pass;
            //注册后返回的非游客账号密码有可能有为空这个时候就弹出输入账号 游客平台不会判断密码
            //if (!TouristsRegisterExtension.IsTouristRegisterAccount(account) && pass.Equals(string.Empty))
            if (account.IsNullOrEmpty() || pass.IsNullOrEmpty())
            {
                var view = GameDocument.Instance.UIManager.ShowUI<Switchaccount>();
                await Awaiters.Until(() => { return view.UIState == EnumViewState.Hidden; });
                //Switchaccount 会修改_hyzLoginUserInput里面的值
                account = _hyzLoginUserInput.Account;
                pass = _hyzLoginUserInput.Pass;
            }
            //}
            else
            {
                //await Awaiters.Until(() => { return view.UIState == EnumViewState.Hidden; });
                if (_hyzLoginUserInput == null)
                {
                    _hyzLoginUserInput = new HyzLoginUserInput() { Account = PlayerPrefsUtils.GetAaccount(), Pass = PlayerPrefsUtils.GetPassWord() };
                }
                return _hyzLoginUserInput;
            }

            return new HyzLoginUserInput() { Account = account, Pass = pass };
        }

        public int PayWay;
        public override void Pay(int productId)
        {
            var rmb = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(productId);
            var productIdStr = GameDocument.Instance.RechargeManager.FindProductIdConfigById(productId);
            AntiAddictController.RetCode code = AntiAddictController.CanPurchaseThisItem(rmb);
            switch (code)
            {
                case AntiAddictController.RetCode.Success:
                    if (Defines.UNITY_EDITOR)
                    {
                        GameDocument.Instance.RechargeManager.SimulatePay(rmb);
                    }
                    else
                    {
                        OnPay(rmb, productIdStr);
                    }
                    break;
                case AntiAddictController.RetCode.Fail:
                    break;
                case AntiAddictController.RetCode.CantPurchase:
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[264]); // TipsView.ShowTipsView("未绑定身份信息或未满8岁不得支付");//Todo StrRes 
                    break;
                case AntiAddictController.RetCode.BeyondSinglePurchaseLimit18:
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[281]); //TipsView.ShowTipsView("单次充值金额不足");
                    break;
                case AntiAddictController.RetCode.BeyondMonthPurchaseLimit18:
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[282]); //TipsView.ShowTipsView("月累计充值金额不足");
                    break;
                case AntiAddictController.RetCode.BeyondSinglePurchaseLimit16:
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[279]); //TipsView.ShowTipsView("单次充值金额不足");
                    break;
                case AntiAddictController.RetCode.BeyondMonthPurchaseLimit16:
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[280]); //TipsView.ShowTipsView("月累计充值金额不足");
                    break;
            }



       
        }

        private async void OnPay(int rmb, string productIdStr)
        {
            var serverIndex = -1;
            if (Defines.iOSPlatform)
            {
                GameDocument.Instance.RechargeManager.UnityIapByProductStr(productIdStr);
            }
            else
            {
                PayWay = -1;
                GameDocument.Instance.UIManager.ShowUI<ChoosePayWayView>();
                await Awaiters.Until(() => GameDocument.Instance.UIManager.IsUIViewShowing<ChoosePayWayView>() == false);
                if (PayWay == 0)
                {
                    return;
                }
                var payType = PayWay == 1 ? "ALIPAY" : "WECHAT";
                int.TryParse(LoginManager.CurServInfo.serverIndex, out serverIndex);
                if (serverIndex != -1)
                {

                    PlatformAPISetting.Channel = GPPlatform.ChannelType.Hyz;
                    var response = await PlatformInterface.CreatePayOrder(SDKManager.AccountInfo.UserId, productIdStr, payType,
                     serverIndex, SDKManager.SourceId, SystemInfo.deviceModel);
                    if (response.IsSuccess())
                    {
                        if (PayWay == 1)
                        {
                            var unifiedorder = await PlatformInterface.AliPayUnifiedorder(response.order_uid);
                            if (unifiedorder.IsSuccess())
                            {
                                var ret = await SDKManager.Pay(rmb, unifiedorder.unifiedData, "AliPay");
                                if (ret)
                                {
                                    GameDocument.Instance.RechargeManager.OnPurchaseComplete(productIdStr);
                                }
                            }
                            else
                            {
                                TipsView.ShowTipsView(response.RetDesc);
                            }
                        }
                        else
                        {
                            var unifiedorder = await PlatformInterface.WeChatUnifiedorder(response.order_uid);
                            if (unifiedorder.IsSuccess())
                            {
                                var ret = await SDKManager.Pay(rmb, unifiedorder.unifiedData, "WeChat");
                                if (ret)
                                {
                                    GameDocument.Instance.RechargeManager.OnPurchaseComplete(productIdStr);
                                }
                            }
                            else
                            {
                                TipsView.ShowTipsView(response.RetDesc);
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
                    PlatformAPISetting.Channel = SDKManager.SDKChannel.Channel;
                }
            }

        }
    }
}
