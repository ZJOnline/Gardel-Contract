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
using static ETHotfix.UIControllerBase;

namespace ETHotfix
{
    public partial class SimpleExchangeActivity : GeneralActivity
    {
        public override string PageNodeName => AssetList.ActivitySimpleExchangeView;

        public ActivityBuyItem needShowItem;
        public override string ActivityDescrib => string.Format(base.ActivityDescrib, ResUtil.GetCurResNumber(BuyItemList[0].Price));
        public SimpleExchangeActivity(ClientActivity activityData) : base(activityData)
        {
        }
        public override void Init(ClientActivity activityData)
        {
            base.Init(activityData);
            foreach (var it in BuyItemList)
            {
                if (it.SpeicalType == 1)
                {
                    needShowItem = it;
                    if (needShowItem.RewardList.Count == 0)
                        Debug.Log("SimpleExchangeActivity needShowItem.RewardList.Count=0 ");
                    break;
                }
            }
        }
        public override void Reset()
        {
            needShowItem = null;
        }

    }
}