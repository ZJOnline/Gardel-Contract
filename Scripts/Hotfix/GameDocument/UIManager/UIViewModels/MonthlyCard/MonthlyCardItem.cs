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
    public partial class MonthlyCardItem : UIControllerBase
    {
        [UIFieldInit("InstantRewards")]
        public ETHotfix.ConsumeBar InstantRewards_ConsumeBar;
        [UIFieldInit("InstantRewards")]
        public UnityEngine.UI.HorizontalLayoutGroup InstantRewards_HorizontalLayoutGroup;
        [UIFieldInit("InstantRewards")]
        public UnityEngine.UI.ContentSizeFitter InstantRewards_ContentSizeFitter;
        [UIFieldInit("InstantRewards")]
        public SimpleRaycast InstantRewards_SimpleRaycast;
        [UIFieldInit("EverydayRewards")]
        public ETHotfix.ConsumeBar EverydayRewards_ConsumeBar;
        [UIFieldInit("EverydayRewards")]
        public UnityEngine.UI.HorizontalLayoutGroup EverydayRewards_HorizontalLayoutGroup;
        [UIFieldInit("EverydayRewards")]
        public UnityEngine.UI.ContentSizeFitter EverydayRewards_ContentSizeFitter;
        [UIFieldInit("EverydayRewards")]
        public SimpleRaycast EverydayRewards_SimpleRaycast;
        [UIFieldInit("SumRewards")]
        public ETHotfix.ConsumeBar SumRewards_ConsumeBar;
        [UIFieldInit("SumRewards")]
        public UnityEngine.UI.HorizontalLayoutGroup SumRewards_HorizontalLayoutGroup;
        [UIFieldInit("SumRewards")]
        public UnityEngine.UI.ContentSizeFitter SumRewards_ContentSizeFitter;
        [UIFieldInit("SumRewards")]
        public SimpleRaycast SumRewards_SimpleRaycast;
        [UIFieldInit("DaysRemaining")]
        public GameClass.UI.LocalizationText DaysRemaining;
        [UIFieldInit("BuyBtn")]
        public UnityEngine.UI.Image BuyBtn_Image;
        [UIFieldInit("BuyBtn")]
        public ButtonEx BuyBtn_ButtonEx;
        [UIFieldInit("Price")]
        public ETHotfix.ConsumeBar Price_ConsumeBar;
        [UIFieldInit("Price")]
        public UnityEngine.UI.HorizontalLayoutGroup Price_HorizontalLayoutGroup;
        [UIFieldInit("Price")]
        public UnityEngine.UI.ContentSizeFitter Price_ContentSizeFitter;
        [UIFieldInit("Price")]
        public SimpleRaycast Price_SimpleRaycast;
        [UIFieldInit("NotBuy")]
        public UnityEngine.GameObject NotBuy;
        [UIFieldInit("HasBuy")]
        public UnityEngine.GameObject HasBuy;
        [UIFieldInit("awards")]
        public UnityEngine.UI.HorizontalLayoutGroup awards_HorizontalLayoutGroup;
        [UIFieldInit("awards")]
        public ETHotfix.UIControlPool awards_UIControlPool;
        [UIFieldInit("BtnRmbTxt")]
        public GameClass.UI.LocalizationText BtnRmbTxt_LocalizationText;
        [UIFieldInit("BtnRmbTxt")]
        public UnityEngine.UI.ContentSizeFitter BtnRmbTxt_ContentSizeFitter;


        [UISerializable]
        public int type;
        MonthlyCardConfig monthlyCardConfig;
        MonthCardInfo cardInfo;
        List<RewardView> rewardViews = new List<RewardView>();
        RewardTypeEnum needShowType = RewardTypeEnum.RteDiamond;

        public string productId;
        protected override void OnAwake()
        {
            monthlyCardConfig = GameDocument.Instance.MonthlyCardManager.GetMothlyCardCfg(type);
            productId = string.Empty;
            if (monthlyCardConfig != null)
            {
                productId = GameDocument.Instance.RechargeManager.FindProductIdConfigById(monthlyCardConfig.rechargeproductid);
            }
            Price_ConsumeBar.SetCfgInfo(monthlyCardConfig.price, true, true);
            InstantRewards_ConsumeBar.SetMoneyInfo(MoneyType.Diamond, 0, false);
            EverydayRewards_ConsumeBar.SetMoneyInfo(MoneyType.Diamond, 0, false);
            SumRewards_ConsumeBar.SetMoneyInfo(MoneyType.Diamond, 0, false);
            BuyBtn_ButtonEx.onClick.Add(OnBuy);
        }

        private void RefreshDay()
        {
            NotBuy.SetActive(cardInfo.RemainDays == 0);
            var insDiamond = cardInfo.InstantRewards.FirstOrDefault((s) => s.RewardType == needShowType);
            int instantCount = insDiamond != null ? insDiamond.Count : 0;
            var everydayDiamond = cardInfo.EverydayRewards.FirstOrDefault((s) => s.RewardType == needShowType);
            int everydayCount = everydayDiamond != null ? everydayDiamond.Count : 0;
            InstantRewards_ConsumeBar.SetTargetNumber(instantCount);
            EverydayRewards_ConsumeBar.SetTargetNumber(everydayCount);
            SumRewards_ConsumeBar.SetTargetNumber(cardInfo.SumRewards);
            // Price_ConsumeBar.SetRewardView(new RewardView(cardInfo.Price));
            switch (Defines.channelType)
            {
                case GameClass.ChannelType.Firebase:
                    var Productid = GameDocument.Instance.RechargeManager.FindProductIdConfigById(monthlyCardConfig.rechargeproductid);
                    BtnRmbTxt_LocalizationText.text = GameDocument.Instance.RechargeManager.storeListener.GetLocalStr(Productid);
                    break;
                default:
                    BtnRmbTxt_LocalizationText.text = GameDocument.Instance.RechargeManager.FindProductRmbConfigById(monthlyCardConfig.rechargeproductid).ToString() + GameDocument.Instance.StrLib[8917];
                    break;
            }

            DaysRemaining.text = string.Format(GameDocument.Instance.StrLib[1245], cardInfo.RemainDays);
            HasBuy.SetActive(cardInfo.RemainDays > 0);
            rewardViews.Clear();
            foreach (var it in cardInfo.EverydayRewards)
            {
                if (it.RewardType != needShowType)
                {
                    rewardViews.Add(new RewardView(it));
                }
            }
            awards_UIControlPool.UpdateList<RewardView, CommItem>(rewardViews);
        }

        public void SetData(MonthCardInfo info)
        {
            cardInfo = info;
            RefreshDay();
        }

        private void OnBuy()
        {
            //if (ResUtil.TryUseResNotShowTip(monthlyCardConfig.price))
            //{
            //    GameDocument.Instance.MonthlyCardManager.RequestBuyMonthCard(type);
            //}
            if (monthlyCardConfig != null)
            {
                if (!string.IsNullOrEmpty(productId))
                {
                    GameDocument.Instance.RechargeManager.PurchaseByRechargeProductConfigId(monthlyCardConfig.rechargeproductid);
                }
                else
                {
                    Debug.Log("productId is empty");
                }
            }
        }

        protected override void OnShow()
        {
            GameDocument.Instance.MonthlyCardManager.BuyMonthCardAction += MonthlyCardManager_BuyMonthCardAction;
        }
        protected override void OnHide()
        {
            GameDocument.Instance.MonthlyCardManager.BuyMonthCardAction -= MonthlyCardManager_BuyMonthCardAction;
        }
        private void MonthlyCardManager_BuyMonthCardAction(int obj)
        {
            if (obj == type)
            {
                RefreshDay();
            }
        }
    }
}