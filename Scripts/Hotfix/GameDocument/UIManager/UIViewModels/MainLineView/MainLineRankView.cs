using ETHotfix.Proto;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ETHotfix.GameManager.MistBattleRank;
using ETModel;
namespace ETHotfix
{
    [UIViewModel("MainLineRankView", EnumUIType.Window)]
    public partial class MainLineRankView : UIViewModelBase
    {
        List<RankData> rankingList;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.MainLineManager.ClaimPassedRanking();
            GameDocument.Instance.MainLineManager.OnClaimMainlineRankUpdate += MainLineManager_OnClaimMainlineRankUpdate;
            MainLineManager_OnClaimMainlineRankUpdate();
        }

        private void MainLineManager_OnClaimMainlineRankUpdate()
        {
            rankingList = new List<RankData>();
            var ranks = GameDocument.Instance.MainLineManager.mainLineRankingInfos;
            foreach (var item in ranks)
            {
                rankingList.Add(new RankData()
                {
                    PlayerIdx = item.PlayerIdx,
                    Avater = item.PlayerAvatar,
                    AvatarBorder = item.AvatarBorder,
                    AvatarRankIndex = item.AvatarBorderRank,
                    Level = item.PlayerLv,
                    Name = item.PlayerName,
                    Score = item.PassedCount,
                    Rank = item.RankingNum,
                    TitleId = item.TitleId
                });
            }
            RankList_LoopListView.UpdateList<RankData, MistForestRankItem>(this, rankingList, (item) =>
             {
                 item.ClickAction = clickItem;
             });
            SelfRankValue_Text.text = GameDocument.Instance.MainLineManager.MyRank > 0 ? GameDocument.Instance.MainLineManager.MyRank.ToString() : GameDocument.Instance.StrLib[1068];
            SelfScoreValue_Text.text = GameDocument.Instance.MainLineManager.MyPassNode.ToString();
        }
        private void clickItem(RankData data)
        {
            GameDocument.Instance.PlayerManager.ClaimRecentPassed(data.PlayerIdx, EnumRankingType.ErtMainLine, (passdata) =>
            {
                GameDocument.Instance.UIManager.ShowUI<MainLinePassTeam>().SetData(passdata);
            });
        }

        protected override void OnHide()
        {
            GameDocument.Instance.MainLineManager.OnClaimMainlineRankUpdate -= MainLineManager_OnClaimMainlineRankUpdate;
        }
    }
    public class MainlineRankingListData : RankingListItem.IRankingListContext
    {
        public EndlessSpireRanking endlessSpireRanking { get; set; }
    }

}
