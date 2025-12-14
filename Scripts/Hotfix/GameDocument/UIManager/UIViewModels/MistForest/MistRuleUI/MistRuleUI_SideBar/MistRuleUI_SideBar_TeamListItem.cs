using ETHotfix.PetUtils;
using ETModel.Proto;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;

namespace ETHotfix
{
    public class MistRuleUI_SideBar_TeamListItem : UIControllerBase, ILoopListItem<MistBriefTeamInfo>
    {
        [UIFieldInit("ValueText")]
        public Text BattleValue;
        [UIFieldInit("teamName")]
        public Text TeamName;
        [UIFieldInit("JoinBtn")]
        public Button JoinButton;

        private MistBriefTeamInfo m_dataContext;

        protected override void OnAwake()
        {
            JoinButton.onClick.Add(OnClickJoinButton);
        }

        protected override void OnDispose()
        {
            JoinButton.onClick.RemoveAllListeners();
        }

        private void OnClickJoinButton()
        {
            if (m_dataContext != null)
                GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.JoinTeam(m_dataContext.TeamId);
        }

        public void SetData(MistBriefTeamInfo data)
        {
            m_dataContext = data;

            if (BattleValue != null) BattleValue.text = (data.TeamFightPower.ToRealAbilityNumber()).ToString();
            if (TeamName != null) TeamName.text = string.Format(GameDocument.Instance.StrLib[2080], data.LeaderName, data.MemberIds.count);
        }
    }
}
