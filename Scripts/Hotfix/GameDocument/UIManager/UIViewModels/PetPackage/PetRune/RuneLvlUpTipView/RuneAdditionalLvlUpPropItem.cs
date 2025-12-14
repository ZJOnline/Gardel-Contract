/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/11/3 16:26:58
* 文件名：RuneAdditionalLvlUpPropItem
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
    public class RuneAdditionalLvlUpPropData
    {
        public RuneExPropertyData Last;
        public RuneExPropertyData Current;
        public RuneAdditionalLvlUpPropData(RuneExPropertyData old, RuneExPropertyData current)
        {
            Last = old;
            Current = current;
        }
    }
    /// <summary>
    /// 符文额外属性提升
    /// </summary>
    public class RuneAdditionalLvlUpPropItem : UIControllerBase, IUIPool<RuneAdditionalLvlUpPropData>
    {
        [UIFieldInit("PropertyItem")]
        public UnityEngine.UI.HorizontalLayoutGroup PropertyItem_HorizontalLayoutGroup;
        [UIFieldInit("PropertyItem")]
        public ETHotfix.RuneAdditionalPropertyItem PropertyItem_RuneAdditionalPropertyItem;
        [UIFieldInit("jiantou")]
        public UnityEngine.GameObject jiantou;
        [UIFieldInit("lastProperty")]
        public UnityEngine.UI.HorizontalLayoutGroup lastProperty_HorizontalLayoutGroup;
        [UIFieldInit("lastProperty")]
        public ETHotfix.RuneAdditionalPropertyItem lastProperty_RuneAdditionalPropertyItem;
        [UIFieldInit("unLockItem")]
        public UnityEngine.GameObject unLockItem;
        [UIFieldInit("currentProperty")]
        public UnityEngine.UI.HorizontalLayoutGroup currentProperty_HorizontalLayoutGroup;
        [UIFieldInit("currentProperty")]
        public ETHotfix.RuneAdditionalPropertyItem currentProperty_RuneAdditionalPropertyItem;
        [UIFieldInit("propettyName")]
        public GameClass.UI.LocalizationText propettyName_LocalizationText;
        [UIFieldInit("propettyName")]
        public UnityEngine.UI.ContentSizeFitter propettyName_ContentSizeFitter;


        public void PoolSetData(RuneAdditionalLvlUpPropData data)
        {
            propettyName_LocalizationText.text = PetTools.GetPropertyNameByType(data.Current.propertyType);
            lastProperty_RuneAdditionalPropertyItem.Show();
            if (data.Last.isLock)
            {
                currentProperty_RuneAdditionalPropertyItem.Hide();
                jiantou.gameObject.SetActive(false);
                lastProperty_RuneAdditionalPropertyItem.PoolSetData(data.Current);
                unLockItem.gameObject.SetActive(true);
            }
            else
            {
                jiantou.gameObject.SetActive(true);
                currentProperty_RuneAdditionalPropertyItem.Show();
                currentProperty_RuneAdditionalPropertyItem.PoolSetData(data.Current);
                unLockItem.gameObject.SetActive(false);
                lastProperty_RuneAdditionalPropertyItem.PoolSetData(data.Last);
            }
        }
    }
}