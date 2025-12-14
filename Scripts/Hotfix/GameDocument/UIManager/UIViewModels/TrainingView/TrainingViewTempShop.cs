using System;
using System.Collections.Generic;
using System.Linq;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using Excel;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    /// <summary>
    /// 临时商店
    /// </summary>
    [UIViewModel("TrainingViewTempShop", EnumUIType.Window)]
    public partial class TrainingViewTempShop : UIViewModelBase
    {
        private SC_TrainAlterItem data;

        private TrainingManager mgr;
        private TrainShopType shopType;
        private List<TrainingShopData> shopItems = new List<TrainingShopData>();

        private DateTime remainEndTime;
        private Timer remainCdTimer;

        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.TrainingManager;
            Btn_Close.onClick.AddListener(Hide);
            // ShopGoBtn_ButtonEx.onClick.AddListener(OnClickShopGo);
            // PetGoBtn_ButtonEx.onClick.AddListener(OnClickPetGo);
        }

        public void SetData(SC_TrainAlterItem data)
        {
            this.data = data;
            shopType = (TrainShopType) data.Type;
            shopItems.Clear();
            foreach (var item in data.Item)
            {
                shopItems.Add(new TrainingShopData
                {
                    ShopItem = item,
                    ShopType = shopType,
                });
            }
            shopItems = shopItems.OrderBy(shopData => shopData.ShopItem.Pos).ToList();
            
            ShopingWishContent.gameObject.SetActiveEx(shopType == TrainShopType.ShopLimitcard);
            ShopingItemContent.gameObject.SetActiveEx(shopType == TrainShopType.ShopFuli);

            if (shopType == TrainShopType.ShopFuli)
            {
                TitleText_LocalizationText.text = GameDocument.Instance.StrLib[9487];
                RefreshItems();
            }else if (shopType == TrainShopType.ShopLimitcard)
            {
                TitleText_LocalizationText.text = GameDocument.Instance.StrLib[9485];
                RefreshWishItems();
            }
        }

        // private int OnSortShop(TrainShopItem x, TrainShopItem y)
        // {
        //     return x.Pos.CompareTo(y.Pos);
        // }
        
        private void RefreshWishItems()
        {
            if (shopItems.Count > 0 && shopItems[0] is TrainingShopData data && data.ShopItem.EndTime > 0)
            {
                remainEndTime = CommonTools.BaseTime.AddMilliseconds(data.ShopItem.EndTime);
                CheckRemainCdTimer();
            }
            ShopingWishParent_UIControlPool.UpdateList<TrainingShopData, TrainingViewShopWishCardItem>(shopItems,OnShopingWishCard);
        }
        
        private void RefreshItems()
        {
            ShopingItemParent_UIControlPool.UpdateList<TrainingShopData, TrainingViewShopItem>(shopItems,OnShopingItem);
        }

        private void OnShopingWishCard(TrainingViewShopWishCardItem wishcard)
        {
            wishcard.ShopingItemAction = OnClickWishCardAction;
        }

        private void OnClickWishCardAction(TrainingViewShopWishCardItem wishcard, RewardView rewardView, string showText)
        {
            if (wishcard == null) return;
            if (wishcard.ShopigInfo.GetResidueCount() == 0)
            {
                TipsView.ShowTipsView(3036);
                return;                
            }
            MessageBox.Invoke(GameDocument.Instance.StrLib[1], showText, MessageBox.MessageBoxStyleFlag.BTN_OK, rewardView, (flag) =>
             {
                 if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                 {
                     mgr.ReqTrainShopBuy(data.Type, wishcard.ShopigInfo.ShopItem.Pos, 1, OnUpdateShopItemData);
                 }
             });
        }

        private void OnShopingItem(TrainingViewShopItem item)
        {
            item.ShopingItemAction = OnClickItemAction;
        }

        private void OnClickItemAction(TrainingViewShopItem item, RewardView rewardView, string showText)
        {
            if (item == null) { return; }
            if (item.ShopigInfo.GetResidueCount() == 0)
            {
                TipsView.ShowTipsView(3036);
                return;
            }

            // if (item.ShopigInfo.Consume == null)
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[1], showText, MessageBox.MessageBoxStyleFlag.BTN_OK, rewardView, (flag) =>
                 {
                     if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                     {
                         mgr.ReqTrainShopBuy(data.Type, item.ShopigInfo.ShopItem.Pos, 1, OnUpdateShopItemData);
                     }
                 });
                return;
            }
            // buyShopingItem.InvokeNormal(item.ShopigInfo, (count) =>
            // {
            //     mgr.ReqTrainShopBuy(data.Type, item.ShopigInfo.Pos, count, OnUpdateShopItemData);
            // });
        }  
        
        private void OnUpdateShopItemData(TrainShopItem item)
        {
            for (int i = 0; i < shopItems.Count; i++)
            {
                var dataItem = shopItems[i];
                if (dataItem.ShopItem.Id == item.Id && dataItem.ShopItem.Pos == item.Pos)
                {
                    shopItems[i].ShopItem = item;
                    break;
                }
            }

            if (shopType == TrainShopType.ShopLimitcard)
            {
                RefreshWishItems();
            }
            else
            {
                RefreshItems();                
            }
        }
        
        private void CheckRemainCdTimer()
        {
            var cdTime = remainEndTime - CommonTools.ServerTime;
            if (cdTime < TimeSpan.Zero)
            {
                if (remainCdTimer != null)
                {
                    remainCdTimer?.TryKill();
                    remainCdTimer = null;
                }
                return;
            }
        
            WishCdText.text = cdTime.ToStr(ShowTimeType.AutoDayOrHMS);
            
            if (remainCdTimer == null)
            {
                remainCdTimer = Timer_EndlessRepeat(1, CheckRemainCdTimer);
            }
        }        
    }
}