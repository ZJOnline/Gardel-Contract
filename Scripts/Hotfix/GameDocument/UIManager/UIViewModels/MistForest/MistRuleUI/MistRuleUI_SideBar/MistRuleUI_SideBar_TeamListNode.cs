using ETModel.Proto;
using SuperScrollView;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;

namespace ETHotfix
{
    public class MistRuleUI_SideBar_TeamListNode : UIControllerBase
    {
        [UIFieldInit("TeamListView")]
        public LoopListView TeamListView;
        [UIFieldInit("AcceptInvite")]
        public Toggle AcceptInviteToggle;
        [UIFieldInit("CreateTeam")]
        public Button CreateTeamButton;

        protected override void OnAwake()
        {
            AcceptInviteToggle.onValueChanged.Add(OnClickToggle);
            CreateTeamButton.onClick.Add(OnClickCreateTeamButton);
        }

        protected override void OnDispose()
        {
            AcceptInviteToggle.onValueChanged.RemoveAllListeners();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.OnTeamListInfoUpdated -= UpdateTeamList;
        }

        private void OnClickCreateTeamButton()
        {
            GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.CreateTeam();
        }

        private void OnClickToggle(bool newValue)
        {
            GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.AcceptInvite = newValue;
        }

        protected override void OnShow()
        {
            GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.OnTeamListInfoUpdated += UpdateTeamList;
            UpdateTeamList();
            AcceptInviteToggle.isOn = GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.AcceptInvite;
        }

        private void UpdateTeamList()
        {
            var allTeamListInfo = GameDocument.Instance.MistBattleManager.MistEnv.TeamListInfo.Values.ToList();
            TeamListView.UpdateList<MistBriefTeamInfo, MistRuleUI_SideBar_TeamListItem>(this, allTeamListInfo);
        }
    }
}
