using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class SimpleBuyItemActivityItem : UIControllerBase, ILoopListItem<IActivityBuyItem>, ILoopListItem<ActivityBuyItem>
    {
        [UIFieldInit("discountItem")]
        public CImage discountItem;
        [UIFieldInit("discountText")]
        public GameClass.UI.LocalizationText discountText;
        [UIFieldInit("consumeBar")]
        public ETHotfix.ConsumeBar consumeBar_ConsumeBar;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.HorizontalLayoutGroup consumeBar_HorizontalLayoutGroup;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.ContentSizeFitter consumeBar_ContentSizeFitter;
        [UIFieldInit("residueNumber")]
        public GameClass.UI.LocalizationText residueNumber;
        [UIFieldInit("sellOut")]
        public CImage sellOut;
        [UIFieldInit("SimpleBuyItemActivityItem")]
        public ButtonEx SimpleBuyItemActivityItem_ButtonEx;
        [UIFieldInit("SimpleBuyItemActivityItem")]
        public SimpleRaycast SimpleBuyItemActivityItem_SimpleRaycast;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        /// <summary>
        /// 是否需要判断资源是否充足
        /// </summary>
        [UISerializable]
        bool needCheckResLack = true;

        public Action UpdateDataAction;
        public Action<IActivityBuyItem> recvAction;
        private IActivityBuyItem info;
        List<long> pricList = new List<long>() { 0, 0, 0 };
        protected override void OnAwake()
        {
            SimpleBuyItemActivityItem_ButtonEx.onClick.Add(OnBuy);
        }


        private void OnBuy()
        {
            if (info.LimitBuyCount <= info.AlreadBuyTimes)
            {
                return;
            }
            if (!needCheckResLack || pricList[2] == 0 || ResUtil.TryUseResNotShowTip(pricList))
                recvAction?.Invoke(info);
        }
        public void SetData(IActivityBuyItem data)
        {
            if (info != null)
            {
                info.OnDataUpdated -= OnDataUpdated;
            }
            if (data != null)
            {
                data.OnDataUpdated += OnDataUpdated;
            }
            info = data;
            UpdateView();
        }
        protected override void OnHide()
        {
            if (info != null)
            {
                info.OnDataUpdated -= OnDataUpdated;
            }
        }
        void UpdateView()
        {
            if (info == null)
                return;

            discountItem.gameObject.SetActive(info.discount < 100);
            discountText.text = CommonTools.GetDiscountStr(info.discount);//折扣
            pricList[0] = (int)info.Price.Type;
            pricList[1] = info.Price.Id;
            pricList[2] = info.Price.Num;
            residueNumber.text = (info.LimitBuyCount - info.AlreadBuyTimes).ToString();
            if (info.Price.Num == 0)
            {
                consumeBar_ConsumeBar.Hide();
            }
            else
            {
                consumeBar_ConsumeBar.Show();
                consumeBar_ConsumeBar.SetRewardView(info.Price, false);
            }
            if (info.LimitBuyCount <= info.AlreadBuyTimes)
            {//已购买完
                sellOut.gameObject.SetActive(true);
            }
            CommItem.SetData(info.RewardList[0]);
            CommItem.OpenEffectByActivity();
        }
        private void OnDataUpdated()
        {
            if (info != null)
            {
                UpdateView();
                UpdateDataAction?.Invoke();
            }
        }

        public void SetData(ActivityBuyItem data)
        {
            SetData((IActivityBuyItem)data);
        }
    }
}
