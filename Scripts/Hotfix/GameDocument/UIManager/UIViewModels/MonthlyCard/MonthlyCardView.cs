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
    [UIViewModel("MonthlyCardView", EnumUIType.Window)]
    public partial class MonthlyCardView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            Mask.Alpha = 0.6f;
        }
        protected override void OnShow()
        {
            GameDocument.Instance.MonthlyCardManager.InitMonthCardAction += MonthlyCardManager_InitMonthCardAction;
            GameDocument.Instance.MonthlyCardManager.RequestClaimMonthCard();
        }
        protected override void OnHide()
        {
            GameDocument.Instance.MonthlyCardManager.InitMonthCardAction -= MonthlyCardManager_InitMonthCardAction;
        }

        private void MonthlyCardManager_InitMonthCardAction()
        {
            CardItem1.SetData(GameDocument.Instance.MonthlyCardManager.MonthCardList[0]);
            CardItem2.SetData(GameDocument.Instance.MonthlyCardManager.MonthCardList[1]);
        }
    }
}