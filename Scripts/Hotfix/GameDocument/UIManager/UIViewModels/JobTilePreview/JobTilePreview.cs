using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("JobTilePreview", EnumUIType.Window)]
    public partial class JobTilePreview : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);

            List<int> jobTileLevelsWithReward = new List<int>();
            foreach (var item in GameDocument.Instance.TheWarManager.JobTilesRewards)
            {
                if (item.Value.Count > 0)
                    jobTileLevelsWithReward.Add(item.Key);
            }

            JobtileRewardScoll_LoopListView.UpdateList<int, JobTilePreview_RewardItem>(this, jobTileLevelsWithReward);
        }
    }
}
