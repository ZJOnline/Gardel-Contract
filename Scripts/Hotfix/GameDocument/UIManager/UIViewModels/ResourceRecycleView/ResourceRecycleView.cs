using ETHotfix.GameManager;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    [UIViewModel("ResourceRecycleView", EnumUIType.Window)]
    public partial class ResourceRecycleView : UIViewModelBase
    {
        ResourceRecycleManager manager => GameDocument.Instance.ResourceRecycleManager;

        protected override void OnAwake()
        {
            Btn_Close.onClick.AddListener(() => Hide());
            Btn_Less_ButtonEx.onClick.AddListener(OnButtonLessClick);
            Btn_More_ButtonEx.onClick.AddListener(OnButtonMoreClick);
        }
        protected override void OnShow()
        {
            manager.action_DataUpdate += OnUpdateUI;
            OnUpdateUI();
        }

        protected override void OnHide()
        {
            manager.action_DataUpdate -= OnUpdateUI;
        }

        private void OnUpdateUI()
        {
            scrollView_LoopListView.UpdateList<ResourceRewardInfo, ResourceRecycleItem>(this, manager.SourceList);
            consumeBar_Less_ConsumeBar.SetRewardView(new RewardView(manager.Consume_Base.RewardType, manager.Consume_Base.Id, manager.Consume_Base.Count));
            consumeBar_More_ConsumeBar.SetRewardView(new RewardView(manager.Consume_Advanced.RewardType, manager.Consume_Advanced.Id, manager.Consume_Advanced.Count));
        }

        private async void OnButtonLessClick()
        {
            if(ResUtil.TryUseResNotShowTip((int)manager.Consume_Base.RewardType, manager.Consume_Base.Id, manager.Consume_Base.Count))
            {
                manager.Send_CS_ClaimResourceRecycleReward(0);
                Hide();
            }
        }

        private async void OnButtonMoreClick()
        {
            if (ResUtil.TryUseResNotShowTip((int)manager.Consume_Advanced.RewardType, manager.Consume_Advanced.Id, manager.Consume_Advanced.Count))
            {
                manager.Send_CS_ClaimResourceRecycleReward(1);
                Hide();
            }
        }
    }
}
