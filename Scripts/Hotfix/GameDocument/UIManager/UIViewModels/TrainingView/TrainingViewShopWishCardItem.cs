using System;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;
using Timer = GPCommon.Timer;

namespace ETHotfix
{
    public class TrainingViewShopWishCardItem : UIControllerBase, IUIPool<TrainingShopData>, ILoopListItem<TrainingShopData>
    {
        [UIFieldInit("Number")]
        public UnityEngine.UI.Text Number;
        [UIFieldInit("soldOut")]
        public CImage soldOut;
        [UIFieldInit("originalPrice")]
        public ETHotfix.ConsumeBar originalPrice_ConsumeBar;
        [UIFieldInit("originalPrice")]
        public UnityEngine.UI.HorizontalLayoutGroup originalPrice_HorizontalLayoutGroup;
        [UIFieldInit("originalPrice")]
        public UnityEngine.UI.ContentSizeFitter originalPrice_ContentSizeFitter;
        [UIFieldInit("originalPrice")]
        public SimpleRaycast originalPrice_SimpleRaycast;
        [UIFieldInit("WishCardItem")]
        public ETHotfix.TrainingWishCardItem WishCardItem;
        [UIFieldInit("RemainCdText")]
        public UnityEngine.UI.Text RemainCdText;
        [UIFieldInit("PayButton")]
        public CImage PayButton_Image;
        [UIFieldInit("PayButton")]
        public Coffee.UIExtensions.UIShiny PayButton_UIShiny;
        [UIFieldInit("PayButton")]
        public ButtonEx PayButton_ButtonEx;
        [UIFieldInit("DiscountImage")]
        public CImage DiscountImage;
        [UIFieldInit("DiscountText")]
        public UnityEngine.UI.Text DiscountText;


        public Action<TrainingViewShopWishCardItem, RewardView, string> ShopingItemAction;
        public TrainingShopData ShopigInfo { private set; get; }
        private Item itemCfg;
        private TrainingLuck trainingLuckCfg;

        private Timer remainCdTimer;
        private DateTime remainEndTime;
        private RewardView rewardView;
        protected override void OnAwake()
        {
            PayButton_ButtonEx.onClick.Add(() =>
            {
                string showText = String.Format(GameDocument.Instance.StrLib[16014], trainingLuckCfg.GetWishName());
                ShopingItemAction?.Invoke(this, rewardView, showText);
            });
        }
        
        public void PoolSetData(TrainingShopData shopData)
        {
            if (shopData == null)
            {
                return;
            }

            ShopigInfo = shopData;
            var data = shopData.ShopItem;
            WishCardItem.SetData(data.Id,data.Pos);
            // Number.text = $"{data.residueCount}";
            soldOut.gameObject.SetActive(data.GetResidueCount() <= 0);
            rewardView = new RewardView(data.Consume);
            originalPrice_ConsumeBar.SetRewardView(rewardView);
            DiscountImage.gameObject.SetActiveEx(data.Discount > 0);
            if (data.Discount > 0)
            {
                DiscountText.text = $"{CommonTools.GetDiscountStr(data.Discount)}";
            }

            trainingLuckCfg = LogicConfigManager.Instance.TrainingLuck_id[data.Id];
            if (trainingLuckCfg == null)
            {
                UnityEngine.Debug.LogError($"TrainingLuck not found id: {data.Id}");
                return;
            }
            // if (data.EndTime > 0)
            // {
            //     remainEndTime = CommonTools.BaseTime.AddMilliseconds(data.EndTime);
            //     CheckRemainCdTimer();
            // }
            // else
            // {
            //     RemainCdText.text = "";
            // }
        }
        
        // private void CheckRemainCdTimer()
        // {
        //     var cdTime = remainEndTime - CommonTools.ServerTime;
        //     if (cdTime < TimeSpan.Zero)
        //     {
        //         if (remainCdTimer != null)
        //         {
        //             remainCdTimer?.TryKill();
        //             remainCdTimer = null;
        //         }
        //         return;
        //     }
        //
        //     RemainCdText.text = cdTime.ToStr(ShowTimeType.AutoDayOrHMS);
        //     
        //     if (remainCdTimer == null)
        //     {
        //         remainCdTimer = Timer_EndlessRepeat(1, CheckRemainCdTimer);
        //     }
        // }
        public void SetData(TrainingShopData data)
        {
            PoolSetData(data);
        }
    }
}