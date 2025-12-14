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
    [UIViewModel("SelfChooesTreasureChestView", EnumUIType.Window)]
    public partial class SelfChooesTreasureChestView : UIViewModelBase
    {
        TreasureChestItem treasureChestItem;
        ChooesTreasureItem seletedItem;
        public System.Action<RewardView, int> ClickAction;
        protected override void OnAwake()
        {
            Btn_Yellow_ButtonEx.onClick.Add(OnClick);
            Btn_Close.onClick.Add(Hide);
        }

        private void OnClick()
        {
            int index = treasureChestItem.ChooesAwards.IndexOf(seletedItem.rewardView);
            ClickAction?.Invoke(seletedItem.rewardView, index);
            Hide();
        }

        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
            seletedItem = null;
        }
        public void SetData(TreasureChestItem treasureChestItem, int number, System.Action<RewardView, int> okAction)
        {
            this.treasureChestItem = treasureChestItem;
            List_UIControlPool.UpdateList<RewardView, ChooesTreasureItem>(treasureChestItem.ChooesAwards);
            List_UIControlPool.Forech<ChooesTreasureItem>((item) => item.selectedAction = OnSelet);
            Btn_Yellow_ButtonEx.interactable = false;
            ClickAction = okAction;
            TitleText_LocalizationText.text = GameDocument.Instance.StrLib[treasureChestItem.item.name];
            Tip.text = string.Format(GameDocument.Instance.StrLib[1772], seletedItem == null ? 0 : 1);
            Tip1.text = string.Format(GameDocument.Instance.StrLib[500], number, GameDocument.Instance.StrLib[treasureChestItem.item.name].SetNameByQuality(treasureChestItem.item.quality));
        }

        private void OnSelet(ChooesTreasureItem obj)
        {
            if (seletedItem != null)
            {
                seletedItem.SetSeleted(false);
                if (seletedItem == obj)
                {
                    seletedItem = null;
                    Btn_Yellow_ButtonEx.interactable = false;
                    Tip.text = string.Format(GameDocument.Instance.StrLib[1772], seletedItem == null ? 0 : 1);
                    return;
                }
            }
            seletedItem = obj;
            seletedItem.SetSeleted(true);
            Btn_Yellow_ButtonEx.interactable = seletedItem != null;
            Tip.text = string.Format(GameDocument.Instance.StrLib[1772], seletedItem == null ? 0 : 1);
        }
    }
}