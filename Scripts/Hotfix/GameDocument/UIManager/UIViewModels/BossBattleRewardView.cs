using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("BossBattleRewardView", EnumUIType.Window)]
    public partial class BossBattleRewardView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(()=>{ Hide(); });
        }
        protected override void OnShow()
        {
           var all= GameDocument.Instance.BossBattleManager.GetRewardViews();
            ScrollView_LoopListView.UpdateList<RewardView, RewardViewItem>(this, all);
        }
    }
}
