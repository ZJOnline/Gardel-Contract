using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MistRuleUI_DetailBtn : UIControllerBase
    {
        [UIFieldInit("queryBtn")]
        public CImage queryBtn_Image;
        [UIFieldInit("queryBtn")]
        public ButtonEx queryBtn_ButtonEx;
        [UIFieldInit("queryBtn")]
        public ETHotfix.MistForestBattle_DetailBtn queryBtn_MistForestBattle_DetailBtn;
        [UIFieldInit("queryBtn")]
        public IntroImageParam queryBtn_IntroImageParam;

        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
        }
    }
}
