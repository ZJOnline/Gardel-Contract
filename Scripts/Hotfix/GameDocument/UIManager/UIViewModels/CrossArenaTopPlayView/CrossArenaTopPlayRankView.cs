/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/23 14:03:38
* 文件名：CrossArenaTopPlayRankView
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
    /// 巅峰赛结算排行榜
    /// </summary>
    [UIViewModel("CrossArenaTopPlayRankView", EnumUIType.Window)]
    public partial class CrossArenaTopPlayRankView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }
        protected override void OnShow()
        {
            CATopPlayerRankControl.UpdateView(false);
        }
        protected override void OnHide()
        {
        }
    }
}