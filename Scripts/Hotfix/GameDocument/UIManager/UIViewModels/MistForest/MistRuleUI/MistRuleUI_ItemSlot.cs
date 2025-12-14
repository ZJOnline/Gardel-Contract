using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;

namespace ETHotfix
{
    public class MistRuleUI_ItemSlot : UIControllerBase, IUIUpdator, IMistRuleUI
    {
        [UIFieldInit("itemList")]
        public List<MistRuleUI_ItemSlotItem> ItemList;
        [UIFieldInit("itemPopInfo")]
        public MistRuleUI_ItemPop PopUI;

        PlayerUnit LocalPlayer => GameDocument.Instance.MistBattleManager.MistEnv?.LocalPlayer;

        protected override void OnAwake()
        {
            foreach (var item in ItemList)
                item.OnItemClicked += Item_OnItemClicked;

            PopUI.gameObject.SetActive(false);
        }

        protected override void OnShow()
        {
            EventManager.Regist(ETModel.EventId.OnMistLocalPlayerItemChanged, UpdateBagItemUI);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(ETModel.EventId.OnMistLocalPlayerItemChanged, UpdateBagItemUI);
        }

        private void Item_OnItemClicked(int index)
        {
            if (LocalPlayer != null)
                LocalPlayer.ItemBag.UseItem(index);
        }

        private bool cacheEnableUseItem = false;
        private void UpdateEnableState()
        {
            if (LocalPlayer == null) return;

            if (cacheEnableUseItem == LocalPlayer.EnableUseItem) return;
            cacheEnableUseItem = LocalPlayer.EnableUseItem;

            for (int i = 0; i < ItemList.Count; i++)
            {
                if (cacheEnableUseItem)
                    ItemList[i].ItemIcon.Recovery();
                else
                    ItemList[i].ItemIcon.SetUIGray();
            }
        }

        private void UpdateBagItemUI()
        {
            if (LocalPlayer == null) return;

            for (int i = 0; i < ItemList.Count; i++)
            {
                ItemList[i].SetItem(i, LocalPlayer.ItemBag.PeekItem(i), PopUI);
            }
        }

        public void OnUpdate()
        {
            UpdateEnableState();
        }

        public void Refresh()
        {
            UpdateBagItemUI();
            UpdateEnableState();
        }
    }
}
