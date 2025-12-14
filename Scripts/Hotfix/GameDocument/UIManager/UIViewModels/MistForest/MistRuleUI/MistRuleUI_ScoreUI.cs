using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Linq;
using System.Collections.Generic;

namespace ETHotfix
{
    public class MistRuleUI_ScoreUI : UIControllerBase, IMistRuleUI
    {
        [UIFieldInit("scoreValue")]
        public UnityEngine.UI.Text scoreValue_Text;

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.MistLocalPlayerScoreChanged, UpdateSelfScore);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.MistLocalPlayerScoreChanged, UpdateSelfScore);
        }

        public void Refresh()
        {
            UpdateSelfScore();
        }

        private void UpdateSelfScore()
        {
            scoreValue_Text.text = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.PlayerScore.ToString();
        }
    }
}
