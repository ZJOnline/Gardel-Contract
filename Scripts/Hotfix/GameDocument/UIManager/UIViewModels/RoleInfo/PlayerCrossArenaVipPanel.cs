/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/1/21 20:32:01
* 文件名：PlayerCrossArenaVipPanel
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
    public class PlayerCrossArenaVipPanel : UIControllerBase
    {
        [UIFieldInit("Grid")]
        public ETHotfix.UIControlPool Grid_UIControlPool;
        [UIFieldInit("Grid")]
        public UnityEngine.UI.ContentSizeFitter Grid_ContentSizeFitter;
        [UIFieldInit("Grid")]
        public UnityEngine.UI.GridLayoutGroup Grid_GridLayoutGroup;
        public void SetLvl(int lvGrade)
        {
            if (lvGrade == 0)
            {
                Grid_UIControlPool.Hide();
            }
            else
            {
                Grid_UIControlPool.Show();
                var list = GameDocument.Instance.CrossArenaVipModuleManager.GetModuleListByVipLvl(lvGrade);
                Grid_UIControlPool.UpdateList<CrossArenaVipModuleCfg, ContestArenaModuleIcon>(list);
            }
        }
    }
}