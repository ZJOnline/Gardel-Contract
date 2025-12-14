/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/11/3 16:11:58
* 文件名：RuneLvlUpTipView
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
    /// 符文升级提示
    /// </summary>
    [UIViewModel("RuneLvlUpTipView", EnumUIType.Window)]
    public partial class RuneLvlUpTipView : UIViewModelBase
    {
        Coroutine cor;
        List<PropertyLvlUpdata> baseList = new List<PropertyLvlUpdata>();
        List<RuneAdditionalLvlUpPropData> exList = new List<RuneAdditionalLvlUpPropData>();
        protected override void OnHide()
        {
            if (cor != null)
            {
                StopCoroutine(cor);
                cor = null;
            }
        }
        public void SetInfo(Rune lastRune, Rune currentRune)
        {
            if (cor != null)
            {
                StopCoroutine(cor);
            }
            cor = StartCoroutine(WaitHide());
            SimpleRuneItem.SetRuneData(currentRune);
            RuneUpLevelItem_RuneUpLevelItem.SetLvl(lastRune.RuneLvl, currentRune.RuneLvl);
            baseList.Clear();
            exList.Clear();
            foreach (var it in currentRune.RuneBaseProperty.Property)
            {
                var item = lastRune.RuneBaseProperty.Property.FirstOrDefault(s => s.PropertyType == it.PropertyType);
                if (item != null)
                {
                    baseList.Add(new PropertyLvlUpdata() { type = it.PropertyType, current = item.PropertyValue, target = it.PropertyValue });
                }
            }
            PropertypBasePropertys_UIControlPool.UpdateList<PropertyLvlUpdata, RuneLvlUpBaseProperty>(baseList);
            if (currentRune.RuneExProperty != null)
            {
                for (int i = 0; i < currentRune.RuneExProperty.Property.Count; i++)
                {
                    var currentEx = new RuneExPropertyData(currentRune, i);
                    RuneExPropertyData oldEx = default;
                    if (lastRune.RuneExProperty != null && lastRune.RuneExProperty.Property.Count > i)
                    {
                        oldEx = new RuneExPropertyData(lastRune, i);
                    }
                    else
                    {
                        oldEx.isLock = true;
                    }
                    exList.Add(new RuneAdditionalLvlUpPropData(oldEx, currentEx));
                }
            }
            PropertyEx_UIControlPool.UpdateList<RuneAdditionalLvlUpPropData, RuneAdditionalLvlUpPropItem>(exList);
            propertyExHead.gameObject.SetActive(exList.Count > 0);
        }
        IEnumerator WaitHide()
        {
            yield return new WaitForSeconds(5);
            Hide();
        }
    }
}