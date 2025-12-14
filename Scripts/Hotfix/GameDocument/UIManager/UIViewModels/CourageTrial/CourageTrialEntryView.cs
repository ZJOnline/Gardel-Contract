using ETHotfix.GameManager;
using Excel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;
using System;
using UnityEngine.EventSystems;
using ETHotfix.Proto;

namespace ETHotfix
{
    [UIViewModel("CourageTrialEntryView", EnumUIType.Page)]
    public partial class CourageTrialEntryView : UIViewModelBase
    {
        //public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_BreaveChallenge;
        //CourageTrialManager manager;
        //ChallengeProgress initData;
        //protected override void OnAwake()
        //{
        //    base.OnAwake();
        //    manager = GameDocument.Instance.CourageTrialManager;
        //    initData = manager.InitData;
        //    for (int i = 0; i < gradeDifficulty.Count; i++)
        //    {
        //        SetItem(gradeDifficulty[i], i + 1);
        //    }
        //    back_ButtonEx.onClick.Add(() =>
        //    {
        //        GameDocument.Instance.UIManager.ShowUI<MainView>();
        //    });
        //    shopBtn_ButtonEx.onClick.Add(() =>
        //    {
        //        ShopView.ShowShopByID(ShopTypeEnum.StePet);
        //    });
        //    goldCurrencyBar.SetType(MoneyType.Gold);
        //    diamondCurrencyBar.SetType(MoneyType.Diamond);
        //}
        //void SetItem(Button item, int difficulty)
        //{
        //    bool isLock = initData.DifficultyProgress + 1 < difficulty;
        //    item.transform.Find("Lock").gameObject.SetActive(isLock);
        //    if (isLock)
        //    {
        //        if (difficulty == 2)
        //        {
        //            item.transform.Find("Lock/Text").SetText(GameDocument.Instance.StrLib[939]);
        //        }
        //        else if (difficulty == 3)
        //        {
        //            item.transform.Find("Lock/Text").SetText(GameDocument.Instance.StrLib[940]);
        //        }
        //        else if (difficulty == 4)
        //        {
        //            item.transform.Find("Lock/Text").SetText(GameDocument.Instance.StrLib[941]);
        //        }
        //    }
        //    item.interactable = !isLock;
        //    item.transform.Find("layout/FightNumber").SetText(manager.recommondFightValue[difficulty - 1].ToKMString());
        //    item.AddListener(UnityEngine.EventSystems.EventTriggerType.PointerClick, OnChoesDiffculty);
        //}

        //private void OnChoesDiffculty(BaseEventData obj)
        //{
        //    if (obj is PointerEventData)
        //    {
        //        PointerEventData pointClick = (PointerEventData)obj;
        //        int difficulty = pointClick.pointerPress.transform.parent.GetSiblingIndex() + 1;
        //        if (initData.DifficultyProgress + 1 >= difficulty)
        //            manager.ChoesDifficultyRequest(difficulty);
        //    }
        //}


    }


}