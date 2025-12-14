/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/11/3 17:14:41
* 文件名：RuneAdditionalPropertyItem
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.PetUtils;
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
    /// 符文额外属性
    /// </summary>
    public class RuneAdditionalPropertyItem : UIControllerBase, IUIPool<RuneExPropertyData>
    {
        [UIFieldInit("number")]
        public GameClass.UI.LocalizationText number;
        [UIFieldInit("range")]
        public GameClass.UI.LocalizationText range;

        public void PoolSetData(RuneExPropertyData data)
        {
            range.text = PetTools.GetRuneExRangePropStr(data.propertyType, data.minNumber, data.maxNumber);
            number.text = PetTools.LoadPropertyStr(data.propertyType, data.propertyValue);
        }
    }
}