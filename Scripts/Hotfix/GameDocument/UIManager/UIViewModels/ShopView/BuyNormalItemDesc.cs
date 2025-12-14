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
    public partial class BuyNormalItemDesc : UIControllerBase,IBuyItemDesc
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem;
        [UIFieldInit("name")]
        public GameClass.UI.LocalizationText name;
        [UIFieldInit("info")]
        public GameClass.UI.LocalizationTextEx info;

        public void SetItemInfo(RewardView rewardView)
        {
            name.text = rewardView.Name;
            CommItem.SetRewardView(rewardView);
            info.text = GameDocument.Instance.StrLib[rewardView.TipId];
        }

        public void SetShopInfo(ShopSell shopSell)
        {
            name.text = GameDocument.Instance.StrLib[shopSell.name];
            RewardView rewardView = new RewardView(shopSell.cargo);
            CommItem.SetRewardView(rewardView);
            info.text = GameDocument.Instance.StrLib[shopSell.desc];

        }
    }
}