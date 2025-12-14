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
    public partial class ActivitySimpleExchangeView : UIControllerBase
    {
        [UIFieldInit("LoopListView")]
        public UnityEngine.UI.ScrollRect LoopListView_ScrollRect;
        [UIFieldInit("LoopListView")]
        public SimpleRaycast LoopListView_SimpleRaycast;
        [UIFieldInit("BuyItem")]
        public ETHotfix.ActivitySimpleExchangeItem BuyItem;
        [UIFieldInit("ActivityIcon")]
        public ETHotfix.ActivityIconItem ActivityIcon_ActivityIconItem;
        [UIFieldInit("ActivityIcon")]
        public UnityEngine.UI.ContentSizeFitter ActivityIcon_ContentSizeFitter;
        [UIFieldInit("ActivityIcon")]
        public UnityEngine.UI.LayoutElement ActivityIcon_LayoutElement;
        [UIFieldInit("ActivityDesc")]
        public UnityEngine.UI.VerticalLayoutGroup ActivityDesc_VerticalLayoutGroup;
        [UIFieldInit("ActivityDesc")]
        public ETHotfix.ActivityDescItem ActivityDesc_ActivityDescItem;
        [UIFieldInit("ActivityDesc")]
        public UnityEngine.UI.ContentSizeFitter ActivityDesc_ContentSizeFitter;
        [UIFieldInit("ActivityDesc")]
        public UnityEngine.UI.LayoutElement ActivityDesc_LayoutElement;
        [UIFieldInit("ItemGroup")]
        public UnityEngine.UI.GridLayoutGroup ItemGroup_GridLayoutGroup;
        [UIFieldInit("ItemGroup")]
        public ETHotfix.UIControlPool ItemGroup_UIControlPool;
        [UIFieldInit("BigReward")]
        public ETHotfix.CommItem BigReward;
        SimpleExchangeActivity simpleExchange;
        protected override void OnShow()
        {
        }
        protected override void OnHide()
        {
        }
        public void SetInfo(Activity activity)
        {
            ActivityIcon_ActivityIconItem.SetData(activity);
            ActivityDesc_ActivityDescItem.SetData(activity);
            simpleExchange = (SimpleExchangeActivity)activity;
            if (simpleExchange.needShowItem != null && simpleExchange.needShowItem.RewardList.Count > 0)
            {
                BigReward.SetData(simpleExchange.needShowItem.RewardList[0]);
            }
            if (simpleExchange.BuyItemList.Count > 0)
                ItemGroup_UIControlPool.UpdateList<ActivityBuyItem, ActivitySimpleExchangeItem>(simpleExchange.BuyItemList);
        }
    }
}