using ETModel.Proto;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using UnityEngine.EventSystems;
using System;
using ETHotfix.GameManager;

namespace ETHotfix
{
    public class MistItemShopView_ItemSlotItem : UIControllerBase
    {
        private int m_itemSlotIndex;
        private MistItemShop ItemShop => GameDocument.Instance.MistBattleManager.ItemShop;

        [UIFieldInit("Icon")]
        public Image ItemIcon;
        [UIFieldInit("ItemSlot")]
        public Image ItemBorder;

        protected override void OnAwake()
        {
            ItemShop.OnItemChanged += UpdateItem;
        }

        protected override void OnDispose()
        {
            ItemShop.OnItemChanged -= UpdateItem;
        }

        public void UpdateItem(int index, int itemId)
        {
            if (index == m_itemSlotIndex)
            {
                var itemConf = GameDocument.Instance
                    .ExcelLoader
                    .GetExcelData<Excel.MistItem>()["itemid"][itemId];
                if (itemConf != null)
                {
                    ItemIcon.gameObject.SetActive(true);
                    ItemIcon.SetSprite(itemConf.iconres);
                    ItemBorder.SetQualityResBg(itemConf.quality);
                }
                else
                {
                    ItemIcon.gameObject.SetActive(false);
                    ItemBorder.SetSprite(UISpriteLoader.UIBase._common_di_kapaichao);
                }
            }
        }

        public void SetData(int itemIndex)
        {
            m_itemSlotIndex = itemIndex;
            var itemType = ItemShop.GetSlotItem(m_itemSlotIndex);
            UpdateItem(m_itemSlotIndex, itemType);
        }
    }
}
