/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/8/12 20:08:53
* 文件名：TeamVibrationSkillsView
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
    /// 
    /// </summary>
    [UIViewModel("TeamVibrationSkillsView", EnumUIType.Window)]
    public partial class TeamVibrationSkillsView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="enableInfos">激活的共鸣</param>
        /// <param name="disbaleInfos">未激活的共鸣</param>
        public void SetInfo(List<VibrationInfo> enableInfos, List<VibrationInfo> disbaleInfos)
        {         
            enableSkills_LoopListView.UpdateList<VibrationInfo, VibrationSkillIcon>(this, enableInfos);
            dsiableSkills_LoopListView.UpdateList<VibrationInfo, VibrationSkillIcon>(this, disbaleInfos);
            enableSkills_LoopListView.MovePanelToItemIndex(0, 0);
            dsiableSkills_LoopListView.MovePanelToItemIndex(0, 0);
            NoEnableTip.gameObject.SetActive(enableInfos.Count <= 0);
            NoDsiableTip.gameObject.SetActive(disbaleInfos.Count <= 0);
        }
    }
}