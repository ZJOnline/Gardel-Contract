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
using ETHotfix.PetUtils;

namespace ETHotfix
{
    public partial class RuneBasePropertyItem : UIControllerBase, IUIPool<RuneBasePropertyData>
    {
        [UIFieldInit("blessAddition")]
        public GameClass.UI.LocalizationText blessAddition_LocalizationText;
        [UIFieldInit("blessAddition")]
        public UnityEngine.UI.ContentSizeFitter blessAddition_ContentSizeFitter;
        [UIFieldInit("onlyNumber")]
        public GameClass.UI.LocalizationText onlyNumber_LocalizationText;
        [UIFieldInit("onlyNumber")]
        public UnityEngine.UI.ContentSizeFitter onlyNumber_ContentSizeFitter;
        [UIFieldInit("name")]
        public GameClass.UI.LocalizationText name;
        [UIFieldInit("number")]
        public GameClass.UI.LocalizationText number_LocalizationText;
        [UIFieldInit("number")]
        public UnityEngine.UI.ContentSizeFitter number_ContentSizeFitter;


        public void PoolSetData(RuneBasePropertyData data)
        {          
            if (data.blessAddition > 0)
            {
                blessAddition_LocalizationText.gameObject.SetActive(true);
                blessAddition_LocalizationText.text = PetTools.LoadPropertyStr(data.propertyType, data.blessAddition);
                number_LocalizationText.gameObject.SetActive(true);
                onlyNumber_LocalizationText.gameObject.SetActive(false);
            }
            else
            {
                blessAddition_LocalizationText.gameObject.SetActive(false);
                number_LocalizationText.gameObject.SetActive(false);
                onlyNumber_LocalizationText.gameObject.SetActive(true);
            }

            name.text = PetTools.GetPropertyNameByType(data.propertyType);
            string numberStr = PetTools.LoadPropertyStr(data.propertyType, data.propertyValue);
            number_LocalizationText.text = numberStr;
            onlyNumber_LocalizationText.text = numberStr;
        }
    }
}