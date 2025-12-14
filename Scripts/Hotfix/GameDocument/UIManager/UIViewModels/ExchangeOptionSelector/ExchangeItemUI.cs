using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;

namespace ETHotfix
{
    public class ExchangeItemUI : UIControllerBase, IUIUpdator, ILoopListItem<ExchangeItem>
    {
        [UIFieldInit("RemainCount")]
        private Text CountText;
        [UIFieldInit("CommItem")]
        private CommItem CommItem;
        [UIFieldInit("NotEnoughMask")]
        private GameObject NotEnoughMask;
        [UIFieldInit("SelectFlag")]
        private GameObject SelectFlag;

        public static ExchangeItem CurrentSelect;

        public ExchangeItem DataContext { get; private set; }
        public ActivityExchange.ExchangeSlot HostSlot { get; private set; }

        protected override void OnAwake()
        {
            CommItem.OnClick += OnClickItem;
        }

        private void OnClickItem()
        {
            if (DataContext != null)
            {
                if (!NotEnoughMask.activeSelf)
                    CurrentSelect = DataContext;
            }
        }

        public void SetData(ExchangeItem data)
        {
            DataContext = data;
        }

        public void SetHostSlot(ActivityExchange.ExchangeSlot slot)
        {
            HostSlot = slot;

            UpdateUI();
            CommItem.SetData(DataContext);
        }

        private void UpdateUI()
        {
            long preCost = 0;
            foreach (var slot in HostSlot.Host.ExchangeSlotList)
            {
                if (slot.Selection == DataContext)
                {
                    preCost += slot.Host.GetSlotReadyCount(slot);
                }
            }

            long remainCount = DataContext.ItemCount - preCost;
            CountText.text = remainCount.ToString();
            NotEnoughMask.SetActive(HostSlot.GetHostFilter(DataContext).NeedCount > remainCount);
        }

        public void OnUpdate()
        {
            if (CurrentSelect == null)
                SelectFlag.gameObject.SetActive(false);
            else
            {
                SelectFlag.gameObject.SetActive(CurrentSelect == DataContext);
            }
        }
    }
}
