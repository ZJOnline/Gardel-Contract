using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using SuperScrollView;
using System;
using GPCommon;
using System.Collections.Generic;
using Excel;
using DG.Tweening;

namespace ETHotfix
{
    public class RankActivityPage : UIControllerBase
    {
        [UIFieldInit("desStr")]
        public Text DescribTxt;
        [UIFieldInit("RemainingTime")]
        public Text TextValue;
        [UIFieldInit("Remaining")]
        public Text Remaining;
        [UIFieldInit("BannerImage")]
        public Image ActivityBanner;
        [UIFieldInit("OpenRankRewardButton")]
        public Button OpenRankRewardButton;
        [UIFieldInit("MyRankValue")]
        public Text MyRankValue;
        [UIFieldInit("myRankValueTxt")]
        public Text myRankValueTxt;
        [UIFieldInit("MyrankValue")]
        public RankActivityPage_RankValue MyrankValue;
        [UIFieldInit("RankValueTitle")]
        public Text RankValueTitle;
        [UIFieldInit("rankingListScrollView")]
        public LoopListView rankingListScrollView;
        [UIFieldInit("ActivityDetailBtnControl")]
        public ActivityDetailBtnControl ActivityDetailBtnControl;

        private GPCommon.Timer timeRemainTimer;

        private RankActivity activity;

        protected override void OnAwake()
        {
            OpenRankRewardButton.onClick.Add(OnClickOpenRewardView);
        }

        private void OnClickOpenRewardView()
        {
            GameDocument.Instance.UIManager.ShowUI<RankActivityRewardView>().SetupData(activity);
        }

        public void SetActivity(RankActivity activity)
        {
            this.activity = activity;

            ActivityDetailBtnControl.SetDetail(activity);
            UpdatePageUI();

            UpdateTime();
            timeRemainTimer?.TryKill();
            timeRemainTimer = null;
            timeRemainTimer = GPCommon.Timer.EndlessRepeat(1, UpdateTime);
        }

        private async void UpdatePageUI()
        {
            List<RankActivity.RankPlayerData> rankList = await activity.GetRankDataList();
            rankingListScrollView.UpdateList<RankActivity.RankPlayerData, RankActivityPage_RankPlayerItem>(this, rankList);

            ActivityBanner.SetSpriteNameWithURL(activity.BannerName);
            DescribTxt.text = activity.Describe;
            MyRankValue.text =
                activity.MyRankIndex == -1 ?
                GameDocument.Instance.StrLib[1068] :
                activity.MyRankIndex.ToString();
            myRankValueTxt.text = getMyRankValueTitleString(activity.RankType);
            MyrankValue.SetRankValue(activity.RankType, activity.MyRankValue);
            RankValueTitle.text = getRankValueTitleString(activity.RankType);
        }

        private string getRankValueTitleString(EnumRankingType rankType)
        {
            var STRLIB = GameDocument.Instance.StrLib;
            switch (rankType)
            {
                case EnumRankingType.ErtAbility: return STRLIB[2822];
                case EnumRankingType.ErtArenaGainScore: return STRLIB[2823];
                case EnumRankingType.ErtArenaScoreLocal: return STRLIB[2824];
                case EnumRankingType.ErtMainLine: return STRLIB[2825];
                case EnumRankingType.ErtMineScore: return STRLIB[2826];
                //case EnumRankingType.ErtMistKillBoss: return STRLIB[2827];
                //case EnumRankingType.ErtMistKillPlayer: return STRLIB[2828];
                //case EnumRankingType.ErtMistScoreLocal: return STRLIB[2829];
                case EnumRankingType.ErtPetAbility: return STRLIB[2830];
                case EnumRankingType.ErtPlayerLevel: return STRLIB[2831];
                case EnumRankingType.ErtSpire: return STRLIB[2832];
                case EnumRankingType.ErtRecharge: return STRLIB[133];
                case EnumRankingType.ErtConsumeCoupon:return STRLIB[133];
                default: return String.Empty;
            }
        }

        private string getMyRankValueTitleString(EnumRankingType rankType)
        {
            var STRLIB = GameDocument.Instance.StrLib;
            switch (rankType)
            {
                case EnumRankingType.ErtAbility: return STRLIB[2811];
                case EnumRankingType.ErtArenaGainScore: return STRLIB[2812];
                case EnumRankingType.ErtArenaScoreLocal: return STRLIB[2813];
                case EnumRankingType.ErtMainLine: return STRLIB[2814];
                case EnumRankingType.ErtMineScore: return STRLIB[2815];
                //case EnumRankingType.ErtMistKillBoss: return STRLIB[2816];
                //case EnumRankingType.ErtMistKillPlayer: return STRLIB[2817];
                //case EnumRankingType.ErtMistScoreLocal: return STRLIB[2818];
                case EnumRankingType.ErtPetAbility: return STRLIB[2819];
                case EnumRankingType.ErtPlayerLevel: return STRLIB[2820];
                case EnumRankingType.ErtSpire: return STRLIB[2821];
                default: return String.Empty;
            }
        }

        private void UpdateTime()
        {
            if (activity == null) return;

            Remaining.text = GameDocument.Instance.StrLib[activity.State == Activity.EnumActivityState.CommingSoon ? 353 : 1004];
            TextValue.text = activity.GetStateRelativeTimeSpan().GetACTEndCountDown();
        }

        protected override void OnHide()
        {
            timeRemainTimer?.TryKill();
            timeRemainTimer = null;
        }
    }
}
