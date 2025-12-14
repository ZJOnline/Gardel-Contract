using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    public class MistRuleUI_RankBtn : UIControllerBase
    {
        [UIFieldInit("root")]
        public CImage root_Image;
        [UIFieldInit("root")]
        public ButtonEx root_ButtonEx;

        protected override void OnAwake()
        {
            root_ButtonEx.onClick.Add(() =>
            {
                switch (GameDocument.Instance.MistBattleManager.CurrentMapRule
                )
                {
                    case ETModel.Proto.EnumMistRuleKind.EmrkGhostBuster:
                        GameDocument.Instance.UIManager.ShowUI<MistGhostRankView>().SetData(ETModel.Proto.EnumMistRuleKind.EmrkGhostBuster);
                        break;
                    case ETModel.Proto.EnumMistRuleKind.EmrkCommon:
                        GameDocument.Instance.UIManager.ShowUI<MistGhostRankView>().SetData(ETModel.Proto.EnumMistRuleKind.EmrkCommon);
                        break;
                    default:
                        break;
                }
            });
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistBossState, BossEnterLeave);
            root_Image.gameObject.SetActive(MistBattleEnvironment.Instance.ActivityBossUnit != null);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistBossState, BossEnterLeave);
        }
        private void BossEnterLeave(object arg0, object arg1)
        {
            int State = (int)arg1;
            root_Image.gameObject.SetActive(State == 1 || State == 2);
        }
    }
}
