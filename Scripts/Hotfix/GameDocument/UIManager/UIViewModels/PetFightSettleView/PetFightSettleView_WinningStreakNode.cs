/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/12 14:59:11
* 文件名：PetFightSettleView_WinningStreakNode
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
using ExcelModelBase;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FightLogic_Hotfix.Scripts.Core.Config;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 连胜信息
    /// </summary>
    public class PetFightSettleView_WinningStreakNode : UIControllerBase
    {
        [UIFieldInit("winCount")]
        public UnityEngine.UI.Text winCount;
        [UIFieldInit("winningStreakIcon")]
        public CImage winningStreakIcon;
        // MultiKeyDictionary<WinningStreakConfig> winCfg;
        protected override void OnAwake()
        {
            // winCfg = GameDocument.Instance.ExcelLoader.GetExcelData<WinningStreakConfig>();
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
        /// <param name="winCount">连胜数量</param>
        public void SetData(int winCount)
        {
            ContestArenaUtil.SetWinning(winningStreakIcon, this.winCount, winCount);
        }
    }
}