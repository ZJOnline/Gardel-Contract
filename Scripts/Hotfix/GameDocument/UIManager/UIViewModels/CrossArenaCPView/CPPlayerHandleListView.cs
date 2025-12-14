/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/16 14:19:09
* 文件名：CPPlayerHandleListView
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
    /// 新擂台赛组队处理组队申请和组队邀请列表
    /// </summary>
    [UIViewModel("CPPlayerHandleListView", EnumUIType.Window)]
    public partial class CPPlayerHandleListView : UIViewModelBase
    {
        public enum ViewType
        {
            /// <summary>
            /// 加入请求
            /// </summary>
            Apply,
            /// <summary>
            /// 邀请请求
            /// </summary>
            Invitation
        }
        ViewType m_viewType;
        List<InviteCpPlayer> m_PlayerList = new List<InviteCpPlayer>();
        CrossArenaCPManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaCPManager;
            //Btn_Close.onClick.Add(Hide);
            //allNo_ButtonEx.onClick.Add(OnAllNO);
        }

        private void OnAllNO()
        {
            if (m_PlayerList.Count == 0)
                return;
            switch (m_viewType)
            {
                case ViewType.Apply:
                    GameDocument.Instance.CrossArenaCPManager.ReqCS_ClearApplyJoinTeamList();
                    break;
                case ViewType.Invitation:
                    GameDocument.Instance.CrossArenaCPManager.ReqCS_ClearReceiveCpInviteList();
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// 回复玩家申请加入组队消息
        /// </summary>
        /// <param name="isAgree"></param>
        private void CrossArenaCPManager_ReplyJoinTeamAction(string playerIdx, bool isAgree)
        {
            if (isAgree)
            {
                Hide();
                return;
            }
            var player = m_PlayerList.FirstOrDefault((s) => s.PlayerIdx == playerIdx);
            if (player != null)
                m_PlayerList.Remove(player);
            RefreshView();
        }
        /// <summary>
        /// 回复邀请
        /// </summary>
        /// <param name="isAgree"></param>
        private void CrossArenaCPManager_ReplayCpInviteAction(string playerIdx, bool isAgree)
        {
            //if (isAgree)
            //{
            //    // m_PlayerList.Clear();
            //}
            //else
            {
                var player = m_PlayerList.FirstOrDefault((s) => s.PlayerIdx == playerIdx);
                if (player != null)
                    m_PlayerList.Remove(player);
                RefreshView();
            }

        }
        void RefreshView()
        {
            //switch (m_viewType)
            //{
            //    case ViewType.Apply:
            //        numberText.text = GameDocument.Instance.StrLib[80014] + m_PlayerList.Count;
            //        break;
            //    case ViewType.Invitation:
            //        numberText.text = GameDocument.Instance.StrLib[80017] + m_PlayerList.Count;
            //        break;
            //}
            ScrollView_LoopListView.UpdateList<InviteCpPlayer, CPPlayerHandleListItem>(this, m_PlayerList, (s) => s.SetType(m_viewType));
        }

        private void CrossArenaCPManager_UpdateTeamAction()
        {
            bool hasTeam = GameDocument.Instance.CrossArenaCPManager.HasTeam;
            switch (m_viewType)
            {
                case ViewType.Apply:
                    if (!hasTeam)//没有队伍
                    {
                        m_PlayerList.Clear();
                    }
                    else
                    {
                        if (GameDocument.Instance.CrossArenaCPManager.MyTeam.Players.Count >= CrossArenaCPManager.TeamPlayerCount)//队伍已满
                        {
                            m_PlayerList.Clear();
                        }
                    }

                    break;
                case ViewType.Invitation:
                    if (hasTeam)//没有队伍
                    {
                        m_PlayerList.Clear();
                        Hide();
                    }
                    break;
                default:
                    break;
            }
            RefreshView();
        }
        protected override void OnShow()
        {
            GameDocument.Instance.CrossArenaCPManager.ReplayCpInviteAction += CrossArenaCPManager_ReplayCpInviteAction;
            GameDocument.Instance.CrossArenaCPManager.ReplyJoinTeamAction += CrossArenaCPManager_ReplyJoinTeamAction;
            GameDocument.Instance.CrossArenaCPManager.UpdateTeamAction += CrossArenaCPManager_UpdateTeamAction;
            GameDocument.Instance.CrossArenaCPManager.ClearApplyjointeamlistAction += CrossArenaCPManager_ClearApplyjointeamlistAction;
            GameDocument.Instance.CrossArenaCPManager.ClearreceivecpinvitelistAction += CrossArenaCPManager_ClearreceivecpinvitelistAction;
        }

        private void CrossArenaCPManager_ClearreceivecpinvitelistAction()
        {
            m_PlayerList.Clear();
            RefreshView();
        }

        private void CrossArenaCPManager_ClearApplyjointeamlistAction()
        {
            m_PlayerList.Clear();
            RefreshView();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.CrossArenaCPManager.ReplayCpInviteAction -= CrossArenaCPManager_ReplayCpInviteAction;
            GameDocument.Instance.CrossArenaCPManager.ReplyJoinTeamAction -= CrossArenaCPManager_ReplyJoinTeamAction;
            GameDocument.Instance.CrossArenaCPManager.UpdateTeamAction -= CrossArenaCPManager_UpdateTeamAction;
            GameDocument.Instance.CrossArenaCPManager.ClearApplyjointeamlistAction -= CrossArenaCPManager_ClearApplyjointeamlistAction;
            GameDocument.Instance.CrossArenaCPManager.ClearreceivecpinvitelistAction -= CrossArenaCPManager_ClearreceivecpinvitelistAction;
        }
        public void SetData(ViewType viewType)
        {
            m_viewType = viewType;
            switch (viewType)
            {
                case ViewType.Apply:
                    OnApplyJoinTeamList();
                    TitleText.text = GameDocument.Instance.StrLib[80013];
                    //numberText.text = GameDocument.Instance.StrLib[80014] + ColorStringUtil.Zero;
                    //allNo_ButtonEx.gameObject.SetActive(GameDocument.Instance.CrossArenaCPManager.IsLeader);
                    manager.RedPoint_LookNewReciveJoinList();
                    break;
                case ViewType.Invitation:
                    //GameDocument.Instance.CrossArenaCPManager.ReqCS_ReceiveCpInviteList(OnReceiveCpInviteList);
                    OnReceiveCpInviteList();
                    TitleText.text = GameDocument.Instance.StrLib[80016];
                    //numberText.text = GameDocument.Instance.StrLib[80017] + ColorStringUtil.Zero;
                    manager.RedPoint_LookNewReciveInviteList();
                    break;
            }
            RefreshView();
        }
        /// <summary>
        /// 收到邀请
        /// </summary>
        /// <param name="obj"></param>
        private void OnReceiveCpInviteList()
        {
            m_PlayerList = manager.InviteCpPlayers;
            RefreshView();
        }
        /// <summary>
        /// 收到加入请求
        /// </summary>
        /// <param name="obj"></param>
        private void OnApplyJoinTeamList()
        {
            m_PlayerList = manager.RecveJoinCpPlayers;
            RefreshView();
        }
    }
}