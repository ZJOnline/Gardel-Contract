using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using System;
using ETHotfix.GameManager;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("MineRewardSelectView", EnumUIType.Window)]
    public partial class MineRewardSelectView : UIViewModelBase, IUIUpdator
    {
        public RewardView SelectReward { get; set; }
        public Mine DataContext { get; private set; }

        private int RemainCloseTime;
        private GPCommon.Timer timer;
        private List<RewardView> rewardOptions;

        protected override void OnAwake()
        {
            Btn_Sel_ButtonEx.onClick.Add(OnButtonClick);
            foreach (var selection in SelectionList_MineRewardSelectItem)
            {
                selection.HostView = this;
            }
        }

        public void InitOptions(Mine mine)
        {
            DataContext = mine;

            timer?.TryKill();
            timer = null;

            rewardOptions = mine.RewardOptions;
            RemainCloseTime = GameDocument.Instance.GameConfig.chooseminerewardtime;
            SelectReward = rewardOptions[0];

            for (int i = 0; i < SelectionList_MineRewardSelectItem.Count; i++)
                SelectionList_MineRewardSelectItem[i].SetReward(rewardOptions[i]);

            timer = GPCommon.Timer.EndlessRepeat(1, () =>
             {
                 if (RemainCloseTime > 0)
                 {
                     RemainCloseTime--;
                     btnTxt.text = string.Format(GameDocument.Instance.StrLib[2112], RemainCloseTime);
                 }
             });
        }

        protected override void OnHide()
        {
            timer?.TryKill();
            timer = null;
        }

        public void OnUpdate()
        {
            if (DataContext == null || DataContext.State != Proto.EnumMineState.EmsChoosingReward)
                Hide();
        }

        private void OnButtonClick()
        {
            GameDocument.Instance.MinecraftManager.SendRewardSelection(rewardOptions.IndexOf(SelectReward), DataContext);
            Hide();
        }

        protected override void OnClickMask() { }
    }
}
