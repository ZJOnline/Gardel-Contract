using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class M4399ChannelController : UIControllerBase
    {
        [UIFieldInit("M4399ChannelController")]
        public CImage M4399ChannelController_Image;
        [UIFieldInit("M4399ChannelController")]
        public ButtonEx M4399ChannelController_ButtonEx;
        [UIFieldInit("M4399ChannelController")]
        public Coffee.UIExtensions.UIShiny M4399ChannelController_UIShiny;

        protected override void OnAwake()
        {
            M4399ChannelController_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.LoginManager.SetChooseLogin(GPPlatform.UserLoginApproach.M4399);
            });
        }

        protected override void OnShow()
        {
        }
    }
}
