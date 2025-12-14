using GameClass;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;
using ETModel.Proto;

namespace ETHotfix
{
    public class MistRuleUI_SideBar_TeamMateNode : UIControllerBase
    {
        [UIFieldInit("TeamMateItemList")]
        public List<MistRuleUI_TeamMateItem> TeamMateItemList = new List<MistRuleUI_TeamMateItem>();
        [UIFieldInit("AttIncreaseText")]
        public Text AttIncreaseText;
        [UIFieldInit("LeaveTeam")]
        public Button LeaveTeamButton;

        protected override void OnAwake()
        {
            LeaveTeamButton.onClick.Add(OnClickLeaveTeam);
        }

        protected override void OnDispose()
        {
            LeaveTeamButton.onClick.RemoveAllListeners();
        }

        private void MistEnv_OnTeamInfoChanged(object myTeamInfo)
        {
            _UpdateTeamMateListUI();
        }

        private void OnClickLeaveTeam()
        {
            GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.LeaveTeam();
        }

        protected override void OnShow()
        {
            EventManager.Regist(EventId.OnMistLocalPlayerTeamInfoChanged, MistEnv_OnTeamInfoChanged);
            _UpdateTeamMateListUI();
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.OnMistLocalPlayerTeamInfoChanged, MistEnv_OnTeamInfoChanged);
        }

        private void _UpdateTeamMateListUI()
        {
            var teammateInfos = GetTeammateInfo();
            teammateInfos = teammateInfos.OrderByDescending(t => t.PlayerId == GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.LeaderPlayerId).ToList();
            for (int i = 0; i < TeamMateItemList.Count; i++)
            {
                if (teammateInfos.Count > i)
                    TeamMateItemList[i].SetData(teammateInfos[i]);
                else
                    TeamMateItemList[i].SetData(null);
            }

            AttIncreaseText.text = string.Format(
                GameDocument.Instance.StrLib[2000],
                GameDocument.Instance.MistBattleManager.MistEnv.TeamSystem.TeamAttIncrease);
        }

        public List<BattlePlayerInfo> GetTeammateInfo()
        {
            List<BattlePlayerInfo> teammateInfoWithoutSelf = new List<BattlePlayerInfo>();
            foreach (var playerId in GameDocument.Instance.MistBattleManager.MistEnv.TeamMember)
            {
                var playerInfo = GameDocument.Instance.MistBattleManager.GetPlayerInfo(playerId);
                teammateInfoWithoutSelf.Add(playerInfo);
            }

            return teammateInfoWithoutSelf;
        }
    }
}
