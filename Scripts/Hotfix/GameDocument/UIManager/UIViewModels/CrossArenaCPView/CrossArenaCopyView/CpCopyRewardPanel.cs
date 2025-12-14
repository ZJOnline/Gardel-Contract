/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/10 10:48:00
* 文件名：CpCopyRewardPanel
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
    public class CpCopyRewardPanel : UIControllerBase
    {
        [UIFieldInit("PointAndProgressPanel")]
        public ETHotfix.PointAndProgressPanel PointAndProgressPanel;


        CrossArenaCPManager manager;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.CrossArenaCPManager;
        }
        protected override void OnShow()
        {
            manager.GetCpCopyInfoAction += Manager_GetCpCopyInfoAction;
            manager.CopyPlayerUpdateAction += Manager_CopyPlayerUpdateAction;
        }

        private void Manager_CopyPlayerUpdateAction(CpCopyPlayer obj)
        {
            PointAndProgressPanel.UpdateView<IStagePoint, CpCopyRewardItem>(manager.TeamStar, GameDocument.Instance.CrossArenaCPManager.CpTeamRewardDataList);
        }

        protected override void OnHide()
        {
            manager.GetCpCopyInfoAction -= Manager_GetCpCopyInfoAction;
            manager.CopyPlayerUpdateAction -= Manager_CopyPlayerUpdateAction;
        }

        private void Manager_GetCpCopyInfoAction()
        {
            PointAndProgressPanel.InitAwards<IStagePoint, CpCopyRewardItem>(manager.TeamStar, GameDocument.Instance.CrossArenaCPManager.CpTeamRewardDataList);
        }
    }
}