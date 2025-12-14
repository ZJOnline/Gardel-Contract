using ETModel;
using GameClass;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix
{
    [UIViewModel("MistItemShopView", EnumUIType.Window)]
    public partial class MistItemShopView : UIViewModelBase
    {
        private ShopCell m_currentShop;

        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            EventManager.Regist(EventId.OnMistLocalPlayerItemChanged, LocalPlayer_OnBagItemChanged);
            EventManager.Regist(HotfixEventId.MistShopGoodsTimesChanged, LocalPlayer_OnBagItemChanged);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.OnMistLocalPlayerItemChanged, LocalPlayer_OnBagItemChanged);
            EventManager.UnRegist(HotfixEventId.MistShopGoodsTimesChanged, LocalPlayer_OnBagItemChanged);
        }

        private void LocalPlayer_OnBagItemChanged()
        {
            if (m_currentShop == null) return;

            SetShopContent(m_currentShop);
        }

        public void SetShopContent(ShopCell currentShop)
        {
            OwenedItems_Image.gameObject.SetActive(GameDocument.Instance.MistBattleManager.CurrentMapRule != ETModel.Proto.EnumMistRuleKind.EmrkMaze);

            //if (OwenedItems.gameObject.activeSelf)
            //{
            //    var rectTf = ShopItemList_LoopListView.gameObject.transform as RectTransform;
            //    rectTf.SetRectTransHeightSize(172.65f);
            //}
            //else
            //{
            //    var rectTf = ShopItemList_LoopListView.gameObject.transform as RectTransform;
            //    rectTf.SetRectTransHeightSize(246f);
            //}

            m_currentShop = currentShop;
            var items = new List<MistItemShopView_ShopItem.ShopItemInfo>();

            foreach (var item in m_currentShop.CellItems)
            {
                if (item.Count == 2)
                {
                    items.Add(new MistItemShopView_ShopItem.ShopItemInfo
                    { ItemType = item[0], ItemId = item[1], ShopPos = currentShop.Position });
                }
            }
            ShopItemList_LoopListView.UpdateList<MistItemShopView_ShopItem.ShopItemInfo, MistItemShopView_ShopItem>(this, items);

            for (int i = 0; i < SlotItemList_MistItemShopView_ItemSlotItem.Count; i++)
            {
                SlotItemList_MistItemShopView_ItemSlotItem[i].SetData(i);
            }
        }
    }
}