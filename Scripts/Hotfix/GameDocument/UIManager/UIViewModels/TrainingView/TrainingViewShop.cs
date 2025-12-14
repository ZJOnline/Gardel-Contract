using System.Collections.Generic;
using System.Linq;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    public class TrainingShopData
    {
        public TrainShopItem ShopItem { set; get; }
        public TrainShopType ShopType { set; get; }
    }
    [UIViewModel("TrainingViewShop", EnumUIType.Window)]
    public partial class TrainingViewShop : UIViewModelBase
    {
        private readonly int[] SHOP_TYPES =
        {
            (int) TrainShopType.ShopShilian,
            (int) TrainShopType.ShopNormal,
            (int) TrainShopType.ShopLimitcard,
            (int) TrainShopType.ShopFuli
        };

        TrainingManager mgr;
        private IList<TrainShopItem> data;
        
        private int curRefreshTimes;
        private int refreshTotalTimes;
        private List<TrainingShopData> shopItems = new List<TrainingShopData>();
        private TrainShopType curShopType;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.TrainingManager;
            back_ButtonEx.onClick.Add(Hide);
            handleRefresh.SetActiveEx(false);//废弃刷新
            CDButtonControl_ButtonEx.onClick.Add(OnClickRefresh);


            ChoesShopToggles[0].SetData(9415, (int)TrainShopType.ShopShilian, OnClickSelectToggle, ChoesShop_ToggleGroup);
            ChoesShopToggles[1].SetData(9416, (int)TrainShopType.ShopNormal, OnClickSelectToggle, ChoesShop_ToggleGroup);
            ChoesShopToggles[2].SetData(9417, (int)TrainShopType.ShopLimitcard, OnClickSelectToggle, ChoesShop_ToggleGroup);
            ChoesShopToggles[3].SetData(9418, (int)TrainShopType.ShopFuli, OnClickSelectToggle, ChoesShop_ToggleGroup);
            // ChoesShopToggles[4].SetData(9428, 4, OnClickSelectToggle, ChoesShop_ToggleGroup);
        }

        protected override void OnShow()
        {
            mgr.OnTrainShopInfo += OnTrainShopInfo;
            mgr.OnTrainWishInfo += OnTrainWishInfo;
            mgr.OnTrainWishRoll += OnTrainWishRoll;

            SelectToggleType((int)TrainShopType.ShopShilian);
            for (int i = 0; i < ChoesShopToggles.Count; i++)
            {
                ChoesShopToggles[i].gameObject.SetActiveEx(IsOpenShop(ChoesShopToggles[i].ToggleType));
                
                // TrainShopType shopType = (TrainShopType) mgr.TrainShopOpenList[i];
            }
        }

        private bool IsOpenShop(int shopType)
        {
            for (int i = 0; i < mgr.TrainShopOpenList.Count; i++)
            {
                if (shopType == mgr.TrainShopOpenList[i])
                {
                    return true;
                }
            }

            return false;
        }
        private void SelectToggleType(int toggleType)
        {
            curShopType = (TrainShopType)toggleType;
            
            for (int i = 0; i < ChoesShopToggles.Count; i++)
            {
                if (toggleType == ChoesShopToggles[i].ToggleType)
                {
                    ChoesShopToggles[i].ChoesIt();
                    break;
                }
            }
            // mgr.ReqTrainShop(curTabType);
        }
        private void OnTrainShopInfo(SC_TrainShop msg)
        {
            shopItems.Clear();
            
            curShopType = (TrainShopType) msg.Type;
            curRefreshTimes = msg.Fresh;
            
            foreach (var item in msg.Item)
            {
                shopItems.Add(new TrainingShopData
                {
                    ShopItem = item,
                    ShopType = curShopType,
                });
            }

            shopItems = shopItems.OrderBy(shopData => shopData.ShopItem.Pos).ToList();
            // shopItems.Sort(OnSortShop);

            ItemShopLoopListScrollView_ScrollRect.gameObject.SetActiveEx(curShopType != TrainShopType.ShopLimitcard);
            WishShopLoopListScrollView_ScrollRect.gameObject.SetActiveEx(curShopType == TrainShopType.ShopLimitcard);           
            if (curShopType == TrainShopType.ShopLimitcard)
            {
                RefreshWishItems();
            }
            else
            {
                RefreshItems();
            }
            // RefreshBtnStatus();
        }
        
        // private int OnSortShop(TrainShopItem x, TrainShopItem y)
        // {
        //     return x.Pos.CompareTo(y.Pos);
        // }
        
        private void OnTrainWishInfo()
        {
            // HLayout_UIControlPool.UpdateList<TrainLuckCard, TrainingViewShopWishItem>(mgr.TrainLuckCards);
        }

        private void OnTrainWishRoll(IList<int> ids)
        {
            GameDocument.Instance.UIManager.ShowUI<TrainingViewWishCard>().SetData(ids);
        }
        // public void RefreshBtnStatus()
        // {
        //     bool isNotRefresh = curShopType != TrainShopType.ShopNormal && curShopType != TrainShopType.ShopShilian; 
        //     handleRefresh.gameObject.SetActiveEx(!isNotRefresh);
        //     if (isNotRefresh)
        //     {
        //         return;
        //     }
        //     var trainFreeTimes = GameDocument.Instance.GameConfig.trainfree;
        //     if (curRefreshTimes < trainFreeTimes)
        //     {
        //         refreshConsumeBar_ConsumeBar.gameObject.SetActiveEx(false);
        //         return;
        //     }
        //     refreshConsumeBar_ConsumeBar.gameObject.SetActiveEx(true);
        //
        //     var trainCost = GameDocument.Instance.GameConfig.trainconsume;
        //     // var trainBase = GameDocument.Instance.GameConfig.trainconsumebase;
        //
        //     refreshConsumeBar_ConsumeBar.SetInfo(trainCost[0], trainCost[1],
        //         10 * (curRefreshTimes - trainFreeTimes) + trainCost[2]);
        // }
        
        private void RefreshWishItems()
        {
            WishShopLoopListScrollView_LoopListView.UpdateList<TrainingShopData, TrainingViewShopWishCardItem>(this, shopItems,OnShopingWishCard);
        }
        
        private void RefreshItems()
        {
            ItemShopLoopListScrollView_LoopListView.UpdateList<TrainingShopData, TrainingViewShopItem>(this, shopItems,OnShopingItem);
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
                     mgr.ReqTrainShopBuy((int)curShopType, wishcard.ShopigInfo.ShopItem.Pos, 1, OnUpdateShopItemData);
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
            MessageBox.Invoke(GameDocument.Instance.StrLib[1], showText, MessageBox.MessageBoxStyleFlag.BTN_OK, rewardView, (flag) =>
             {
                 if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                 {
                     mgr.ReqTrainShopBuy((int)curShopType, item.ShopigInfo.ShopItem.Pos, 1, OnUpdateShopItemData);
                 }
             });

            // buyShopingItem.InvokeNormal(item.ShopigInfo, (count) =>
            // {
            //     mgr.ReqTrainShopBuy(curTabType, item.ShopigInfo.Id, count, OnUpdateShopItemData);
            // });
        }

        // private void OnBuyCallback(TrainShopItem item)
        // {
        //     UpdateShopItemData(item);
        // }

        private void OnClickSelectToggle(object arg, bool isOn)
        {
            if (isOn)
            {
                curShopType = (TrainShopType)arg;
                // if (curTabType == 4)
                // {
                //     ProductContent.gameObject.SetActiveEx(false);
                //     mgr.ReqTrainWish();
                // }
                // else
                // {
                //     ProductContent.gameObject.SetActiveEx(true);
                // }
                mgr.ReqTrainShop((int)curShopType);
            }
        }

        private void OnClickRefresh()
        {
            var trainFreeTimes = GameDocument.Instance.GameConfig.trainfree;

            if (curRefreshTimes < trainFreeTimes)
            {
                mgr.ReqTrainShopRefresh((int)curShopType);
                return;
            }
            // var trainCost = GameDocument.Instance.GameConfig.trainconsume;
            // var trainBase = GameDocument.Instance.GameConfig.trainconsumebase;
            // int cost = 10 * (curRefreshTimes - trainFreeTimes) + trainCost[2];
            mgr.ReqTrainShopRefresh((int)curShopType);

            // RewardView view = new RewardView(trainCost[0], trainCost[1], trainCost[2] * curRefreshTimes + trainBase);
            // MessageBox.Invoke(GameDocument.Instance.StrLib[333], 
            //     string.Format(GameDocument.Instance.StrLib[9424],cost),
            //     MessageBox.MessageBoxStyleFlag.BTN_OK, (style) =>
            //     {
            //         if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
            //         {
            //             mgr.ReqTrainShopRefresh(curTabIdx);
            //         }
            //     });
        }

        private void OnSelectWishToggle()
        {

        }

        private void OnUpdateShopItemData(TrainShopItem item)
        {
            for (int i = 0; i < shopItems.Count; i++)
            {
                var data = shopItems[i];
                if (data.ShopItem.Id == item.Id && data.ShopItem.Pos == item.Pos)
                {
                    shopItems[i].ShopItem = item;
                    break;
                }
            }
            
            if (curShopType == TrainShopType.ShopLimitcard)
            {
                RefreshWishItems();
            }
            else
            {
                RefreshItems();
            }
        }

        protected override void OnHide()
        {
            mgr.OnTrainShopInfo -= OnTrainShopInfo;
            mgr.OnTrainWishInfo -= OnTrainWishInfo;
            mgr.OnTrainWishRoll -= OnTrainWishRoll;
        }
    }
}