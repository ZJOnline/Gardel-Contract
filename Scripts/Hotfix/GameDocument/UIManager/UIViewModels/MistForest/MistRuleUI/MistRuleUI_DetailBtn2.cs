using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MistRuleUI_DetailBtn2 : UIControllerBase
    {
        [UIFieldInit("queryBtn")]
        public CImage queryBtn_Image;
        [UIFieldInit("queryBtn")]
        public ButtonEx queryBtn_ButtonEx;

        private int Content;
        protected override void OnAwake()
        {
            queryBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<HelpTipView>().ShowView(GameDocument.Instance.StrLib[Content]);
            });
        }

        protected override void OnShow()
        {
            Content = GameDocument.Instance.MistBattleManager.GetCurrentMistRule().HelpTip;

        }
    }
}
