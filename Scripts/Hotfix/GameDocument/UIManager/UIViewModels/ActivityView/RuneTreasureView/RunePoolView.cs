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
    [UIViewModel("RunePoolView", EnumUIType.Window)]
    public partial class RunePoolView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            int sum = GameDocument.Instance.RuneTreasureManager.RuneTreasurePools.Sum((s) => s.Reward.RandomOdds);
            ScrollView_LoopListView.UpdateList<RuneTreasurePool, RuneLimitAwardItem>(this, GameDocument.Instance.RuneTreasureManager.RuneTreasurePools, (s) => s.SetSumOdd(sum));
        }
        protected override void OnShow()
        {
            ScrollView_LoopListView.MovePanelToItemIndex(0, 0);
        }
        protected override void OnHide()
        {
        }
    }
}