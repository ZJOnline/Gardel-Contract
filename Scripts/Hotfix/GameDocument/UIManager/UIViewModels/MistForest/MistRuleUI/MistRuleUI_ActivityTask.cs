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
    public class MistRuleUI_ActivityTask : UIControllerBase
    {
        [UIFieldInit("Root")]
        public GameObject Root;
        [UIFieldInit("MissionDes")]
        public Text MissionDes_Text;
        [UIFieldInit("MissionOverEffect")]
        public GameObject MissionFinishEffect;

        private GPCommon.Timer m_checkActivityTimer;

        protected override void OnShow()
        {
            MissionFinishEffect.gameObject.SetActiveEx(false);

            EventManager.Regist(HotfixEventId.OnMistActivityChanged, UpdateUI);

            UpdateUI();
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnMistActivityChanged, UpdateUI);

            m_checkActivityTimer.TryKill();
            m_checkActivityTimer = null;
        }

        private async void UpdateUI()
        {
            await PlayMissionFinish(GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistEventManager.FinishedMissionCache);

            var eventInfo = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistEventManager.GetEvent();
            var mission = (eventInfo != null && eventInfo.State == MistEventManager.EventState.Activting) ? eventInfo.ActivityMission : null;
            if (mission == null)
            {
                Root.gameObject.SetActiveEx(false);
                if (m_checkActivityTimer != null)
                    m_checkActivityTimer = GPCommon.Timer.EndlessRepeat(1, CheckActivity);
                return;
            }
            else
            {
                Root.gameObject.SetActiveEx(true);
                MissionDes_Text.text = $"{GameDocument.Instance.StrLib[mission.Describ]}({mission.Step}/{mission.MaxStep})";

                m_checkActivityTimer.TryKill();
                m_checkActivityTimer = null;
            }
        }

        private async ETTask PlayMissionFinish(Queue<MistEventManager.MistEventMission> finishedMissionCache)
        {
            while (finishedMissionCache.Count > 0)
            {
                var mission = finishedMissionCache.Dequeue();
                Root.gameObject.SetActiveEx(true);
                MissionDes_Text.text = $"{GameDocument.Instance.StrLib[mission.Describ]}({mission.Step}/{mission.MaxStep})";
                MissionFinishEffect.SetActiveEx(true);
                await 1f;
                if (MissionFinishEffect == null) break;

                MissionFinishEffect.SetActiveEx(false);
            }

            finishedMissionCache.Clear();
        }

        private void CheckActivity()
        {
            var eventInfo = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistEventManager.GetEvent();
            if (eventInfo != null && eventInfo.State == MistEventManager.EventState.Activting)
            {
                m_checkActivityTimer.TryKill();
                m_checkActivityTimer = null;

                UpdateUI();
            }
        }
    }
}
