using ETModel;
using GameClass;
using ETHotfix.Proto;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    /// <summary>
    /// 宠物商城
    /// </summary>
    [UIViewModel("ShopView", EnumUIType.Page)]
    public partial class ShopView : UIViewModelBase
    {
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_Shop;
        public Dictionary<ShopTypeEnum, ChoesShopToggle> shopToggles;
        protected override void OnAwake()
        {
            back_ButtonEx.onClick.Add(() => { Hide(); GameDocument.Instance.ShopManager.RestNeedShowShopType(); });
        }
        public static void ShowShopByID(ShopTypeEnum shopId, int groupId = 0)
        {
            GameDocument.Instance.ShopManager.InitNeedShowShopType(shopId, groupId);
            GameDocument.Instance.UIManager.ShowUI<ShopView>();
        }
        protected override void OnShow()
        {
            InitShopInfo(GameDocument.Instance.ShopManager.ShopSettingPro.ViewType, GameDocument.Instance.ShopManager.ShopSettingPro.ChoesType, GameDocument.Instance.ShopManager.ShopSettingPro.GroupId);
        }
        public void InitShopInfo(ShopTypeEnum shopId, ShopTypeEnum choesId, int groupId)
        {
            SetToggles(shopId, choesId, groupId);
        }
        private void SetShopInfo(ShopTypeEnum shopId)
        {
            shopViewCtrl_ShopViewContorl.SetShopInfo((ShopTypeEnum)shopId);
        }
        public void SetToggles(ShopTypeEnum shopId, ShopTypeEnum choesId, int groupId)
        {
            List<ShopTypeEnum> shopIdOrder = GameDocument.Instance.ShopManager.GetOderShopTypes(groupId);
            if (shopToggles == null)
            {
                shopToggles = new Dictionary<ShopTypeEnum, ChoesShopToggle>();
                foreach (var it in shopIdOrder)
                {
                    var toggle = CreateChildController<ChoesShopToggle>("ChoesShopToggle", choesShop_ToggleGroup.transform);
                    toggle.SetType(it, ChoesShop, choesShop_ToggleGroup);
                    shopToggles.Add(it, toggle);
                }
            }
            for (int i = 0; i < shopIdOrder.Count; i++)
            {
                shopToggles[shopIdOrder[i]].gameObject.transform.SetSiblingIndex(i);
            }
            if (!shopToggles.ContainsKey(shopId))
            {
                Debug.LogError($"配置有问题 该商场({shopId})未在该分组({groupId})下");
                shopId = shopIdOrder[0];
            }
            if (!shopToggles.ContainsKey(choesId))
            {
                Debug.LogError($"配置有问题 该商场({choesId})未在该分组下({groupId})");
                choesId = shopIdOrder[0];
            }
            shopToggles[shopId].gameObject.transform.SetAsFirstSibling();
            shopToggles[choesId].ChoesIt();
        }


        public void ChoesShop(object shopId, bool isChoes)
        {
            if (isChoes)
            {
                ShopTypeEnum type = (ShopTypeEnum)shopId;
                SetShopInfo(type);
                GameDocument.Instance.ShopManager.SetChoesType(type);
            }
        }
    }
}