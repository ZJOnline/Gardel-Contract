using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class HeishaChannelController : UIControllerBase
    {
        [UIFieldInit("HeishaChannelController")]
        public CImage HeishaChannelController_Image;
        [UIFieldInit("HeishaChannelController")]
        public ButtonEx HeishaChannelController_ButtonEx;
        [UIFieldInit("HeishaChannelController")]
        public Coffee.UIExtensions.UIShiny HeishaChannelController_UIShiny;

        
        protected override void OnAwake()
        {
            HeishaChannelController_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.LoginManager.SetChooseLogin(GPPlatform.UserLoginApproach.Heisha);
            });
        }

        protected override void OnShow()
        {
        }
    }
}
