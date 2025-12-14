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
    public class MistEventPanel : UIControllerBase
    {
        [UIFieldInit("ui_eventName")]
        public Text ui_eventName;
        [UIFieldInit("ui_time")]
        public RemainTimeCounter ui_timer;
        [UIFieldInit("ui_timeTitle")]
        public Text ui_timeTitle;
        [UIFieldInit("ui_eventDes")]
        public Text ui_eventDes;
        [UIFieldInit("RD_SHOW_NODE")]
        public GameObject SHOWNODE;
        [UIFieldInit("MISSION_NODE")]
        public GameObject MissionNode;
        [UIFieldInit("ShowRewardList")]
        public List<CommItem> ShowRewardList;
        [UIFieldInit("MissionItem")]
        public GameObject MissionItemTemplate;
        [UIFieldInit("ui_expandBtn")]
        public Button UI_ExpandBtn;
        [UIFieldInit("arrow")]
        public Transform arrow;

        private bool m_expanded;

        private List<MistEventMissionItemUI> m_runtimeItemUI = new List<MistEventMissionItemUI>();

        private GPCommon.Timer m_checkStateTimer;
        protected override void OnAwake()
        {
            MissionItemTemplate.SetActiveEx(false);
            UI_ExpandBtn.onClick.Add(OnClickExpandBtn);

        }

        private void OnClickExpandBtn()
        {
            m_expanded = !m_expanded;
            _updateExpandUI();
        }

        protected override void OnShow()
        {
            var eventInfo = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistEventManager.GetEvent();
            if (eventInfo == null)
            {
                VisualRoot.localScale = Vector2.zero;
            }
            else
            {
                VisualRoot.localScale = Vector2.one;

                _updateTitleUI(eventInfo);
                _updateShowRewardNodeUI(eventInfo);
                _updateMissionListUI(eventInfo);

                m_expanded = true;
                _updateExpandUI();
                m_checkStateTimer?.TryKill();
                m_checkStateTimer = GPCommon.Timer.EndlessRepeat(1, _updateUI);
            }
        }

        private void _updateExpandUI()
        {
            SHOWNODE.SetActiveEx(!m_expanded);
            MissionNode.SetActiveEx(m_expanded);
            arrow.localScale = new Vector3(1, m_expanded ? -1 : 1, 1);
        }

        private void _updateTitleUI(MistEventManager.EventInfo eventInfo)
        {
            if (eventInfo == null) return;
            var strLib = GameDocument.Instance.StrLib;
            ui_eventName.text = strLib[eventInfo.ActivityName];
            if (eventInfo.State == MistEventManager.EventState.Activting)
            {
                ui_timer.StartCount(eventInfo.EndTime - CommonTools.ServerTime);
                ui_timeTitle.text = strLib[3673];
            }
            else
            {
                ui_timer.StartCount(eventInfo.StartTime - CommonTools.ServerTime);
                ui_timeTitle.text = strLib[3672];
            }

            ui_eventDes.text = strLib[eventInfo.ActivityDes];
        }

        private void _updateMissionListUI(MistEventManager.EventInfo eventInfo)
        {
            foreach (var itemUI in m_runtimeItemUI)
                itemUI.gameObject.SetActiveEx(false);

            for (int i = 0; i < eventInfo.EventMission.Count; i++)
            {
                var missionData = eventInfo.EventMission[i];
                if (m_runtimeItemUI.Count <= i)
                {
                    var go = GameObject.Instantiate(MissionItemTemplate, MissionItemTemplate.transform.parent);
                    var itemUI = AddMissingController<MistEventMissionItemUI>(go);
                    m_runtimeItemUI.Add(itemUI);
                }

                m_runtimeItemUI[i].gameObject.SetActiveEx(true);
                m_runtimeItemUI[i].SetData(missionData);
            }
        }

        private void _updateShowRewardNodeUI(MistEventManager.EventInfo eventInfo)
        {
            foreach (var commItem in ShowRewardList)
                commItem.gameObject.SetActiveEx(false);

            for (int i = 0; i < ShowRewardList.Count; i++)
            {
                if (eventInfo.ShowRewardList.Count > i)
                {
                    ShowRewardList[i].SetData(eventInfo.ShowRewardList[i]);
                    ShowRewardList[i].gameObject.SetActiveEx(true);
                }
            }
        }

        private void _updateUI()
        {
            var eventInfo = GameDocument.Instance.MistBattleManager.RuleLoader.CommonRule.MistEventManager.GetEvent();
            _updateTitleUI(eventInfo);
        }

        protected override void OnHide()
        {
            m_checkStateTimer.TryKill();
        }
    }
}
