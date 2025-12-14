using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("ExchangeBatchView", EnumUIType.Window)]
    public partial class ExchangeBatchView : UIViewModelBase
    {
        public static async ETTask<long> GetUserBatchTimeInput(ActivityExchange dataContext)
        {
            int remainExchangeTime = dataContext.ExchangeLimit == -1 ? -1 : dataContext.ExchangeLimit - dataContext.ExchangeCount;
            long maxBatchExchangeTime = dataContext.CanExchangeTime;
            if (maxBatchExchangeTime == 1) return maxBatchExchangeTime;

            List<RewardView> exchangeItemList = new List<RewardView>();
            List<RewardView> exchangeTargetList = new List<RewardView>();

            foreach (var slot in dataContext.ExchangeSlotList)
            {
                var reward = slot.Selection.ConvertToRewardView();
                reward.Num = slot.CurrentNeedCount;
                exchangeItemList.Add(reward);
            }
            foreach (var target in dataContext.ExchangeTarget)
            {
                exchangeTargetList.Add(new RewardView(target.Type, target.Id, target.Num));
            }

            long? userInputTime = null;
            Action<long> OnSubmitExchangeTime = (batchTime) =>
            {
                userInputTime = batchTime;
            };

            GameDocument.Instance.UIManager
                .ShowUI<ExchangeBatchView>()
                .SetExchangeContext(
                remainExchangeTime,
                maxBatchExchangeTime,
                 exchangeItemList,
                exchangeTargetList,
                 OnSubmitExchangeTime
                );

            await Awaiters.Until(() => userInputTime.HasValue);

            return userInputTime.Value;
        }

        /// <summary> 兑换任务剩余可兑换次数 </summary>
        private int m_remainExchangeTime;
        /// <summary> 当前兑换材料最多可批量兑换次数 </summary>
        private long m_maxBatchExchangeTime;
        private Action<long> m_OnSubmitExchangeTimeAction;

        private long m_exchangeCount;
        private long ExchangeCount
        {
            get => m_exchangeCount;
            set
            {
                if (value < 1) value = 1;
                else if (value > m_maxBatchExchangeTime) value = m_maxBatchExchangeTime;

                if (m_exchangeCount == value) return;
                m_exchangeCount = value;

                UpdateExchangeCountControlUI();
                EventManager.Dispatch(HotfixEventId.OnExchangeBatchViewChanged, value);
            }
        }

        private void UpdateExchangeCountControlUI()
        {
            ExchangeCountTxt.text = $"{m_exchangeCount}/{m_maxBatchExchangeTime}";
            ExchangeCountInput_InputField.text = m_exchangeCount.ToString();
            btn_Subtraction_RepeatedButton.interactable = m_exchangeCount > 1;
            btn_add_RepeatedButton.interactable = m_exchangeCount < m_maxBatchExchangeTime;
            btn_max_ButtonEx.interactable = m_exchangeCount != m_maxBatchExchangeTime;
        }

        protected override void OnAwake()
        {
            CloseBtn.onClick.Add(Hide);
            OkBtn_ButtonEx.onClick.Add(OnClickOK);
            ExchangeCountInput_InputField.onValueChanged.Add(OnExchangeCountInputChanged);
            btn_Subtraction_RepeatedButton.onClick.Add(() => ExchangeCount--);
            btn_add_RepeatedButton.onClick.Add(() => ExchangeCount++);
            btn_max_ButtonEx.onClick.Add(() => ExchangeCount = m_maxBatchExchangeTime);
        }

        private void OnExchangeCountInputChanged(string obj)
        {
            int.TryParse(obj, out int result);
            ExchangeCount = result;
        }

        public void SetExchangeContext(
            int remainExchangeTime,
            long maxBatchExchangeTime,
            List<RewardView> exchangeItemList,
            List<RewardView> exchangeTargetList,
            Action<long> OnSubmitExchangeTime
            )
        {
            m_remainExchangeTime = remainExchangeTime;
            m_maxBatchExchangeTime = maxBatchExchangeTime;
            m_OnSubmitExchangeTimeAction = OnSubmitExchangeTime;

            if (remainExchangeTime == -1)
                RemainValue_Text.gameObject.transform.parent.gameObject.SetActiveEx(false);
            else
            {
                RemainValue_Text.gameObject.transform.parent.gameObject.SetActiveEx(true);
                RemainValue_Text.text = m_remainExchangeTime.ToString();
            }

            ExchangeItemGroup_UIControlPool.UpdateList<RewardView, ExchangeBatchView_Item>(exchangeItemList);
            ExchangeTargetGroup_UIControlPool.UpdateList<RewardView, ExchangeBatchView_Item>(exchangeTargetList);
            m_exchangeCount = 1;
            UpdateExchangeCountControlUI();
        }

        private void OnClickOK()
        {
            Hide();
            m_OnSubmitExchangeTimeAction?.Invoke(ExchangeCount);
        }

        protected override void OnHide()
        {
            m_OnSubmitExchangeTimeAction?.Invoke(0);
        }
    }
}
