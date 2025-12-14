using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;

namespace ETHotfix
{
    public class FirebaseChannelController : UIControllerBase
    {
        [UIFieldInit("gameCenter")]
        public CImage gameCenter_Image;
        [UIFieldInit("gameCenter")]
        public ButtonEx gameCenter_ButtonEx;
        [UIFieldInit("gameCenter")]
        public Coffee.UIExtensions.UIShiny gameCenter_UIShiny;
        [UIFieldInit("googleGame")]
        public ButtonEx googleGame_ButtonEx;
        [UIFieldInit("googleGame")]
        public Coffee.UIExtensions.UIShiny googleGame_UIShiny;
        [UIFieldInit("googleGame")]
        public GameClass.UI.LocalizationImage googleGame_LocalizationImage;
        [UIFieldInit("facebookGame")]
        public ButtonEx facebookGame_ButtonEx;
        [UIFieldInit("facebookGame")]
        public Coffee.UIExtensions.UIShiny facebookGame_UIShiny;
        [UIFieldInit("facebookGame")]
        public GameClass.UI.LocalizationImage facebookGame_LocalizationImage;
        [UIFieldInit("hyzGame")]
        public ButtonEx hyzGame_ButtonEx;
        [UIFieldInit("hyzGame")]
        public Coffee.UIExtensions.UIShiny hyzGame_UIShiny;
        [UIFieldInit("hyzGame")]
        public GameClass.UI.LocalizationImage hyzGame_LocalizationImage;

        protected override void OnAwake()
        {
            hyzGame_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.LoginManager.SetChooseLogin(UserLoginApproach.HyzGuest);
            });

            facebookGame_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.LoginManager.SetChooseLogin(UserLoginApproach.Facebook);
            });

            googleGame_ButtonEx.onClick.Add(() =>
            { GameDocument.Instance.LoginManager.SetChooseLogin(UserLoginApproach.Google); });
            gameCenter_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.LoginManager.SetChooseLogin(UserLoginApproach.AppleSign);
            });


        }

        protected override void OnShow()
        {
            gameCenter_ButtonEx.gameObject.SetActive(Defines.iOSPlatform && SDKManager.isSupportSignInWithApple);
            googleGame_ButtonEx.gameObject.SetActive(!Defines.iOSPlatform);
        }
    }
}
