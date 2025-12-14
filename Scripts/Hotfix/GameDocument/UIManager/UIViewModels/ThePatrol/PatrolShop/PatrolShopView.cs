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
    [UIViewModel("PatrolShopView", EnumUIType.Window)]
    public partial class PatrolShopView : UIViewModelBase
    {
        PatrolManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PatrolManager;
            Btn_Close.onClick.Add(OnClose);
            Btn_Yellow_ButtonEx.onClick.Add(OnSure);
        }

        private void OnSure()
        {
            if (lasetItem != null)
            {
                if (lasetItem.goods.SaleOut)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[4012]);
                    return;
                }
                OnBuyIt(lasetItem.goods.GoodsId);
                //buyShopingItem.InvokeByShop(lasetItem.shopShell.id, 1, ShopTypeEnum.SteScaleMan, lasetItem.goods.Discount, OnBuyIt);
            }
            else
            {
                TipsView.ShowTipsView(GameDocument.Instance.StrLib[1631]);
            }
        }


        private void OnBuyIt(int obj)
        {
            manager.BuyShop(lasetItem.goods.GoodsId);
        }

        protected override void OnClickMask()
        {
            HideWindow();
        }
        private void OnClose()
        {
            HideWindow();
        }
        private void HideWindow()
        {
            if (!manager.PlayerStatus.SaleMan.Open)
            {
                manager.PlayerStatus.SaleMan.Open = true;
                if (manager.PlayerStatus.SaleMan.GoodsList.FirstOrDefault(it => !it.SaleOut) != null)
                {
                    var view = GameDocument.Instance.UIManager.GetUIViewModel<ThePatrolMapView>();
                    if (view != null)
                        view.PlaySaleManAnimation();
                }
            }
            Hide();
        }

        protected override void OnShow()
        {
            foreach (var it in manager.PlayerStatus.SaleMan.GoodsList.ToList())
            {
                Debug.Log($"id :{it.GoodsId}   {it.SaleOut}");
            }
            List_UIControlPool.UpdateList<SaleManGoods, PatrolShopingItem>(manager.PlayerStatus.SaleMan.GoodsList.ToList(), (it) => it.SelectAction = OnSelectItem);
        }
        PatrolShopingItem lasetItem;
        private void OnSelectItem(PatrolShopingItem obj)
        {
            if (lasetItem != null)
            {
                lasetItem.SelectIt(false);
            }
            lasetItem = obj;
        }

        protected override void OnHide()
        {

            if (lasetItem != null)
            {
                lasetItem.SelectIt(false);
            }
            lasetItem = null;
        }
    }
}