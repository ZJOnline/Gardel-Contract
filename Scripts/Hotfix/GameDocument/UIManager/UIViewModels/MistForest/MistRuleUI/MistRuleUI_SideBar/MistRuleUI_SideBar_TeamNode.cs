using ETHotfix.GameManager;
using GameClass;
using SuperScrollView;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;
using ETModel.Proto;
using System.Linq;

namespace ETHotfix
{
    public class MistRuleUI_SideBar_TeamNode : UIControllerBase
    {
        private MistBattleManager BattleManager => GameDocument.Instance.MistBattleManager;
        private MistBattleEnvironment BattleEnv => BattleManager.MistEnv;

        [UIFieldInit("PlayerNode")]
        public GameObject PlayerNode;
        [UIFieldInit("TeamMateNode")]
        public GameObject TeamMateNode;
        [UIFieldInit("TeamListNode")]
        public GameObject TeamListNode;

        [UIFieldInit("PlayerListview")]
        public LoopListView PlayerListView;
        [UIFieldInit("BackButton")]
        public Button PlayerNodeBackButton;

        protected override void OnAwake()
        {
            PlayerNodeBackButton.onClick.Add(OnClickBackButton);
        }

        protected override void OnShow()
        {
            TeamListNode.SetActive(false);
            PlayerNode.SetActive(false);
            TeamMateNode.SetActive(false);

            UpdatePlayerListUI();
            GameDocument.Instance.MistBattleManager.OnPlayerListInRoomChanged += UpdatePlayerListUI;
            if (GameDocument.Instance.MistBattleManager.MistEnv != null)
            {
                if (GameDocument.Instance.MistBattleManager.MistEnv.IsInTeam)
                {
                    ShowNode(TeamMateNode);
                    TeamIdChage(0, GameDocument.Instance.MistBattleManager.MistEnv.TeamId);
                }
                else
                    ShowNode(TeamListNode);
            }

            EventManager.Regist(EventId.OnMistLocalPlayerTeamInfoChanged, MistEnv_OnTeamInfoChanged);
            EventManager.Regist(ETModel.EventId.MistTeamIdChange, TeamIdChage);
            EventManager.Regist(HotfixEventId.MistAddTeammateBtnClicked, OnAddTeammateBtnClicked);

        }

        protected override void OnHide()
        {
            GameDocument.Instance.MistBattleManager.OnPlayerListInRoomChanged -= UpdatePlayerListUI;

            EventManager.UnRegist(EventId.OnMistLocalPlayerTeamInfoChanged, MistEnv_OnTeamInfoChanged);
            EventManager.UnRegist(ETModel.EventId.MistTeamIdChange, TeamIdChage);
            EventManager.UnRegist(HotfixEventId.MistAddTeammateBtnClicked, OnAddTeammateBtnClicked);
        }

        private void OnAddTeammateBtnClicked()
        {
            ShowNode(PlayerNode);
        }

        private void TeamIdChage(object oldValue, object newValue)
        {
            var oldTeamId = (int)oldValue;
            var newTeamId = (int)newValue;
            if (oldTeamId == 0 && newTeamId != 0)
            {
                Debug.Log("Join:" + GameDocument.Instance.MistBattleManager.MistChatChannle + newTeamId);
                GameDocument.Instance.ChatManager.JoinChannelChatServices(GameDocument.Instance.MistBattleManager.MistChatChannle + newTeamId, "迷雾森林队伍");
            }
            if (oldTeamId != 0 && newTeamId == 0)
            {
                Debug.Log("Exit:" + GameDocument.Instance.MistBattleManager.MistChatChannle + newTeamId);
                GameDocument.Instance.ChatManager.ExitChannelChatServices(GameDocument.Instance.MistBattleManager.MistChatChannle + oldTeamId);
            }
        }


        private void OnClickBackButton()
        {
            ShowNode(TeamMateNode);
        }

        protected override void OnDispose()
        {
            PlayerNodeBackButton.onClick.RemoveAllListeners();
        }

        private void UpdatePlayerListUI()
        {
            var playerList = GameDocument.Instance.MistBattleManager.GetPlayerInfoInRoom();
            playerList = playerList.Where(p => p.PlayerId != GameDocument.Instance.PlayerManager.PlayerIdInLong).ToList();
            PlayerListView.UpdateList<BattlePlayerInfo, MistRuleUI_SideBar_PlayerItem>(this, playerList);
        }
        private void MistEnv_OnTeamInfoChanged(object myTeamInfo)
        {
            var mistEnv = GameDocument.Instance.MistBattleManager.MistEnv;
            if (mistEnv == null) return;

            if (!mistEnv.IsInTeam && TeamMateNode.activeSelf)
            {
                ShowNode(TeamListNode);

            }
            else if (mistEnv.IsInTeam && TeamListNode.activeSelf)
            {
                ShowNode(TeamMateNode);

            }
        }

        public void ShowNode(GameObject node)
        {
            TeamListNode.SetActive(false);
            PlayerNode.SetActive(false);
            TeamMateNode.SetActive(false);

            node.SetActive(true);
        }
    }
}
