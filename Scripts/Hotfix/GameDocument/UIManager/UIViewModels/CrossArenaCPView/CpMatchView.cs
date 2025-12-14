/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/1 11:24:02
* 文件名：CpMatchView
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
    [UIViewModel("CpMatchView", EnumUIType.Window)]
    public partial class CpMatchView : UIViewModelBase, IUIUpdator
    {
        float startTime;
        protected override void OnAwake()
        {
            CancleMatchBtn_ButtonEx.onClick.Add(OnCancleMatch);
        }

        private void OnCancleMatch()
        {
            GameDocument.Instance.CrossArenaCPManager.ReqCpCancelMatch(Hide);
        }

        protected override void OnShow()
        {
            GameDocument.Instance.CrossArenaCPManager.UpdateTeamAction += CrossArenaCPManager_UpdateTeamAction;
            startTime = Time.time;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.CrossArenaCPManager.UpdateTeamAction -= CrossArenaCPManager_UpdateTeamAction;
        }

        private void CrossArenaCPManager_UpdateTeamAction()
        {
            if (GameDocument.Instance.CrossArenaCPManager.HasTeam)
                Hide();
        }

        public void OnUpdate()
        {
            float time = Time.time - startTime;
            TimeText.text = TimeSpan.FromSeconds(time).ToAutoDayOrHMS();
        }
    }
}