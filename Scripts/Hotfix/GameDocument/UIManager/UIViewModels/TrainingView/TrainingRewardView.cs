using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("TrainingRewardView", EnumUIType.Window)]
    public partial class TrainingRewardView : UIViewModelBase
    {
        TrainingManager manager => GameDocument.Instance.TrainingManager;

        protected override void OnAwake()
        {
            
        }

        protected override void OnShow()
        {
            ShowAwards();
        }

        private async void ShowAwards()
        {
            var list_get = await manager.Send_CS_TrainAwardAll(manager.OpenMapId);
            ListSort(ref list_get);
            if (list_get.Count > 0)
            {
                SetLayout(true);
                ScrollViewGet_LoopListView.UpdateList<RewardView, CommItem>(this, list_get);
            }
            else
            {
                SetLayout(false);
            }
            var list_all = manager.GetAllRewards(manager.OpenMapId);
            ListSort(ref list_all);
            ScrollViewAll_LoopListView.UpdateList<RewardView, CommItem>(this, list_all);
        }

        private void SetLayout(bool ShowGet)
        {
            AwardGet.SetActive(ShowGet);
            RectTransform rectall = AwardAll.transform as RectTransform;
            if (ShowGet)
            {
                rectall.anchoredPosition = new Vector2(0, -115);
                rectall.sizeDelta = new Vector2(0, 135);
            }
            else
            {
                rectall.anchoredPosition = new Vector2(0, 0);
                rectall.sizeDelta = new Vector2(0, 250);
            }
        }

        private void ListSort(ref List<RewardView> list)
        {
            list = list.OrderBy(s => -s.Quality).ToList();
        }
    }
}
