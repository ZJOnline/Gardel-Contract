/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/22 13:46:37
* 文件名：CA_DetailContentView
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
    [UIViewModel("CA_DetailContentView", EnumUIType.Window)]
    public partial class CA_DetailContentView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }

        internal void SetData(CrossArenaHonorBigTypeCfg m_bigTypeCfg)
        {
            CA_DetailContent.SetData(m_bigTypeCfg);
        }
    }
}