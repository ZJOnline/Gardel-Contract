/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/9/13 19:51:43
* 文件名：CrossArenaShopView
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    /// <summary>
    /// 新擂台赛商店
    /// </summary>
    [UIViewModel("CrossArenaShopView", EnumUIType.Page)]
    public partial class CrossArenaShopView : UIViewModelBase
    {
        const int CrossArenaGroup = 1;
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_Shop;
        public Dictionary<ShopTypeEnum, ChoesShopToggle> shopToggles;
        protected override void OnAwake()
        {
            back_ButtonEx.onClick.Add(() => { Hide(); GameDocument.Instance.ShopManager.RestNeedShowShopType(); });
        }
        public static void ShowShop(ShopTypeEnum shopId)
        {
            GameDocument.Instance.ShopManager.InitNeedShowShopType(shopId, CrossArenaGroup);
            GameDocument.Instance.UIManager.ShowUI<CrossArenaShopView>();
        }
        protected override void OnShow()
        {
            InitShopInfo(GameDocument.Instance.ShopManager.ShopSettingPro.ViewType, GameDocument.Instance.ShopManager.ShopSettingPro.ChoesType, GameDocument.Instance.ShopManager.ShopSettingPro.GroupId);
            int lvl = GameDocument.Instance.ContestArenaManager.LvGrade;
            int currentExp = GameDocument.Instance.ContestArenaManager.CrossArenaInfo != null ? GameDocument.Instance.ContestArenaManager.CrossArenaInfo.CurrGrade : 1;
            var cfg = GameDocument.Instance.CrossArenaVipModuleManager.GetCrossArenaLvCfg(lvl);
            if (cfg.nextlvlexp > 0)
            {
                VipExpSlider_Slider.value = (currentExp / (float)cfg.nextlvlexp);
                ExpPercent_Text.text = string.Format(ColorStringUtil.numberFormat1, currentExp, cfg.nextlvlexp);
            }
            else
            {
                VipExpSlider_Slider.value = 1;
                ExpPercent_Text.text = GameDocument.Instance.StrLib[1388];
            }
            CurVipLevel_Text.text = GameDocument.Instance.StrLib[cfg.name];
            VipIcon.SetSprite(cfg.icon);
            var lvlCfg = GameDocument.Instance.CrossArenaVipModuleManager.GetHotfixCrossArenaLvCfg(lvl);
            shopLvl.text = lvlCfg.shop_lvl.ToString();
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
            if (shopIdOrder.Count > 1)
            {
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
            else
            {
                ChoesShop(shopId, true);
            }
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