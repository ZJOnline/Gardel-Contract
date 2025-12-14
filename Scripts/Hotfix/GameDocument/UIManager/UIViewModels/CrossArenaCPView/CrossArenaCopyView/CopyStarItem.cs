/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/10 15:36:41
* 文件名：CopyStarItem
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
    /// 副本星级控件
    /// </summary>
    public class CopyStarItem : UIControllerBase
    {
        [UIFieldInit("StarCount")]
        public UnityEngine.UI.Text StarCount;
        public void SetStar(int star)
        {
            StarCount.text = star.ToString();
        }
    }
}