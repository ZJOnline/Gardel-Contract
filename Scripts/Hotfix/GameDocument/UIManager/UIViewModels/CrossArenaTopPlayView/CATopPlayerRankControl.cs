/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/23 19:28:49
* 文件名：CATopPlayerRankControl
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
    public class CATopPlayerRankControl : UIControllerBase
    {
        [UIFieldInit("GroupName")]
        public UnityEngine.UI.Text GroupName;
        [UIFieldInit("LoopListScrollView")]
        public UnityEngine.UI.ScrollRect LoopListScrollView_ScrollRect;
        [UIFieldInit("LoopListScrollView")]
        public SuperScrollView.LoopListView LoopListScrollView_LoopListView;
        CrossArenaTopPlayManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaTopPlayManager;
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="isSort">是否排序</param>
        public void UpdateView(bool isSort)
        {

            if (isSort)
            {
                List<CrossArenaTopPlayDB> playerList = manager.Data.Group.OrderByDescending((s) => s.Grade).ToList();
                for (int i = 0; i < playerList.Count; i++)
                {
                    playerList[i].Sort = i + 1;
                }
                LoopListScrollView_LoopListView.UpdateList<CrossArenaTopPlayDB, CATopPlayerRankItem>(this, playerList);
            }
            else
            {
                List<CrossArenaTopPlayDB> playerList = manager.Data.Group.OrderBy((s) => s.Sort).ToList();
                LoopListScrollView_LoopListView.UpdateList<CrossArenaTopPlayDB, CATopPlayerRankItem>(this, playerList);
            }
            GroupName.text = string.Format(GameDocument.Instance.StrLib[84006], manager.Data.GroupName);
        }
    }
}