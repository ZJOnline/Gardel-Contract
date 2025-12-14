using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class TheWarJobController : UIControllerBase
    {
        [UIFieldInit("JobImage")]
        public UnityEngine.UI.Image JobImage_Image;
        [UIFieldInit("JobImage")]
        public UnityEngine.UI.HorizontalLayoutGroup JobImage_HorizontalLayoutGroup;
        [UIFieldInit("JobImage")]
        public UnityEngine.UI.ContentSizeFitter JobImage_ContentSizeFitter;
        [UIFieldInit("JobText")]
        public UnityEngine.UI.Text JobText_Text;
        [UIFieldInit("JobText")]
        public Coffee.UIExtensions.UIGradient JobText_UIGradient;

        public void SetData(int JobLevel)
        {
            var config = TheWarUtils.FindJobTileConfigByLevel(JobLevel);
            if (config != null)
            {
                JobImage_Image.SetSprite(config.chaticon);
                JobText_Text.text = GameDocument.Instance.StrLib[config.jobtilename];
                JobText_UIGradient.color1 = config.chatcolor1.ToColor();
                JobText_UIGradient.color2 = config.chatcolor2.ToColor();
            }
        }
    }
}
