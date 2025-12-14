using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using GPCommon;
using SuperScrollView;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public class FestivalBossView_RankWindow : UIControllerBase
    {
        [UIFieldInit("OpenRankRewardButton")]
        public CImage OpenRankRewardButton_Image;
        [UIFieldInit("OpenRankRewardButton")]
        public ButtonEx OpenRankRewardButton_ButtonEx;
        [UIFieldInit("MyRankValue")]
        public UnityEngine.UI.Text MyRankValue_Text;
        [UIFieldInit("MyRankValue")]
        public UnityEngine.UI.ContentSizeFitter MyRankValue_ContentSizeFitter;
        [UIFieldInit("rankingListScrollView")]
        public UnityEngine.UI.ScrollRect rankingListScrollView_ScrollRect;
        [UIFieldInit("rankingListScrollView")]
        public SuperScrollView.LoopListView rankingListScrollView_LoopListView;
        [UIFieldInit("rankValue")]
        public UnityEngine.UI.Text rankValue_Text;
        [UIFieldInit("rankValue")]
        public UnityEngine.UI.ContentSizeFitter rankValue_ContentSizeFitter;
        [UIFieldInit("rankIndex")]
        public UnityEngine.UI.ContentSizeFitter rankIndex_ContentSizeFitter;
        [UIFieldInit("rankIndex")]
        public UnityEngine.UI.Text rankIndex_Text;
        [UIFieldInit("LowestRankingPoints")]
        public UnityEngine.UI.Text LowestRankingPoints;


        private GPCommon.Timer timeRemainTimer;



        private FestivalBossActivity activity;
        float refreshTime = 60f;

        protected override void OnAwake()
        {
            OpenRankRewardButton_ButtonEx.onClick.Add(OnClickOpenRewardView);
        }
        protected override void OnShow()
        {
            SetActivity(GameDocument.Instance.FestivalBossManager.Activity);
        }
        private void OnClickOpenRewardView()
        {
            GameDocument.Instance.UIManager.ShowUI<RankActivityRewardView>().SetupData(activity);
        }

        public void SetActivity(FestivalBossActivity activity)
        {
            this.activity = activity;

            UpdatePageUI();



            UpdateTime();
            timeRemainTimer?.TryKill();
            timeRemainTimer = null;
            timeRemainTimer = GPCommon.Timer.EndlessRepeat(refreshTime, UpdateTime);
        }
        private void UpdateTime()
        {
            if (activity == null) return;

            UpdatePageUI();
        }
        private async void UpdatePageUI()
        {
            List<RankActivity.RankPlayerData> rankList = await activity.GetRankDataList();
            rankingListScrollView_LoopListView.UpdateList<RankActivity.RankPlayerData, RankActivityPage_RankPlayerItem>(this, rankList);

            rankIndex_Text.text =
                activity.MyRankIndex == -1 ?
                GameDocument.Instance.StrLib[1068] :
                activity.MyRankIndex.ToString();
            rankValue_Text.text = string.Format(ColorStringUtil.Kuohao,activity.MyRankValue);
            LowestRankingPoints.text = string.Format(GameDocument.Instance.StrLib[5003016], GameDocument.Instance.FestivalBossManager.Info.LowestRankingScore);
        }



        protected override void OnHide()
        {
            timeRemainTimer?.TryKill();
            timeRemainTimer = null;
        }
    }
}
