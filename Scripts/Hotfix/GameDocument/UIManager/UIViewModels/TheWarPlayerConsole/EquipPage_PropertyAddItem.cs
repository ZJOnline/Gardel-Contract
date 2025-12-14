using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using FightLogic_Hotfix.Scripts.Skill;
using GPCommon;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    public class EquipPage_PropertyAddItem : UIControllerBase
    {
        [UIFieldInit("pName")]
        public Text pName;
        [UIFieldInit("pValueAdd")]
        public Text pValue;

        public void SetBuffData(TheWarItem.BuffDescribtor buffDescribtor)
        {
            pName.text = buffDescribtor.GetPropertyName();
            pValue.text = buffDescribtor.IsPerValue ? $"{((int)buffDescribtor.Value)}%" : $"+{buffDescribtor.Value.ToKMString()}";
        }
    }
}
