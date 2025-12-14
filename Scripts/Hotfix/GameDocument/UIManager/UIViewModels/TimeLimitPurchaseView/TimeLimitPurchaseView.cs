using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System;
using System.Linq;
using GameClass.UI;

namespace ETHotfix
{
    [UIViewModel("TimeLimitPurchaseView", EnumUIType.Window)]
    public partial class TimeLimitPurchaseView : UIViewModelBase, IRevertableUI
    {
        public event Action<DirectPurchaseGiftInfo> OnSelectItemChanged;

        private DirectPurchaseGiftInfo _selectedInfo;
        public DirectPurchaseGiftInfo SelectedItem
        {
            set
            {
                _selectedInfo = value;
                SelectItem(_selectedInfo);
            }
            get { return _selectedInfo; }
        }
        protected override void OnAwake()
        {
            Btn_Close_ButtonEx.onClick.Add(() => Hide());

            Btn_Pay_ButtonEx.onClick.Add(() =>
            {
                if (SelectedItem != null)
                {
                    GameDocument.Instance.RechargeManager.PurchaseByRechargeProductConfigId(SelectedItem.ProductId);
                }
            });
        }

        protected override void OnShow()
        {
            EventManager.Regist(HotfixEventId.OnPurchaseCompleteAction, DirectPurchaseGiftActivity_OnGiftInfoDataUpdated);
            GameDocument.Instance.DirectPurchaseGiftManager.OnGiftInfoDataUpdated += DirectPurchaseGiftActivity_OnGiftInfoDataUpdated;
            SelectedItem = GameDocument.Instance.DirectPurchaseGiftManager.PurchaseGiftInfos[0];
            LoopListScrollView_LoopListView.UpdateList<DirectPurchaseGiftInfo, TimeLimitPurchaseItem>(this, GameDocument.Instance.DirectPurchaseGiftManager.PurchaseGiftInfos, (item) =>
            {
                item.clickAction = ClickAction;
                item.OnRefreshSelection(SelectedItem);
            });
            RemainTimeCounter_RemainTimeCounter.StartCount(GameDocument.Instance.ActivityManager.DirectPurchaseGiftActivity.GetStateRelativeTimeSpan());
        }

        private void DirectPurchaseGiftActivity_OnGiftInfoDataUpdated()
        {
            if (SelectedItem != null)
            {
                var findit = GameDocument.Instance.DirectPurchaseGiftManager.PurchaseGiftInfos.FirstOrDefault(s => s.Idx == SelectedItem.Idx);
                if (findit != null)
                {
                    SelectedItem = findit;
                }
            }

        }

        private void ClickAction(TimeLimitPurchaseItem timeLimitPurchase)
        {
            SelectedItem = timeLimitPurchase.curPurchaseGiftInfo;
            OnSelectItemChanged?.Invoke(timeLimitPurchase.curPurchaseGiftInfo);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnPurchaseCompleteAction, DirectPurchaseGiftActivity_OnGiftInfoDataUpdated);
            GameDocument.Instance.DirectPurchaseGiftManager.OnGiftInfoDataUpdated -= DirectPurchaseGiftActivity_OnGiftInfoDataUpdated;

        }

        private void SelectItem(DirectPurchaseGiftInfo select)
        {
            EveryDayRest.gameObject.SetActive(select.DailyReset);
            Grid_UIControlPool.UpdateList<RewardView, CommItem>(select.Reward, (it) => { it.OpenEffectByActivity(); });
            offNode.gameObject.SetActive(false);
            if (!string.IsNullOrEmpty(select.OriginalPrice))
            {
                OldPrice_Text.text = select.OriginalPrice;
            }
            string tips = string.Empty;
            offNode.gameObject.SetActive(select.LimitBuy > 0 && !string.IsNullOrEmpty(select.OriginalPrice));
            var ProductStr = GameDocument.Instance.RechargeManager.FindProductIdConfigById(select.ProductId);
            switch (Defines.channelType)
            {
                case GameClass.ChannelType.Firebase:
                    {
                        tips = GameDocument.Instance.RechargeManager.storeListener.GetLocalStr(ProductStr);
                    }
                    break;
                case GameClass.ChannelType.Hyz:
                    {
                        tips = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(select.ProductId) + GameDocument.Instance.StrLib[8917];
                    }
                    break;
            }
            NewPrice.text = string.IsNullOrEmpty(tips) ? select.NowPrice : tips;
            Value_Text.text = $"{select.OverflowValue}%";
            times.text = string.Format(GameDocument.Instance.StrLib[1295], select.LimitBuy.ColorByCon(select.LimitBuy > 0));
            GameDocument.Instance.ActivityManager.LookActivity(GameDocument.Instance.ActivityManager.DirectPurchaseGiftActivity, select.Idx);
            Btn_Pay_ButtonEx.interactable = select.LimitBuy > 0;
        }

        public void RevertUI()
        {
            DirectPurchaseGiftActivity_OnGiftInfoDataUpdated();
        }
    }
}
