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
    public partial class PropertiesLvlUpItem : UIControllerBase,IUIPool<PropertyLvlUpdata>
    {
        [UIFieldInit("fronPropertyAdd")]
        Text fronPropertyAdd;
        [UIFieldInit("queenPropertyAdd")]
        Text queenPropertyAdd;
        [UIFieldInit("propertyName")]
        Text propertyName;

        public void SetProperty(int type, int current, int target)
        {
            fronPropertyAdd.text = PetTools.LoadPropertyStr(type, current);
            queenPropertyAdd.text = PetTools.LoadPropertyStr(type, target);
            propertyName.text = PetTools.GetPropertyNameByType(type);
        }

        public void PoolSetData(PropertyLvlUpdata data)
        {
            SetProperty(data.type, data.current, data.target); ;
        }
    }
}