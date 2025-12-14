using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class YsChannelController : UIControllerBase
    {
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


        protected override void OnAwake()
        {
            hyzGame_ButtonEx.onClick.Add(()=> 
            {
                GameDocument.Instance.LoginManager.SetChooseLogin( GPPlatform.UserLoginApproach.Ysdk_QQ) ;
            });

            wechatGame_ButtonEx.onClick.Add(()=> 
            {
                GameDocument.Instance.LoginManager.SetChooseLogin(GPPlatform.UserLoginApproach.Ysdk_WX);
            });
        }

        protected override void OnShow()
        {
        }
    }
}
