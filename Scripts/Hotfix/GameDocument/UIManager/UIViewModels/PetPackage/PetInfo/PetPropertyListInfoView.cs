/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/11/24 14:57:43
* 文件名：PetPropertyListInfoView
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
    [UIViewModel("PetPropertyListInfoView", EnumUIType.Window)]
    public partial class PetPropertyListInfoView : UIViewModelBase
    {
        private List<int> sortProperties;
        List<PetPropertyData> petPropertyDatas = new List<PetPropertyData>();
        protected override void OnAwake()
        {
            sortProperties = GameDocument.Instance.GameConfig.showoderpropertys;
            Btn_Close.onClick.Add(Hide);
        }
        public void SetInfo(PetInfo petInfo)
        {
            petPropertyDatas.Clear();
            Dictionary<int, long> petPropertty = petInfo.SumProperty;
            foreach (var it in sortProperties)
            {
                int key = (int)it;
                long number = 0;
                if (petPropertty.ContainsKey(key))
                {
                    number = petPropertty[key];
                }
                PetPropertyData petPropertyData = new PetPropertyData((PetProperty)key, number);
                petPropertyDatas.Add(petPropertyData);
            }
            list_UIControlPool.UpdateList<PetPropertyData, PropertyItem>(petPropertyDatas);
        }
    }
}