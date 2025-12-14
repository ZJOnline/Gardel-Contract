using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using ETHotfix.PetUtils;

namespace ETHotfix
{
    /// <summary>
    /// 有增加属性的属性变化条
    /// </summary>
    public partial class PropertiesLvlUpWithAddItem : UIControllerBase, IUIPool<PropertyLvlUpdata>
    {
        [UIFieldInit("propertyName")]
        public GameClass.UI.LocalizationText propertyName;
        [UIFieldInit("fronPropertyAdd")]
        public UnityEngine.UI.Text fronPropertyAdd;
        [UIFieldInit("queenPropertyAdd")]
        public UnityEngine.UI.Text queenPropertyAdd;
        [UIFieldInit("changeProperty")]
        public UnityEngine.UI.Text changeProperty;

        public void SetProperty(int type, int current, int target)
        {
            fronPropertyAdd.text = PetTools.LoadPropertyStr(type, current);
            queenPropertyAdd.text = PetTools.LoadPropertyStr(type, target);
            propertyName.text = PetTools.GetPropertyNameByType(type);
            string changeStr = PetTools.LoadPropertyStr(type, target - current);
            if (target >= current)
            {
                changeStr = ColorStringUtil.JiaHao + changeStr;
            }
            changeStr = changeStr.SetColorByForamt(target >= current ? ColorStringUtil.greenFromat : ColorStringUtil.redFromat);
            changeProperty.text = changeStr;
        }

        public void PoolSetData(PropertyLvlUpdata data)
        {
            SetProperty(data.type, data.current, data.target); ;
        }
    }
}