using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("RankActivityWindow", EnumUIType.Window)]
    public partial class RankActivityWindow : UIViewModelBase
    {
        GeneralWithRankActivity activity;

        protected override void OnAwake()
        {
            //OpenRankRewardButton_ButtonEx.onClick.Add(OnClickOpenRewardView);
            Btn_Close.onClick.Add(Hide);
        }

        private void OnClickOpenRewardView()
        {
            GameDocument.Instance.UIManager.ShowUI<RankActivityRewardView>().SetupData(activity);
        }

        public void SetActivity(GeneralWithRankActivity activity)
        {
            this.activity = activity;

            UpdatePageUI();
        }

        private async void UpdatePageUI()
        {
            List<RankActivity.RankPlayerData> rankList = await activity.GetRankDataList();
            rankingListScrollView_LoopListView.UpdateList<RankActivity.RankPlayerData, RankActivityPage_RankPlayerItem>(this, rankList);
            MyRankValue_Text.text =
                activity.MyRankIndex == -1 ?
                GameDocument.Instance.StrLib[1068] :
                activity.MyRankIndex.ToString();
            myRankValueTxt.text = getMyRankValueTitleString(activity.RankType);
            rankValue_RankActivityPage_RankValue.SetRankValue(activity.RankType, activity.MyRankValue);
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
                case EnumRankingType.ErtPetAvoidance:return STRLIB[5005003];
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
                case EnumRankingType.ErtPetAvoidance: return STRLIB[5005007];
                default: return String.Empty;
            }
        }

        protected override void OnHide()
        {
        }
    }
}
