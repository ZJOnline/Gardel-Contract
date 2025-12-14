using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using ETModel.Proto;

namespace ETHotfix
{
    [UIViewModel("MistGhostSettlementView", EnumUIType.Window)]
    public partial class MistGhostSettlementView : UIViewModelBase
    {
        protected override void OnAwake()
        {
        }

        protected override void OnShow()
        {
            Btn_Yellow_ButtonEx.onClick.Add(() =>
            {
                OnClickMask();
            });
        }
        List<List<int>> CurLootPack = new List<List<int>>();
        public void SetData(List<Reward> rewards, GhostBusterRankData rankData, List<List<int>> CurLootPack)
        {
            this.CurLootPack = CurLootPack;
            Grid.gameObject.SetActive(false);
            RankText.text = rankData.Rank == -1 ? GameDocument.Instance.StrLib[1068] : rankData.Rank.ToString();
            PointText.text = rankData.Score == 0 ? GameDocument.Instance.StrLib[2293] : rankData.Score.ToString();
            List<RewardView> rewardList = new List<RewardView>();
            foreach (var item in rewards)
            {
                rewardList.Add(new RewardView(item));
            }
            ScrollView_LoopListView.UpdateList<RewardView, CommItemWithName>(this, rewardList);
        }
        protected async override void OnClickMask()
        {
            await GameDocument.Instance.MistBattleManager.ExitMistBattle();
            if (CurLootPack!=null && CurLootPack.Count > 0)
                    CommGetView.Invoke(CurLootPack);

        }
    }
}
