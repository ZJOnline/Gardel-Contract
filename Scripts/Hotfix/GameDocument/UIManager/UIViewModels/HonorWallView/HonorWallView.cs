using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using System.Collections.Generic;
using GPCommon;
using System.Linq;
using ETHotfix;

namespace ETHotfix
{
    [UIViewModel("HonorWallView", EnumUIType.Page)]
    public partial class HonorWallView : UIViewModelBase
    {
        /// <summary>
        /// 入场动画间隔
        /// </summary>
        public const float ENTER_ANIM_TIME = 0.08f;
        private HonorWallManager manager = GameDocument.Instance.HonorWallManager;
        private GPCommon.Timer changeIsInitTimer;//延迟更改manager.isInit
        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(Hide);
            tg_Season_Toggle.onValueChanged.Add(OnToggleChanged);
            tg_Stable_Toggle.onValueChanged.Add(OnToggleChanged);

        }
        protected override async void OnShow()
        {
            base.OnShow();
            await manager.UpdateHonorWallInfo();
            updateTogglePage(true);

            changeIsInitTimer?.TryKill();
            changeIsInitTimer = GPCommon.Timer.DelayAction(0.8f, () => { manager.isInit = true; });
        }

        protected override void OnHide()
        {
            base.OnHide();
            manager.isInit = false;

            changeIsInitTimer?.TryKill();
            changeIsInitTimer = null;
        }


        private void OnToggleChanged(bool obj)
        {
            if (obj)
            {
                updateTogglePage(true);
            }
        }

        private void updateTogglePage(bool isInit=false)
        {
            StableListView_LoopListView.gameObject.SetActiveEx(tg_Stable_Toggle.isOn);
            SeasonListView_LoopListView.gameObject.SetActiveEx(tg_Season_Toggle.isOn);

            if (tg_Season_Toggle.isOn && (SeasonListView_LoopListView.ItemTotalCount == 0 || isInit))
            {
                var groupList = GameDocument.Instance.HonorWallManager.GetRankGroupData();
                SeasonListView_LoopListView.UpdateList<HonorWallManager.RankEntrySeasonGroupData, HonorWallView_RankEntryGrouper>(this, groupList);
            }
            else if(StableListView_LoopListView.ItemTotalCount == 0 || isInit)
            {
                var rankDataList = GameDocument.Instance.HonorWallManager.GetRankStableGroupData();
                StableListView_LoopListView.UpdateList<HonorWallManager.RankEntryStableGroupData, HonorWallView_StableGrouper>(this, rankDataList);
            }
        }


    }
}
