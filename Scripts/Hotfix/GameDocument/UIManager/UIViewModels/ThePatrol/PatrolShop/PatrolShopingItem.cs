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
    public class PatrolShopingItem : UIControllerBase, IUIPool<SaleManGoods>
    {
        [UIFieldInit("shopingBg")]
        public UnityEngine.GameObject shopingBg;
        [UIFieldInit("sellOut")]
        public CImage sellOut;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("discountNumber")]
        public GameClass.UI.LocalizationText discountNumber_LocalizationText;
        [UIFieldInit("discountNumber")]
        public UnityEngine.UI.Outline discountNumber_Outline;
        [UIFieldInit("consumeBar")]
        public ETHotfix.ConsumeBar consumeBar_ConsumeBar;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.HorizontalLayoutGroup consumeBar_HorizontalLayoutGroup;
        [UIFieldInit("consumeBar")]
        public UnityEngine.UI.ContentSizeFitter consumeBar_ContentSizeFitter;
        [UIFieldInit("consumeBar")]
        public SimpleRaycast consumeBar_SimpleRaycast;
        [UIFieldInit("selected")]
        public CImage selected;



        SaleManGoodsCfg saleManGood;
        public ShopSell shopShell;
        public SaleManGoods goods;
        List<int> price = new List<int>() { 0, 0, 0 };
        PatrolManager manager;
        public System.Action<PatrolShopingItem> SelectAction;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PatrolManager;
            CommItem.OnClick += OnClick;
        }


        private void OnClick()
        {
            if (goods.SaleOut)
            {
                return;
            }
            SelectAction?.Invoke(this);
            SelectIt(true);

        }
        public void SelectIt(bool isSelected)
        {
            selected.gameObject.SetActive(isSelected);
        }

        protected override void OnShow()
        {
            manager.BuyGoodsAction += OnBuyShopShell;
        }

        protected override void OnHide()
        {
            manager.BuyGoodsAction -= OnBuyShopShell;
        }


        private void OnBuyShopShell(int obj)
        {
            if (goods.GoodsId == obj)
                RefreshView();
        }

        private void RefreshView()
        {
            if (shopShell == null)
            {
                Debug.LogError($"saleManGood id: {saleManGood.id} not find shopShellid :{ saleManGood.shopshellid}");
                return;
            }
            price[0] = shopShell.price[0];
            price[1] = shopShell.price[1];
            price[2] = (int)(shopShell.price[2] * goods.Discount / 100f);
            consumeBar_ConsumeBar.SetCfgInfo(price);
            RewardView rewardView = new RewardView(shopShell.cargo);
            CommItem.SetRewardView(rewardView);
            discountNumber_LocalizationText.text = CommonTools.GetDiscountStr(goods.Discount);
            sellOut.gameObject.SetActive(goods.SaleOut);
        }

        public void PoolSetData(SaleManGoods protoGoods)
        {
            goods = protoGoods;
            saleManGood = manager.GetSaleManGoodsCfgs(goods.GoodsId);
            shopShell = GameDocument.Instance.ShopManager.GetShopSell(saleManGood.shopshellid);
            RefreshView();
        }
    }
}