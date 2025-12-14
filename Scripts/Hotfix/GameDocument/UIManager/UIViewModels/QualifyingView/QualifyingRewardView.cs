using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using static ETHotfix.GameManager.RankActivity;
using ETHotfix.GameManager;
using System.Linq;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("QualifyingRewardView", EnumUIType.Window)]
    public partial class QualifyingRewardView : UIViewModelBase
    {
        QualifyingManager mgr;

        private bool isRewardInit;
        // private RankActivity rankActivity;
        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.QualifyingManager;
            
            Btn_Close.onClick.Add(Hide);
            
            RewardToggle_Toggle.onValueChanged.Add(OnToggleChanged);
        }

        private void OnToggleChanged(bool obj)
        {
            if (RewardToggle_Toggle.isOn && !isRewardInit)
            {
                isRewardInit = true;
                SetRankReward();
            }
        }

        protected override async void OnShow()
        {
            SetDanReward();
            DanToggle_Toggle.isOn = true;
        }
        
        private void SetDanReward()
        {
            for (int i = 0; i < DanRewardItems.Count; i++)
            {
                var rewardItem = DanRewardItems[i];
                var DanCfg = mgr.DanConfigs.ElementAt(i);
                rewardItem.SetData(DanCfg);
            }
        }

        private void SetRankReward()
        {
            var rewards = mgr.GetWorldRankingRewards();
            for (int i = 0; i < RankRewardItems.Count; i++)
            {
                var rewardItem = RankRewardItems[i];
                var cfgId = rewards.ElementAt(i);
                rewardItem.SetData(cfgId);
            }
            
            BattleSeasonTip_Text.text = string.Format(GameDocument.Instance.StrLib[9313],mgr.GetSeasonEndTimeStr());
            // RewardList_LoopListView.UpdateList<RankRewardData, BossBattleRankRewardItem>(this, rewardDatas);
        }
    }


}
