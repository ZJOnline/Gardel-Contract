using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;

namespace ETHotfix
{
    public class HyzChannelController : UIControllerBase
    {
        [UIFieldInit("alipayGame")]
        public ButtonEx alipayGame_ButtonEx;
        [UIFieldInit("alipayGame")]
        public Coffee.UIExtensions.UIShiny alipayGame_UIShiny;
        [UIFieldInit("alipayGame")]
        public CImage alipayGame_Image;
        [UIFieldInit("hyzGame")]
        public ButtonEx hyzGame_ButtonEx;
        [UIFieldInit("hyzGame")]
        public Coffee.UIExtensions.UIShiny hyzGame_UIShiny;
        [UIFieldInit("hyzGame")]
        public CImage hyzGame_Image;
        [UIFieldInit("wechatGame")]
        public ButtonEx wechatGame_ButtonEx;
        [UIFieldInit("wechatGame")]
        public Coffee.UIExtensions.UIShiny wechatGame_UIShiny;
        [UIFieldInit("wechatGame")]
        public CImage wechatGame_Image;
        [UIFieldInit("gameCenter")]
        public CImage gameCenter_Image;
        [UIFieldInit("gameCenter")]
        public ButtonEx gameCenter_ButtonEx;
        [UIFieldInit("gameCenter")]
        public Coffee.UIExtensions.UIShiny gameCenter_UIShiny;

        protected override void OnAwake()
        {
            alipayGame_ButtonEx.onClick.Add(() =>
            {
                SDKManager.OnFinishCallBack();
                GameDocument.Instance.LoginManager.SetChooseLogin(UserLoginApproach.aliPay);
            });

            wechatGame_ButtonEx.onClick.Add(() =>
            {
                SDKManager.OnFinishCallBack();
                GameDocument.Instance.LoginManager.SetChooseLogin(UserLoginApproach.WeChat);
            });
            hyzGame_ButtonEx.onClick.Add(() =>
            {
                SDKManager.OnFinishCallBack();
                GameDocument.Instance.LoginManager.SetHyzLoginUserInput(new HyzLoginUserInput() { Account = PlayerPrefsUtils.GetAaccount(), Pass = PlayerPrefsUtils.GetPassWord() });
            });

            gameCenter_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.LoginManager.SetChooseLogin(UserLoginApproach.AppleSign);
            });
        }

        protected override async void OnShow()
        {
            gameCenter_ButtonEx.gameObject.SetActive(Defines.iOSPlatform && SDKManager.isSupportSignInWithApple);
            //alipayGame_ButtonEx.gameObject.SetActive(!Defines.iOSPlatform);
            alipayGame_ButtonEx.gameObject.SetActive(false);
            wechatGame_ButtonEx.gameObject.SetActive(!Defines.iOSPlatform);
            if (GameDocument.Instance.LoginManager.isAutoLogin)
            {
                await Awaiters.Until(() => SDKManager.isWaitLogin);
                
                var type = PlayerPrefsUtils.GetUserLoginType();
                Debug.Log($"OnShow{type}");
                switch ((UserLoginApproach)type)
                {
                    case UserLoginApproach.WeChat:
                        wechatGame_ButtonEx.onClick.Invoke();
                        break;
                    case UserLoginApproach.aliPay:
                        alipayGame_ButtonEx.onClick.Invoke();
                        break;
                    case UserLoginApproach.AppleSign:
                        gameCenter_ButtonEx.onClick.Invoke();
                        break;
                    case UserLoginApproach.HyzAccount:
                        hyzGame_ButtonEx.onClick.Invoke();
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
