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
using Google.Protobuf.Collections;
using static ETHotfix.UIControllerBase;

namespace ETHotfix
{

    public class LimitedTimeDiscountStoreActivity : GeneralActivity
    {
        public override string PageNodeName => AssetList.LimitedTimeDiscountStorePage;

        public LimitedTimeDiscountStoreActivity(ClientActivity activityData) : base(activityData)
        {

        }
        public List<ActivityBuyItem> GetShopShells()
        {
            return BuyItemList.OrderByDescending((s) => (s.AlreadBuyTimes < s.LimitBuyCount? 100000 : 0) + s.Id).ToList();
        }
    }
}