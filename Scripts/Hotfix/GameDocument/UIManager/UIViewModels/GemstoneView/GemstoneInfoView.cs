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
    [UIViewModel("GemstoneInfoView", EnumUIType.Window)]
    public partial class GemstoneInfoView : UIViewModelBase
    {
        //PetViewManager manager;
        //string petId;
        //int id;
        //protected override void OnAwake()
        //{
        //    manager = GameDocument.Instance.PetViewManager;
        //    Btn_Close.onClick.Add(Hide);
        //    ExchangeBtn_ButtonEx.onClick.Add(OnExchange);
        //    LvlUpBtn_ButtonEx.onClick.Add(OnLvlUp);
        //}

        //private void OnLvlUp()
        //{
        //    GameDocument.Instance.UIManager.ShowUI<GemstoneLvlUpView>().SetInfo(petId, true, id);
        //    Hide();
        //}

        //private void OnExchange()
        //{
        //    GameDocument.Instance.UIManager.ShowUI<GemstoneLvlUpView>().SetInfo(petId, false, id);
        //    Hide();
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
        //    LvlUpBtn_ButtonEx.gameObject.SetActive(!(config.rarity >= manager.MaxVoidStoneCfg.rarity && config.lv >= manager.MaxVoidStoneCfg.lv));
        //}
    }
}