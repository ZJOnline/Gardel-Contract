using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using UnityEngine.UI;
using GameClass;
using ETHotfix.Proto;
using static ETHotfix.RankingListItem;

namespace ETHotfix
{
    [UIViewModel("RankingListView", EnumUIType.Window)]
    public partial class RankingListView : UIViewModelBase
    {
        List<RankingListItem.IRankingListContext> rankingList;

        private EndlessSpireManager manager;
        private PlayerManager playerManager;

        protected override void OnAwake()
        {
            manager = GameDocument.Instance.EndlessSpireManager;
            playerManager = GameDocument.Instance.PlayerManager;
            rankingList = new List<RankingListItem.IRankingListContext>();
            close.onClick.Add(() => { this.Hide(); });
        }
        protected override void OnShow()
        {
            manager.EndlessSpireRankingSucceed += SpireRankingInit;
            Init();
        }
        protected override void OnHide()
        {
            manager.EndlessSpireRankingSucceed -= SpireRankingInit;
        }

        private void SpireRankingInit()
        {
            rankingList.Clear();
            foreach (var data in manager.EndlessSpireRankongList)
            {
                //if (data.PlayerIdx == playerManager.PlayerId)
                //{
                //    data.PlayerSpireLv = manager.SaveSpireLv;
                //    Debug.Log(data.PlayerLv);
                //    rankingList.Add(new RankingListData()
                //    {
                //        endlessSpireRanking = data
                //    });

                //}
                //else
                //{
                rankingList.Add(new RankingListData()
                {
                    endlessSpireRanking = data
                });
                // }
            }

            rankingListScrollView_LoopListView.UpdateList<RankingListItem.IRankingListContext, RankingListItem>(this, rankingList,(item)=> 
            {
                item.ClickItemAction = ClickItemAction;
            });

            if (manager.SavePlayerLocation > 0)
            {
                playerLvl.text = manager.SavePlayerLocation.ToString();
                playerName.text = playerManager.PlayerName;
                lvlNumber.text = playerManager.PlayerLv.ToString();
            }
            else
            {
                playerLvl.text = GameDocument.Instance.StrLib[1068];
                playerName.text = playerManager.PlayerName;
                lvlNumber.text = playerManager.PlayerLv.ToString();
            }
            tier.text = manager.SaveSpireLv.ToString();
        }
        private void ClickItemAction(IRankingListContext mData)
        {
            GameDocument.Instance.PlayerManager.ClaimRecentPassed(mData.endlessSpireRanking.PlayerIdx, EnumRankingType.ErtSpire, (data) =>
            {
                GameDocument.Instance.UIManager.ShowUI<MainLinePassTeam>().SetData(data);
            });
        }

        public void Init()
        {
            manager.EndlessSpireRankingInfo();
        }

    }
    public class RankingListData : RankingListItem.IRankingListContext
    {
        public EndlessSpireRanking endlessSpireRanking { get; set; }
    }
}