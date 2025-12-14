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
    public partial class RuneLimitAwardItem : UIControllerBase, IUIPool<RuneTreasurePool>, ILoopListItem<RuneTreasurePool>
    {
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name;
        [UIFieldInit("LimitMark")]
        public GameClass.UI.LocalizationImage LimitMark;
        RuneTreasurePool data;
        public void PoolSetData(RuneTreasurePool data)
        {
            SetData(data);
        }

        public void SetData(RuneTreasurePool data)
        {
            this.data = data;
            LimitMark.gameObject.SetActive(data.Limited);
            CommItem_CommItem.SetData(new RewardView(data.Reward.RewardType, data.Reward.Id, data.Reward.Count));
        }

        public void SetSumOdd(int sum)
        {
            Name.text = string.Format(GameDocument.Instance.StrLib[1830], ((data.Reward.RandomOdds / (float)sum) * 100).ToAutoFloat2Str());
        }
    }
}