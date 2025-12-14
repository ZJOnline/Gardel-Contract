using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class XiaomiChannelController : UIControllerBase
    {
        [UIFieldInit("XiaomiChannelController")]
        public CImage XiaomiChannelController_Image;
        [UIFieldInit("XiaomiChannelController")]
        public ButtonEx XiaomiChannelController_ButtonEx;
        [UIFieldInit("XiaomiChannelController")]
        public Coffee.UIExtensions.UIShiny XiaomiChannelController_UIShiny;

        
        protected override void OnAwake()
        {
            XiaomiChannelController_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.LoginManager.SetChooseLogin(GPPlatform.UserLoginApproach.Xiaomi);
            });
        }

        protected override void OnShow()
        {
        }
    }
}
