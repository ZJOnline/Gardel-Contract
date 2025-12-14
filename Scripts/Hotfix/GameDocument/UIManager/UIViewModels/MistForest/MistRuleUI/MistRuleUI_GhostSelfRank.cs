using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MistRuleUI_GhostSelfRank : UIControllerBase,IMistRuleUI
    {
        [UIFieldInit("RankText")]
        public GameClass.UI.LocalizationText RankText;
        [UIFieldInit("NameText")]
        public GameClass.UI.LocalizationText NameText;
        [UIFieldInit("PointText")]
        public GameClass.UI.LocalizationText PointText;
        [UIFieldInit("MoreBtn")]
        public CImage MoreBtn_Image;
        [UIFieldInit("MoreBtn")]
        public ButtonEx MoreBtn_ButtonEx;
        [UIFieldInit("MoreBtn")]
        public UnityEngine.UI.LayoutElement MoreBtn_LayoutElement;

        public void Refresh()
        {
            InitInfo();
        }

        private void InitInfo()
        {
            NameText.text = GameDocument.Instance.PlayerManager.PlayerName;
            foreach (var item in GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.GhostBusterRankDatas)
            {
                if (item.PlayerInfo.Id==GameDocument.Instance.PlayerManager.PlayerId)
                {
                    RankText.text = item.Rank == -1 ? GameDocument.Instance.StrLib[1068] : item.Rank.ToString();
                    PointText.text = item.Score == 0 ? GameDocument.Instance.StrLib[2293] : item.Score.ToString();
                    return;
                }
            }
        }

        protected override void OnAwake()
        {
            MoreBtn_ButtonEx.onClick.Add(() => 
            {
                GameDocument.Instance.UIManager.ShowUI<MistGhostRankView>().SetData(ETModel.Proto.EnumMistRuleKind.EmrkGhostBuster);
            });
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistGhostBusterRankDataStateChaned, InitInfo);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistGhostBusterRankDataStateChaned, InitInfo);
        }
    }
}
