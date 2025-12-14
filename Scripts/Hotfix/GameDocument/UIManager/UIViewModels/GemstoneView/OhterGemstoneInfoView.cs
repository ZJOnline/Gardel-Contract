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
    [UIViewModel("OhterGemstoneInfoView", EnumUIType.Window)]
    public partial class OhterGemstoneInfoView : UIViewModelBase
    {
        //PetViewManager manager;
        //string petId;
        //int id;
        //int maxIndex = 2;
        //protected override void OnAwake()
        //{
        //    manager = GameDocument.Instance.PetViewManager;

        //}
        //protected override void OnShow()
        //{
        //}
        //protected override void OnHide()
        //{
        //}
        //public void SetInfo(string petId, int id)
        //{
        //    this.petId = petId;
        //    this.id = id;
        //    var config = manager.FindVoidStoneConfig(id);
        //    VoidStoneInfoItem.SetInfo(id);
        //    foreach (var it in fengeLines)
        //        it.gameObject.SetActive(false);
        //    for (int i = 0; i < config.properties.Count; i++)
        //    {
        //        if (i < maxIndex)
        //            fengeLines[i].gameObject.SetActive(true);
        //    }
        //}
    }
}