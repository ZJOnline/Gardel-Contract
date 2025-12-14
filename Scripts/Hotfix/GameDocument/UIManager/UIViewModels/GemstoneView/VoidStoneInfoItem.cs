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

namespace ETHotfix
{
    public partial class VoidStoneInfoItem : UIControllerBase
    {
        //[UIFieldInit("name")]
        //public GameClass.UI.LocalizationText name;
        //[UIFieldInit("layout")]
        //public UnityEngine.UI.VerticalLayoutGroup layout_VerticalLayoutGroup;
        //[UIFieldInit("layout")]
        //public ETHotfix.UIControlPool layout_UIControlPool;
        //[UIFieldInit("layout")]
        //public UnityEngine.UI.ContentSizeFitter layout_ContentSizeFitter;
        //[UIFieldInit("CommItem")]
        //public ETHotfix.CommItem CommItem;


        //PetViewManager manager;
        //List<PropertyData> propertyDatas = new List<PropertyData>();
        //const string Prefix = "+";
        //protected override void OnAwake()
        //{
        //    manager = GameDocument.Instance.PetViewManager;
        //}
        //public void SetInfo(int id)
        //{
        //    propertyDatas.Clear();
        //    var config = manager.FindVoidStoneConfig(id);
        //    CommItem.SetData(new RewardView(RewardTypeEnum.RteVoidStone, id, 1));
        //    name.text = GameDocument.Instance.StrLib[config.name].SetNameByQuality(config.rarity);
        //    foreach (var it in config.properties)
        //    {
        //        propertyDatas.Add(new PropertyData() { type = it[0], number = it[1], prefix = Prefix });
        //    }
        //    layout_UIControlPool.UpdateList<PropertyData, PropertyItem>(propertyDatas);
        //}
    }
}