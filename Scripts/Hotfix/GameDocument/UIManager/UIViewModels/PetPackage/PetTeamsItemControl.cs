/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2022/2/19 16:47:45
* 文件名：PetTeamsItemControl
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
    public class PetTeamsItemControl : UIControllerBase
    {
        [UIFieldInit("layout")]
        public UnityEngine.UI.VerticalLayoutGroup layout_VerticalLayoutGroup;
        [UIFieldInit("layout")]
        public ETHotfix.UIControlPool layout_UIControlPool;
        public void SetData(List<string> tips)
        {
            layout_UIControlPool.UpdateList<string, PetTeamTip>(tips);
        }
    }
}