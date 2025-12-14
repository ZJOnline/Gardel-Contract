using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;

namespace ETHotfix
{
    [UIViewModel("ExchangeOptionSelector", EnumUIType.Window)]
    public partial class ExchangeOptionSelector : UIViewModelBase
    {
        public ActivityExchange.ExchangeSlot DataContext { get; private set; }

        protected override void OnAwake()
        {
            SelectBtn_ButtonEx.onClick.Add(OnClickSelect);
        }

        private void OnClickSelect()
        {
            if (DataContext != null)
                DataContext.SetSelection(ExchangeItemUI.CurrentSelect);

            Hide();
        }

        public void SetData(ActivityExchange.ExchangeSlot slot)
        {
            DataContext = slot;
            List<ExchangeItem> allItems = new List<ExchangeItem>();
            foreach (var option in DataContext.ExchangeFilters)
            {
                foreach (var exchangeItem in option.optionContentList)
                {
                    if (exchangeItem.ItemType != RewardTypeEnum.RteGold &&
                        exchangeItem.ItemType != RewardTypeEnum.RteDiamond)
                    {
                        if (exchangeItem.ItemCount == 0)
                            continue;
                    }
                    allItems.Add(exchangeItem);
                }
            }

            ExchangeItemUI.CurrentSelect = DataContext.Selection;
            OptionList_LoopListView.UpdateList<ExchangeItem, ExchangeItemUI>(this, allItems, (exchangeItem) =>
            {
                exchangeItem.SetHostSlot(DataContext);
            });
        }
    }
}
