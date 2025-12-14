using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using SuperScrollView;
using System;
using GPCommon;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("ExchangeItemUIView", EnumUIType.Window)]
    public partial class ExchangeItemUIView : UIViewModelBase
    {
        public ActivityExchange DataContexnt;
        private GPCommon.Timer remainTimeTimer;

        private List<ExchangeSlotUI> m_exchangeItemList = new List<ExchangeSlotUI>();
        private List<CommItem> m_exchangeTargetItemList = new List<CommItem>();

        protected override void OnAwake()
        {
            ExchangeBtn_ButtonEx.onClick.Add(OnClickExchange);
            Btn_Close.onClick.Add(Hide);
        }

        private void UpdateRemainTime()
        {
            RemainTime_Text.text = DataContexnt.EndTimeRemain.ToAutoDHMS();
        }

        private async void OnClickExchange()
        {
            ExchangeBtn_ButtonEx.interactable = false;
            int exchangeTime = (int)await ExchangeBatchView.GetUserBatchTimeInput(DataContexnt);
            if (exchangeTime > 0)
            {
                var retCode = await DataContexnt.DoExchangeAsync(exchangeTime);
                if (retCode.RetCode_ != RetCodeEnum.RceSuccess)
                {
                    TipsView.ShowTipsView(retCode.RetCode_, retCode.Params);
                }
                else
                {
                    DataContexnt.ExchangeCount += exchangeTime;
                    remainValue_Text.text = (DataContexnt.ExchangeLimit - DataContexnt.ExchangeCount).ToString();
                    remainValue_Text.gameObject.SetActive(DataContexnt.ExchangeLimit >= 0);
                }
            }
            UpdateExchangeBtnState();
        }

        public void SetData(ActivityExchange data)
        {
            DataContexnt = data;
            remainTimeTimer?.TryKill();
            remainTimeTimer = null;
            UpdateRewardList(data.ExchangeTarget);
            remainValue_Text.text = (data.ExchangeLimit - data.ExchangeCount).ToString();
            remainValue_Text.gameObject.SetActive(data.ExchangeLimit >= 0);
            UpdateExchangeItem(data.ExchangeSlotList);

            if (DataContexnt.IsTimelimitExchange)
                remainTimeTimer = GPCommon.Timer.EndlessRepeat(1, UpdateRemainTime);
            else
                RemainTime_Text.gameObject.SetActive(false);

            UpdateRemainTime();
            UpdateExchangeBtnState();
        }

        private void UpdateRewardList(List<RewardView> rewards)
        {
            foreach (var uiItem in m_exchangeTargetItemList)
            {
                uiItem.gameObject.SetActive(false);
            }

            for (int i = 0; i < rewards.Count; i++)
            {
                if (m_exchangeTargetItemList.Count - 1 < i)
                {
                    var uiItem = CreateChildController<CommItem>(UIControllerBase.AssetList.CommItem, RewardItemList.transform);
                    (uiItem.gameObject.transform as RectTransform).sizeDelta = new Vector2(80, 80);
                    uiItem.AutoSetScale();
                    uiItem.OpenEffectByActivity();
                    m_exchangeTargetItemList.Add(uiItem);
                }

                m_exchangeTargetItemList[i].SetData(rewards[i]);
                m_exchangeTargetItemList[i].gameObject.SetActive(true);
            }
        }

        private void UpdateExchangeItem(List<ActivityExchange.ExchangeSlot> slotList)
        {
            foreach (var uiItem in m_exchangeItemList)
            {
                uiItem.gameObject.SetActive(false);
            }

            for (int i = 0; i < slotList.Count; i++)
            {
                if (m_exchangeItemList.Count - 1 < i)
                {
                    var uiItem = CreateChildController<ExchangeSlotUI>(UIControllerBase.AssetList.ExchangeSlotItem, ExchangeItemList.transform);
                    (uiItem.gameObject.transform as RectTransform).sizeDelta = new Vector2(90, 90);
                    m_exchangeItemList.Add(uiItem);
                    uiItem.OnSelectionUpdate += SlotUI_OnSelectionUpdate;
                }

                m_exchangeItemList[i].SetData(slotList[i]);
                m_exchangeItemList[i].gameObject.SetActive(true);
            }
        }

        private void SlotUI_OnSelectionUpdate()
        {
            UpdateExchangeBtnState();
        }

        protected override void OnDispose()
        {
            remainTimeTimer?.TryKill();
            remainTimeTimer = null;
        }

        private void UpdateExchangeBtnState()
        {
            ExchangeBtn_ButtonEx.interactable = DataContexnt.CanExchange;
        }
    }
}
