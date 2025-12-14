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
using FightLogic_Hotfix.Scripts.Core.Config;
using GameClass;
using GPCommon;
using Timer = GPCommon.Timer;

namespace ETHotfix
{
    public class TrainingViewShopItem : UIControllerBase, ILoopListItem<TrainingShopData>, IUIPool<TrainingShopData>
    {
        [UIFieldInit("Number")]
        public UnityEngine.UI.Text Number;
        [UIFieldInit("originalPrice")]
        public ETHotfix.ConsumeBar originalPrice_ConsumeBar;
        [UIFieldInit("originalPrice")]
        public UnityEngine.UI.HorizontalLayoutGroup originalPrice_HorizontalLayoutGroup;
        [UIFieldInit("originalPrice")]
        public UnityEngine.UI.ContentSizeFitter originalPrice_ContentSizeFitter;
        [UIFieldInit("originalPrice")]
        public SimpleRaycast originalPrice_SimpleRaycast;
        [UIFieldInit("NameText")]
        public UnityEngine.UI.Text NameText;
        [UIFieldInit("DiscountImage")]
        public CImage DiscountImage;
        [UIFieldInit("DiscountText")]
        public UnityEngine.UI.Text DiscountText_Text;
        [UIFieldInit("DiscountText")]
        public Coffee.UIExtensions.UIShadow DiscountText_UIShadow;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("PayButton")]
        public CImage PayButton_Image;
        [UIFieldInit("PayButton")]
        public ButtonEx PayButton_ButtonEx;
        [UIFieldInit("NumberObj")]
        public UnityEngine.UI.HorizontalLayoutGroup NumberObj;
        [UIFieldInit("FreeButton")]
        public CImage FreeButton_Image;
        [UIFieldInit("FreeButton")]
        public ButtonEx FreeButton_ButtonEx;


        public Action<TrainingViewShopItem,RewardView,string> ShopingItemAction;
        public TrainingShopData ShopigInfo { private set;get; }
        private Item itemCfg;
        private DateTime nextFreeDateTime;
        private Timer remainCdTimer;
        private RewardView rewardView;
        protected override void OnAwake()
        {
            PayButton_ButtonEx.onClick.Add(OnClickBuy);
            FreeButton_ButtonEx.onClick.AddListener(OnClickBuy);
        }

        private void OnClickBuy()
        {
            string showText = String.Format(GameDocument.Instance.StrLib[16014], GameDocument.Instance.StrLib[itemCfg.name].SetNameByQuality(itemCfg.quality));
            ShopingItemAction?.Invoke(this, rewardView, showText);
        }

        public void SetData(TrainingShopData shopData)
        {
            if (shopData == null)
            {
                return;
            }

            
            ShopigInfo = shopData;
            var data = shopData.ShopItem;
            var shopCfg = LogicConfigManager.Instance.TrainingShop_id[data.Id];
            if (shopCfg == null)
            {
                Debug.LogError($"TrainingShop not found id: {data.Id}");
                return;
            }
            itemCfg = LogicConfigManager.Instance.Item_id[shopCfg.itemid];
            CommItem.SetRewardView(new RewardView(RewardTypeEnum.RteItem,itemCfg.id,1));
            rewardView = new RewardView(data.Consume);
            originalPrice_ConsumeBar.SetRewardView(rewardView);
            // if (itemCfg.paramname.Equals(ItemParamName.TrainCard))
            if (ShopigInfo.ShopType == TrainShopType.ShopFuli || ShopigInfo.ShopType == TrainShopType.ShopShilian)
            {
                NumberObj.gameObject.SetActiveEx(true);
                PayButton_ButtonEx.interactable = true;
                Number.text = $"({data.Buy}/{data.Have})";
            }
            else
            {
                NumberObj.gameObject.SetActiveEx(false);
                PayButton_ButtonEx.interactable = data.GetResidueCount() > 0;
            }

            if (ShopigInfo.ShopType == TrainShopType.ShopShilian)
            {
                NameText.text = TrainingUtil.GetWishQualityName(itemCfg.quality);
            }
            else
            {
                NameText.text = GameDocument.Instance.StrLib[itemCfg.name];
            }

            DiscountImage.gameObject.SetActiveEx(data.Discount > 0);
            if (data.Discount > 0)
            {
                DiscountText_Text.text = $"{CommonTools.GetDiscountStr(data.Discount)}";
            }

            if (data.NextFreeTime > 0)
            {
                nextFreeDateTime = CommonTools.BaseTime.AddMilliseconds(data.NextFreeTime);   
                var cdTime = nextFreeDateTime - CommonTools.ServerTime;
                if (cdTime < TimeSpan.Zero)
                {
                    CheckRemainCdTimer();
                    return;
                }
            }

            remainCdTimer?.TryKill();
            remainCdTimer = null;
            
            PayButton_ButtonEx.gameObject.SetActiveEx(true);
            FreeButton_ButtonEx.gameObject.SetActiveEx(false); 
        }
        
        private void CheckRemainCdTimer()
        {
            var cdTime = nextFreeDateTime - CommonTools.ServerTime;
            if (cdTime < TimeSpan.Zero)
            {
                if (remainCdTimer != null)
                {
                    remainCdTimer?.TryKill();
                    remainCdTimer = null;
                }
                PayButton_ButtonEx.gameObject.SetActiveEx(false);
                FreeButton_ButtonEx.gameObject.SetActiveEx(true);
                return;
            }

            FreeButton_ButtonEx.gameObject.SetActiveEx(false);
            PayButton_ButtonEx.gameObject.SetActiveEx(true);
            // RemainCdText.text = cdTime.ToStr(ShowTimeType.AutoDayOrHMS);
            
            if (remainCdTimer == null)
            {
                remainCdTimer = Timer_EndlessRepeat(1, CheckRemainCdTimer);
            }
        }
        
        public void PoolSetData(TrainingShopData data)
        {
            SetData(data);
        }
    }
}