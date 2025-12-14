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
    public partial class ActivitySimpleExchangeItem : UIControllerBase, IUIPool<ActivityBuyItem>
    {
        [UIFieldInit("ExchangeNumber")]
        public GameClass.UI.LinkImageText ExchangeNumber;
        [UIFieldInit("btn_exchange")]
        public UnityEngine.UI.Image btn_exchange_Image;
        [UIFieldInit("btn_exchange")]
        public ButtonEx btn_exchange_ButtonEx;
        [UIFieldInit("Icon")]
        public UnityEngine.UI.Image Icon_Image;
        [UIFieldInit("Icon")]
        public FloatTipInvoker Icon_FloatTipInvoker;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.Image consumeBar_Image;
        [UIFieldInit("consumeBar")]
        public ETHotfix.ConsumeBar consumeBar_ConsumeBar;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.HorizontalLayoutGroup consumeBar_HorizontalLayoutGroup;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.ContentSizeFitter consumeBar_ContentSizeFitter;
        [UIFieldInit("HasExchange")]
        public UnityEngine.UI.Image HasExchange;

        ActivityBuyItem info;
        List<long> pricList = new List<long>() { 0, 0, 0 };
        protected override void OnAwake()
        {
            btn_exchange_ButtonEx.onClick.Add(OnExchange);
        }

        private void OnExchange()
        {
            if (pricList[2] == 0 || ResUtil.TryUseResNotShowTip(pricList))
                OnBuyItem(info);
        }
        private async void OnBuyItem(IActivityBuyItem obj)
        {
            var response = await obj.ClaimBuyAsync();
            if (response.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode_);
            }
        }
        public void PoolSetData(ActivityBuyItem data)
        {
            if (this.info != null)
            {
                this.info.OnDataUpdated -= OnDataUpdated;
            }
            if (data != null)
            {
                data.OnDataUpdated += OnDataUpdated;
            }
            this.info = data;
            UpdateView();
        }

        private void UpdateView()
        {
            pricList[0] = (int)info.Price.Type;
            pricList[1] = info.Price.Id;
            pricList[2] = info.Price.Num;
            if (info.RewardList.Count > 0)
            {
                var view = info.RewardList[0];
                Icon_Image.SetSprite(info.RewardList[0].Icon);
                Icon_FloatTipInvoker.ContentStrID = view.TipId;
                Icon_FloatTipInvoker.TitleStrID = view.TipTitleId;
            }
            ExchangeNumber.text = string.Format(GameDocument.Instance.StrLib[1623], info.AlreadBuyTimes, info.LimitBuyCount);
            consumeBar_ConsumeBar.SetCfgInfo(pricList, true, true);
            bool canExchange = info.AlreadBuyTimes < info.LimitBuyCount;
            btn_exchange_ButtonEx.gameObject.SetActive(canExchange);
            HasExchange.gameObject.SetActive(!canExchange);
        }

        protected override void OnHide()
        {
            if (info != null)
            {
                info.OnDataUpdated -= OnDataUpdated;
            }
        }
        private void OnDataUpdated()
        {
            if (info != null)
            {
                UpdateView();
            }
        }
    }
}