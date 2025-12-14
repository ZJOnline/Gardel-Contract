/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/16 14:20:59
* 文件名：CPPlayerInvitationListView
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
    /// 新擂台赛可邀请列表
    /// </summary>
    [UIViewModel("CPPlayerInvitationListView", EnumUIType.Window)]
    public partial class CPPlayerInvitationListView : UIViewModelBase
    {
        protected override void OnShow()
        {
            ScrollView_LoopListView.gameObject.SetActive(false);
            GameDocument.Instance.CrossArenaCPManager.InviteCpFrinedPlayerAction += CrossArenaCPManager_InviteCpPlayerAction;
            GameDocument.Instance.CrossArenaCPManager.InvitePlayerListUpdateAction += CrossArenaCPManager_InvitePlayerJoinTeamAction;
            GameDocument.Instance.CrossArenaCPManager.ReqCS_FriendClaimCanInviteCpPlayer();
        }

        private void CrossArenaCPManager_InvitePlayerJoinTeamAction()
        {
            UpdateView();
        }

        private void UpdateView()
        {
            ScrollView_LoopListView.gameObject.SetActive(true);
            ScrollView_LoopListView.UpdateList<CpFriendPlayer, CPPlayerInvitationListItem>(this, GameDocument.Instance.CrossArenaCPManager.CanInviteFriendPlayerList);
        }

        private void CrossArenaCPManager_InviteCpPlayerAction()
        {
            UpdateView();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.CrossArenaCPManager.InviteCpFrinedPlayerAction -= CrossArenaCPManager_InviteCpPlayerAction;
            GameDocument.Instance.CrossArenaCPManager.InvitePlayerListUpdateAction -= CrossArenaCPManager_InvitePlayerJoinTeamAction;
        }
    }
}