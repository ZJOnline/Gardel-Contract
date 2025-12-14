/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/1/16 17:12:45
* 文件名：ContestArenaHonorLvlUpItem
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
    public class ContestArenaHonorLvlUpItem : UIControllerBase, IUIPool<CrossArenaVipModuleCfg>
    {
        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text;

        public void PoolSetData(CrossArenaVipModuleCfg data)
        {
            Text.text = GameDocument.Instance.StrLib[data.desc];
        }
    }
}