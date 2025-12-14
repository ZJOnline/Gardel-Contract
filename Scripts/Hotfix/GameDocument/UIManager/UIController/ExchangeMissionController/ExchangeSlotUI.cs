using ETHotfix.GameManager;
using ETHotfix.Proto;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;

namespace ETHotfix
{
    public class ExchangeSlotUI : UIControllerBase, IUIUpdator, ILoopListItem<ActivityExchange.ExchangeSlot>
    {
        [UIFieldInit("HaveCountLabel")]
        public Text HaveCountLabel;
        [UIFieldInit("CountLabel")]
        public Text CountLabel;
        [UIFieldInit("EmptyItem")]
        public Button EmptyItem;
        [UIFieldInit("CommItem")]
        public CommItem CommItem;
        [UIFieldInit("SelectedItem")]
        public GameObject SelectedItem;

        public ActivityExchange.ExchangeSlot DataContext { get; private set; }
        long lastSelectionCount;

        public event Action OnSelectionUpdate;

        protected override void OnAwake()
        {
            EmptyItem.onClick.Add(OnClickAddSelection);
        }

        private void OnClickAddSelection()
        {
            foreach (var option in DataContext.ExchangeFilters)
                Debug.Log(option.ToString());


            //当可选项多于1个的时候打开选择UI
            if (DataContext.ExchangeFilters.Count > 1 ||
                (DataContext.ExchangeFilters.Count == 1 && DataContext.ExchangeFilters[0].optionContentList.Count > 1)
                )
            {
                GameDocument.Instance.UIManager.ShowUI<ExchangeOptionSelector>().SetData(DataContext);
            }
            else
            {
                if (!DataContext.AutoSelectIfOneMatch())
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[2282]);
                }
            }
        }

        public void SetData(ActivityExchange.ExchangeSlot data)
        {
            if (DataContext != null)
            {
                DataContext.OnSlotSelectionChanged -= Data_OnSlotSelectionChanged;
            }

            DataContext = data;
            data.AutoSelectIfOneMatch();
            UpdateUI(data);
            data.OnSlotSelectionChanged += Data_OnSlotSelectionChanged;
        }

        private void UpdateUI(ActivityExchange.ExchangeSlot data)
        {
            CountLabel.gameObject.SetActive(true);
            CommItem.gameObject.SetActive(true);
            long leftCount = data.Host.GetSlotReadyCount(data, true);
            int rightCount = data.CurrentNeedCount;
            string color = leftCount >= rightCount ? Color.green.ToForamt() : Color.red.ToForamt();
            CountLabel.text = string.Format("<color={1}>{0}</color>", rightCount.ToKMString(), color);
            //if (data.Selection.ItemType == RewardTypeEnum.RteItem)
            //{
            //    HaveCountLabel.text = data.Selection.ItemCount.ToKMString();
            //}
            CommItem.SetData(data.Selection);

            lastSelectionCount = DataContext.Selection.ItemCount;

            OnSelectionUpdate?.Invoke();
        }

        protected override void OnDispose()
        {
            if (DataContext != null)
            {
                DataContext.OnSlotSelectionChanged -= Data_OnSlotSelectionChanged;
            }
        }

        public void OnUpdate()
        {
            //更新UI拥有数量
            if (DataContext != null && DataContext.Selection != null)
            {
                if (DataContext.Selection.ItemCount != lastSelectionCount)
                {
                    UpdateUI(DataContext);
                }
            }
        }

        private void Data_OnSlotSelectionChanged()
        {
            UpdateUI(DataContext);
        }
    }
}
