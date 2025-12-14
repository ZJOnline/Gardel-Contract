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
    public partial class RuneIntensifyItem : UIControllerBase
    {
        [UIFieldInit("runePropertyItem")]
        public ETHotfix.RunePropertyItem runePropertyItem_RunePropertyItem;
        [UIFieldInit("runePropertyItem")]
        public UnityEngine.UI.VerticalLayoutGroup runePropertyItem_VerticalLayoutGroup;
        [UIFieldInit("runePropertyItem")]
        public UnityEngine.UI.ContentSizeFitter runePropertyItem_ContentSizeFitter;
        [UIFieldInit("qianghuaEffect")]
        public UnityEngine.GameObject qianghuaEffect;
        [UIFieldInit("RuneUpLevelItem")]
        public UnityEngine.UI.Image RuneUpLevelItem_Image;
        [UIFieldInit("RuneUpLevelItem")]
        public ETHotfix.RuneUpLevelItem RuneUpLevelItem_RuneUpLevelItem;
        [UIFieldInit("PropertypBasePropertys")]
        public ETHotfix.UIControlPool PropertypBasePropertys_UIControlPool;
        [UIFieldInit("PropertypBasePropertys")]
        public UnityEngine.UI.VerticalLayoutGroup PropertypBasePropertys_VerticalLayoutGroup;


        Rune runeData;
        List<PropertyLvlUpdata> baseList = new List<PropertyLvlUpdata>();
        public void SetInfo(Rune rune, int targetLvl,int currentLvl)
        {
            runeData = rune;
            baseList.Clear();
            foreach (var it in runeData.RuneBaseProperty.Property)
            {
                int targetPuneProperty = PetTools.LoadBaseproperties(it.PropertyType, runeData.RuneBookId, targetLvl);
                baseList.Add(new PropertyLvlUpdata() { type = it.PropertyType, current = it.PropertyValue, target = targetPuneProperty });
            }
            PropertypBasePropertys_UIControlPool.UpdateList<PropertyLvlUpdata, RuneLvlUpBaseProperty>(baseList);

            runePropertyItem_RunePropertyItem.LoadPackageRuneInfo(runeData, currentLvl);
        }
        public void SetLvl(int id, int currentLvl, int targetLvl)
        {
            RuneUpLevelItem_RuneUpLevelItem.SetLvl(currentLvl, targetLvl);
        }
        public void PlayLvlChangeEffect()
        {
            RuneUpLevelItem_RuneUpLevelItem.PlayEffect();
            PropertypBasePropertys_UIControlPool.Forech<RuneLvlUpBaseProperty>((it) => (it).PlayEffect());
        }
        public void ShowEffect(bool enable)
        {
            qianghuaEffect.SetActive(enable);
        }
        public void PlayPropertyEffect(List<int> indexs)
        {
            runePropertyItem_RunePropertyItem.PlayPropertyEffect(indexs);
        }
    }

}