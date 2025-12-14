using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MistRuleUI_SimpleRank : UIControllerBase
    {
        [UIFieldInit("RankGo")]
        public CImage RankGo_Image;
        [UIFieldInit("RankGo")]
        public UnityEngine.UI.VerticalLayoutGroup RankGo_VerticalLayoutGroup;
        [UIFieldInit("RankGo")]
        public ButtonEx RankGo_ButtonEx;
        [UIFieldInit("MRank")]
        public UnityEngine.UI.Text MRank;
        [UIFieldInit("MNumber")]
        public UnityEngine.UI.Text MNumber;
        [UIFieldInit("RankItem")]
        public List<ETHotfix.MistRuleUI_SimpleRankItem> RankItem;
        [UIFieldInit("RankText")]
        public UnityEngine.UI.Text RankText;


        protected override void OnAwake()
        {
            RankGo_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<MistGhostRankView>().SetData(ETModel.Proto.EnumMistRuleKind.EmrkCommon);
            });
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistBossRankChanged, UpdataRankUI);
            EventManager.Regist(HotfixEventId.MistBossState, BossEnterLeave);
            UpdataRankUI();
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistBossRankChanged, UpdataRankUI);
            EventManager.UnRegist(HotfixEventId.MistBossState, BossEnterLeave);
        }
        private void BossEnterLeave(object arg0, object arg1)
        {
            int State = (int)arg1;
            if (State == 2 || State == 3)
            {
                RankGo_Image.gameObject.SetActive(false);
                RankGo_Image.gameObject.SetActive(false);
            }
            else if (State == 1)
            {
                UpdataRankUI();
            }
        }

        private void UpdataRankUI()
        {
            if (MistBattleEnvironment.Instance.ActivityBossUnit!=null)
            {
                var count = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.BossRankDatas.Count;
                RankGo_Image.gameObject.SetActive(count > 0);
                for (int i = 0; i < RankItem.Count; i++)
                {
                    //RankItem[i].gameObject.SetActive(i < count);
                    if (i < count)
                    {
                        RankItem[i].SetData(GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.BossRankDatas[i]);
                    }
                    else
                    {
                        RankItem[i].SetData(new RankDataUI() {  Name=GameDocument.Instance.StrLib[2293], Rank=i+1, Score=0 });
                    }
                }
                var selfdata = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.SelfBossRankData;
                MRank.text = selfdata.Rank != -1 ? selfdata.Rank.ToString() : GameDocument.Instance.StrLib[1068]; 
                MNumber.text = selfdata.Score.ToString();
            }
            else
            {
                RankGo_Image.gameObject.SetActive(false);
            }
           
        }
    }
}
