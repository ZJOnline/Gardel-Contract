using ETModel;
using GameClass;
using ETHotfix.Proto;
using System;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using Excel;
using SuperScrollView;

namespace ETHotfix
{
    /// <summary>
    /// 宠物商城
    /// </summary>
    [UIViewModel("RuneTreasureShopView", EnumUIType.Page)]
    public partial class RuneTreasureShopView : UIViewModelBase, IUIUpdator
    {

        private StrLib strLib;
        List<ShopigInfo> petShop;

        public delegate void OnShopIdDragHandle(int id);
        public event OnShopIdDragHandle OnShopIdDrag;
        LoopListViewHelper.LoopListOption listOption;
        RuneTreasureManager manager;
        List<List<int>> showCurrencys = new List<List<int>>();
        protected override void OnAwake()
        {
            showCurrencys.Add(new List<int>() { 3, (int)ItemIDEnum.GhostStone });
            manager = GameDocument.Instance.RuneTreasureManager;
            strLib = GameDocument.Instance.StrLib;

            BackBtn_ButtonEx.onClick.Add(() => { Hide(); });

            leftBtn_ButtonEx.onClick.Add(() =>
            {
                listOption.RollToLastPage();
            });
            rightBtn_ButtonEx.onClick.Add(() =>
            {
                listOption.RollToNextPage();
            });
            leftBtn_ButtonEx.gameObject.SetActive(false);
            rightBtn_ButtonEx.gameObject.SetActive(false);
            shopCenterScroll_LoopListView.mOnSnapNearestChanged += OnSnapNearestChanged;
            InitCurrecyBar();
        }

        protected override void OnShow()
        {
            InitShopInfo();
            LoadShopingData();
            manager.RefreshShop += LoadShopingData;
        }
        protected override void OnHide()
        {
            manager.RefreshShop -= LoadShopingData;
        }

        List<CurrecyBar> currecyBarItems = new List<CurrecyBar>();

        private void InitCurrecyBar()
        {
            foreach (CurrecyBar it in currecyBarItems)
            {
                it.Hide();
            }
            int i = 0;
            foreach (var it in showCurrencys)
            {
                CurrecyBar bar = null;
                if (currecyBarItems.Count > i)
                {
                    bar = currecyBarItems[i];
                }
                else
                {
                    bar = CreateChildController<CurrecyBar>("CurrencyBar", currencyBars_ContentSizeFitter.transform);
                    currecyBarItems.Add(bar);
                }
                bar.Show();
                bar.SetType((MoneyType)it[0], null, it[1]);
                i++;
            }
        }

        public void InitShopInfo()
        {
            if (shopCenterScroll_LoopListView.IsInited)
            {
                shopCenterScroll_LoopListView.ResetListView();
            }
            leftBtn_ButtonEx.gameObject.SetActive(false);
        }

        /// <summary>
        /// 商品实例化
        /// </summary>
        private void LoadShopingData()
        {
            petShop = manager.ShopInfos;
            rightBtn_ButtonEx.gameObject.SetActive(petShop.Count > shopCenterScroll_ScrollRect.content.GetChild(0).childCount);
            shopCenterScroll_LoopListView.SetSnapTargetItemIndex(0);
            UpdateView();
        }
        public void UpdateView()
        {
            listOption = shopCenterScroll_LoopListView.UpdateList<ShopigInfo, ShopingItem>(this, petShop, (shopingItem) =>
            {
                shopingItem.shopingItemAction = SelectShopShell;
            });
            listOption.SetPageMode();
        }


        /// <summary>
        /// 商品操作
        /// </summary>
        /// <param name="item"></param>
        private void SelectShopShell(ShopingItem item)
        {
            if (item == null) { return; }
            if ((item.ShopigInfo.buyLimit > 0) && (item.ShopigInfo.residueCount <= 0))
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[3036]);
                return;
            }
            buyShopingItem.InvokeNormal(item.ShopigInfo, (number) =>
                   {
                       manager.ReqBuyRuneTreasure(item.id, number);
                   });
        }


        void OnSnapNearestChanged(LoopListView listView, LoopListViewItem item)
        {
            SetLeftAndRightBtn();
        }
        public void SetLeftAndRightBtn()
        {
            int curNearestItemIndex = shopCenterScroll_LoopListView.CurSnapNearestItemIndex;
            leftBtn_ButtonEx.gameObject.SetActive(curNearestItemIndex >= 1);
            rightBtn_ButtonEx.gameObject.SetActive(curNearestItemIndex + 1 < shopCenterScroll_LoopListView.ItemTotalCount);
        }

        public void OnUpdate()
        {
            countDownText.text = manager.Activity.GetTimeDescript();
        }
    }
}