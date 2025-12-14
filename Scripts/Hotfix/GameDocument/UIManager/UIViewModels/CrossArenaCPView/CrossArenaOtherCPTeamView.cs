/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/28 19:34:59
* 文件名：CrossArenaOtherCPTeamView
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
    /// 【本类功能简述】
    /// </summary>
    [UIViewModel("CrossArenaOtherCPTeamView", EnumUIType.Window)]
    public partial class CrossArenaOtherCPTeamView : UIViewModelBase
    {
        public CpPlayerTeam MyTeam => GameDocument.Instance.CrossArenaCPManager.MyTeam;
        List<CPTeamPlayer> playerList = new List<CPTeamPlayer>();
        CrossArenaCPManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaCPManager;
            applyBtn_ButtonEx.onClick.Add(OnApply);
            Close.onClick.Add(Hide);
        }

        private void OnApply()
        {
            //manager.ReqApplyJoinCPTeam();
        }

        protected override void OnShow()
        {
            GameDocument.Instance.CrossArenaCPManager.UpdateTeamAction += CrossArenaCPManager_UpdateTeamAction;
            SetView();
        }

        private void CrossArenaCPManager_UpdateTeamAction()
        {
            SetView();
        }

        protected override void OnHide()
        {
            GameDocument.Instance.CrossArenaCPManager.UpdateTeamAction -= CrossArenaCPManager_UpdateTeamAction;
        }
        void SetView()
        {
            playerList.Clear();
            teamName.text = GameDocument.Instance.StrLib[2390] + MyTeam.TeamName;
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
        }

    }
}