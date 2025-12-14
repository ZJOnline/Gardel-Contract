/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/16 14:29:11
* 文件名：CrossArenaCPTeamView
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 新擂台赛队伍
    /// </summary>
    [UIViewModel("CrossArenaCPTeamView", EnumUIType.Window)]
    public partial class CrossArenaCPTeamView : UIViewModelBase, IUIUpdator
    {
        public CpPlayerTeam MyTeam => GameDocument.Instance.CrossArenaCPManager.MyTeam;
        List<CPTeamPlayer> playerList = new List<CPTeamPlayer>();
        CrossArenaCPManager manager;

        const int maxMsgCount = 11;
        float lastRefrshTime;
        float refreshCycle = 20f;

        float lastRefrshCountDwonTime;
        float refreshCountDwonCycle = 0.5f;
        protected override void OnClickMask()
        {

        }
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaCPManager;
            leaveBtn_ButtonEx.onClick.Add(OnLeaveTeam);
            dissolutionBtn_ButtonEx.onClick.Add(OnDissolution);
            applyBtn_ButtonEx.onClick.Add(OnApply);
            BackBtn.onClick.Add(OnQuitTeam);
            enterCopyBtn_ButtonEx.onClick.Add(OnEnterCopy);

        }


        void OnQuitTeam()
        {
            Hide();
            if (manager.IsLeader)
            {
                manager.ReqCS_DisbandCPTeam();
            }
            else
            {
                manager.ReqCS_LeaveCPTeam();
            }
        }

        private void OnEnterCopy()
        {
            manager.ReqCS_ClaimCpCopyInfo();
        }

        private void OnApply()
        {
            GameDocument.Instance.UIManager.ShowUI<CPPlayerHandleListView>().SetData(CPPlayerHandleListView.ViewType.Apply);
        }

        private void OnDissolution()
        {
            manager.ReqCS_DisbandCPTeam();
            Hide();
        }

        private void OnLeaveTeam()
        {
            manager.ReqCS_LeaveCPTeam();
        }
        protected override void OnShow()
        {
            //if (!GameDocument.Instance.UIManager.IsUIViewShowing<CrossArenaCPView>())
            manager.ReqCS_CpEnterScene();
            GameDocument.Instance.CrossArenaCPManager.RedPoint_LookSelfTeam();
            GameDocument.Instance.CrossArenaCPManager.UpdateTeamAction += CrossArenaCPManager_UpdateTeamAction;
            manager.GetCpCopyInfoAction += Manager_GetCpCopyInfoAction;
            manager.UpdateTeamAction += Manager_UpdateTeamAction;
            manager.InitAction += Manager_InitAction;
            manager.InvitePlayerListUpdateAction += CrossArenaCPManager_InvitePlayerJoinTeamAction;
            manager.InviteCpPlayerAction += Manager_InviteCpPlayerAction;
            manager.InitTeamAction += Manager_InitTeamAction;
            manager.LeaveCPTeamActoin += Manager_LeaveCPTeamActoin;


            SetView();
            InitInvitation();
        }

        private void Manager_LeaveCPTeamActoin()
        {
            Hide();
        }

        private void Manager_InitTeamAction()
        {
            SetView();
        }

        private void Manager_InviteCpPlayerAction()
        {
            UpdateInviteList();
        }



        void InitInvitation()
        {
            ScrollView_LoopListView.gameObject.SetActive(false);

            GameDocument.Instance.CrossArenaCPManager.ReqCS_InviteClaimCpPlayers();
        }
        private void CrossArenaCPManager_InvitePlayerJoinTeamAction()
        {
            UpdateInviteList();
        }

        private void UpdateInviteList()
        {
            ScrollView_LoopListView.gameObject.SetActive(true);
            ScrollView_LoopListView.UpdateList<CPTeamPlayer, CPPlayerInvitationItem>(this, GameDocument.Instance.CrossArenaCPManager.CanInviteCpPlayerList);
            if (GameDocument.Instance.CrossArenaCPManager.CanInviteCpPlayerList.Count == 0)
            {
                var size = ScrollView_LoopListView.ScrollRect.content.sizeDelta;
                ScrollView_LoopListView.ScrollRect.content.sizeDelta = new Vector2(size.x, 10);
            }
        }

        private void Manager_InitAction()
        {
            SetView();
        }

        private void Manager_UpdateTeamAction()
        {
            //if (!manager.HasTeam)
            //    Hide();
        }

        private void Manager_GetCpCopyInfoAction()
        {
            if (manager.IsInCpTeamCopy)
            {
                GameDocument.Instance.UIManager.ShowUI<CrossArenaCopyView>();
                Hide();
            }
        }

        private void CrossArenaCPManager_UpdateTeamAction()
        {
            SetView();
        }

        protected override void OnHide()
        {
            if (!GameDocument.Instance.UIManager.IsUIViewShowing<CrossArenaCPView>())
                manager.ReqCS_CpLeaveScene();
            GameDocument.Instance.CrossArenaCPManager.UpdateTeamAction -= CrossArenaCPManager_UpdateTeamAction;
            manager.GetCpCopyInfoAction -= Manager_GetCpCopyInfoAction;
            manager.UpdateTeamAction -= Manager_UpdateTeamAction;
            manager.InitAction -= Manager_InitAction;

            manager.InvitePlayerListUpdateAction -= CrossArenaCPManager_InvitePlayerJoinTeamAction;
            manager.InviteCpPlayerAction -= Manager_InviteCpPlayerAction;
            manager.InitTeamAction -= Manager_InitTeamAction;
            manager.LeaveCPTeamActoin -= Manager_LeaveCPTeamActoin;
        }
        void SetView()
        {
            if (!manager.HasTeam)
                return;
            playerList.Clear();
            if (manager.IsInCpTeamCopy)
            {
                //leaveBtn_ButtonEx.gameObject.SetActive(false);
                //dissolutionBtn_ButtonEx.gameObject.SetActive(false);
                applyBtn_ButtonEx.gameObject.SetActive(false);
            }
            else
            {
                //leaveBtn_ButtonEx.gameObject.SetActive(!manager.IsLeader);
                //dissolutionBtn_ButtonEx.gameObject.SetActive(manager.IsLeader);
                applyBtn_ButtonEx.gameObject.SetActive(manager.IsLeader);
            }
            teamName.text = MyTeam.TeamName;
            id.text = MyTeam.TeamId.ToString();
            for (int i = 0; i < CrossArenaCPManager.TeamPlayerCount; i++)
            {
                if (MyTeam.Players.Count > i)
                {
                    playerList.Add(MyTeam.Players[i]);
                }
                else
                {
                    playerList.Add(null);
                }
            }
            list_UIControlPool.UpdateList<CPTeamPlayer, CrossArenaCPTeamView_Item>(playerList);
            if (MyTeam.LeaderIdx == GameDocument.Instance.PlayerManager.PlayerId)
            {
                enterCopyBtn_ButtonEx.interactable = (MyTeam.Players.Count >= CrossArenaCPManager.TeamPlayerCount);
            }
            else
            {
                enterCopyBtn_ButtonEx.interactable = manager.IsInCpTeamCopy;
            }
            if (MyTeam.AutoJoin)
            {
                autoAgreeJoinToggle_SimpleToggle.ChoesIt();
            }
            else
            {
                autoAgreeJoinToggle_SimpleToggle.NotChoesIt();
            }
        }

        public void OnUpdate()
        {
            if (manager.HasTeam)
            {
                float currentTime = Time.time;
                if (currentTime - lastRefrshCountDwonTime >= refreshCountDwonCycle)
                {
                    var time = manager.MyTeam.AutoDisbandTime - CommonTools.CurrentTimestamp;
                    autoDisband.text = string.Format(GameDocument.Instance.StrLib[1820003], TimeSpan.FromMilliseconds(time).ToAutoDayOrHMS());
                    lastRefrshCountDwonTime = currentTime;
                }
                if (Time.time - lastRefrshTime >= refreshCycle)
                {
                    lastRefrshTime = Time.time;
                    manager.ReqCS_InviteClaimCpPlayers();
                }
            }
            else
            {
                autoDisband.text = string.Empty;
            }
        }
    }
}