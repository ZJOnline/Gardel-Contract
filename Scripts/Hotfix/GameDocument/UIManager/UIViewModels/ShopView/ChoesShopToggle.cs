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
    public partial class ChoesShopToggle : UIControllerBase
    {
        [UIFieldInit("toggle")]
        CommToggle toggle;
        [UIFieldInit("comRedPoint")]
        RedPoint comRedPoint;
        protected override void OnAwake()
        {

        }
        protected override void OnShow()
        {

        }
        public void SetType(ShopTypeEnum shopType, System.Action<object, bool> ChoesShop, ToggleGroup toggleGroup)
        {
            comRedPoint.SetPoint(RedTreeNodeName.SHOP_LEAF, ((int)shopType).ToString());
            string shopName = GameDocument.Instance.StrLib[GameDocument.Instance.ShopManager.GetShopConfig((int)shopType).shopname];
            toggle.SetInfoByText(shopName, shopType, ChoesShop, toggleGroup);
        }

        internal void ChoesIt()
        {
            toggle.ChoesIt();
        }
    }
}