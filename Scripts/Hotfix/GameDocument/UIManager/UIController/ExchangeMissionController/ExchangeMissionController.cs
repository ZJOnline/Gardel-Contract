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
    public class ExchangeMissionController : UIControllerBase, ILoopListItem<ActivityExchange>
    {
        [UIFieldInit("line")]
        public RectTransform line;
        [UIFieldInit("ExchangeBtn")]
        public Button ExchangeBtn;
        [UIFieldInit("remainValue")]
        public Text RemainValue;
        [UIFieldInit("RemainTime")]
        public Text RemainTime;
        [UIFieldInit("ExchangeItem")]
        public GameObject ExchangeItemTemplate;
        [UIFieldInit("CommItem")]
        public GameObject CommItemTemplate;

        public ActivityExchange DataContexnt;
        private GPCommon.Timer remainTimeTimer;

        private List<ExchangeSlotUI> m_runtimeSlotItem = new List<ExchangeSlotUI>();
        private List<CommItem> m_runtimeRewardItem = new List<CommItem>();

        protected override void OnAwake()
        {
            ExchangeBtn.onClick.Add(OnClickExchange);
            ExchangeItemTemplate.SetActive(false);
            CommItemTemplate.SetActive(false);
        }

        private void UpdateRemainTime()
        {
            RemainTime.text = DataContexnt.EndTimeRemain.ToAutoDHMS();
        }

        private async void OnClickExchange()
        {
            ExchangeBtn.interactable = false;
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
                    int remainCount = DataContexnt.ExchangeLimit - DataContexnt.ExchangeCount;
                    RemainValue.text = remainCount.ToString();
                    RemainValue.color = remainCount > 0 ? Color.green : Color.red;
                    RemainValue.gameObject.SetActive(DataContexnt.ExchangeLimit >= 0);
                }
                DataContexnt.DoUpdate(DataContexnt.ExchangeCount, DataContexnt.State);
            }
            UpdateExchangeSlotUI();
            UpdateExchangeBtnState();
        }

        private void UpdateExchangeSlotUI()
        {
            foreach (var slotItemUI in m_runtimeSlotItem)
            {
                if (slotItemUI.gameObject.activeSelf)
                    slotItemUI.SetData(slotItemUI.DataContext);
            }
        }

        public void SetData(ActivityExchange data)
        {
            DataContexnt = data;

            remainTimeTimer?.TryKill();
            remainTimeTimer = null;
            if (line != null)
                line.anchoredPosition = new Vector2(data.ExchangeSlotList.Count * 80 + 20, 0);

            foreach (var rewardItem in m_runtimeRewardItem)
                rewardItem.gameObject.SetActiveEx(false);

            for (int i = 0; i < data.ExchangeTarget.Count; i++)
            {
                if (m_runtimeRewardItem.Count <= i)
                {
                    var go = GameObject.Instantiate(CommItemTemplate, CommItemTemplate.transform.parent);
                    var commItem = AddMissingController<CommItem>(go);
                    m_runtimeRewardItem.Add(commItem);
                }

                var itemUI = m_runtimeRewardItem[i];
                itemUI.gameObject.SetActiveEx(true);
                itemUI.SetData(data.ExchangeTarget[i]);
                itemUI.OpenEffectByActivity();
            }

            int remainCount = data.ExchangeLimit - data.ExchangeCount;
            RemainValue.text = remainCount.ToString();
            RemainValue.color = remainCount > 0 ? Color.green : Color.red;
            RemainValue.gameObject.SetActive(data.ExchangeLimit >= 0);

            foreach (var slotItemUI in m_runtimeSlotItem)
                slotItemUI.gameObject.SetActiveEx(false);

            for (int i = 0; i < data.ExchangeSlotList.Count; i++)
            {
                if (m_runtimeSlotItem.Count <= i)
                {
                    var go = GameObject.Instantiate(ExchangeItemTemplate, ExchangeItemTemplate.transform.parent);
                    var exchangeUI = AddMissingController<ExchangeSlotUI>(go);
                    m_runtimeSlotItem.Add(exchangeUI);
                    exchangeUI.OnSelectionUpdate += SlotUI_OnSelectionUpdate;
                }

                var itemUI = m_runtimeSlotItem[i];
                itemUI.gameObject.SetActiveEx(true);
                itemUI.SetData(data.ExchangeSlotList[i]);
            }

            if (DataContexnt.IsTimelimitExchange)
                remainTimeTimer = GPCommon.Timer.EndlessRepeat(1, UpdateRemainTime);
            else
                RemainTime.gameObject.SetActive(false);

            UpdateRemainTime();
            UpdateExchangeBtnState();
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
            ExchangeBtn.interactable = DataContexnt.CanExchange;
        }
    }
}
