using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class HuaweiChannelController : UIControllerBase
    {
        [UIFieldInit("HuaweiChannelController")]
        public CImage HuaweiChannelController_Image;
        [UIFieldInit("HuaweiChannelController")]
        public ButtonEx HuaweiChannelController_ButtonEx;
        [UIFieldInit("HuaweiChannelController")]
        public Coffee.UIExtensions.UIShiny HuaweiChannelController_UIShiny;


        protected override void OnAwake()
        {
            HuaweiChannelController_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.LoginManager.SetChooseLogin(GPPlatform.UserLoginApproach.Huawei);
            });
        }

        protected override void OnShow()
        {
        }
    }
}
