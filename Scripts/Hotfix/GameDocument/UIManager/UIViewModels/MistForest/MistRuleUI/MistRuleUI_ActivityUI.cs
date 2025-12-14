using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using GPCommon;
using System;

namespace ETHotfix
{
    public class MistRuleUI_ActivityUI : UIControllerBase
    {
        [UIFieldInit("ActivityPanelRoot")]
        public GameObject ActivityPanelRoot;
        [UIFieldInit("Remain")]
        public Text remainCounter;
        [UIFieldInit("ActivityName")]
        public Text remainText;
        [UIFieldInit("RemainTimeCount")]
        public MIstRuleUI_ActivityTimeCounter RemainTimeCount;

        GPCommon.Timer remainTimer;

        protected override void OnShow()
        {
            remainTimer.TryKill();
            remainTimer = null;
            UpdateRemainUI();
            remainTimer = GPCommon.Timer.EndlessRepeat(1, UpdateRemainUI);
        }
        private void UpdateRemainUI()
        {
            var eventInfo = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistEventManager.GetEvent();
            if (eventInfo == null)
            {
                ActivityPanelRoot.SetActiveEx(false);
            }
            else if (eventInfo.State == MistEventManager.EventState.Waiting)
            {
                ActivityPanelRoot.SetActiveEx(false);
                int remainSec = (int)(eventInfo.StartTime - CommonTools.ServerTime).TotalSeconds;
                if (remainSec <= 3 && !RemainTimeCount.timeValue.gameObject.activeSelf)
                {
                    RemainTimeCount.SetRemain(remainSec);
                    RemainTimeCount.tipTxt.text = GameDocument.Instance.StrLib[eventInfo.ActivityName];
                }
            }
            else
            {
                ActivityPanelRoot.SetActiveEx(true);
                var remainStr = (eventInfo.EndTime - CommonTools.ServerTime).ToAutoDayOrHMS();
                remainCounter.text = remainStr;
                remainText.text = GameDocument.Instance.StrLib[eventInfo.ActivityName];
            }
        }

        protected override void OnHide()
        {
            remainTimer.TryKill();
            remainTimer = null;
        }
    }
}
