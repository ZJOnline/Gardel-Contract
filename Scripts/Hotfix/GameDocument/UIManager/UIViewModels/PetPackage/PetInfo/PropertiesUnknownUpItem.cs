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
    /// 增加属性为未知数
    /// </summary>
    public partial class PropertiesUnknownUpItem : UIControllerBase, IUIPool<PropertyLvlUpdata>
    {
        [UIFieldInit("propertyName")]
        public GameClass.UI.LocalizationText propertyName;
        [UIFieldInit("fronPropertyAdd")]
        public UnityEngine.UI.Text fronPropertyAdd;


        public void SetProperty(int type, int current, int target)
        {
            fronPropertyAdd.text = PetTools.LoadPropertyStr(type, current);
            propertyName.text = PetTools.GetPropertyNameByType(type);
        }

        public void PoolSetData(PropertyLvlUpdata data)
        {
            SetProperty(data.type, data.current, data.target); ;
        }
    }
}