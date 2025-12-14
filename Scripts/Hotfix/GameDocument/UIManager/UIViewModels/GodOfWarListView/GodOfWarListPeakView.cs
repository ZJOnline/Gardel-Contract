using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;

namespace ETHotfix
{
    //¶Ô¾ö°ñ
    [UIViewModel("GodOfWarListPeakView", EnumUIType.Window)]
    public partial class GodOfWarListPeakView : UIViewModelBase
    {
        private GodOfWarListManager manager;
        private IList<CrossArenaRankItem> ranks;
        private GodOfWarListManager.WorshipType worshipType = GodOfWarListManager.WorshipType.Duel;
        protected override void OnAwake()
        {
            this.manager = GameDocument.Instance.GodOfWarListManager;
            this.BackBtn.onClick.Add(() => { this.Hide(); });
            this.WorshipButton_ButtonEx.onClick.Add(async () => { await this.manager.CsCrossArenaNoteWorship(CrossArenaNoteType.TopFirst); });
        }

        protected async override void OnShow()
        {
            this.ranks = await this.manager.CsCrossArenaRank(CrossArenaRankType.CartDuel);
            WorshipButton_ButtonEx.interactable = !this.manager.Worshiped.Contains((int)this.worshipType);
            LoopListScrollView_LoopListView.UpdateList<CrossArenaRankItem, GodOfWarListEntity>(this, this.ranks, (item) => { item.SetRankType(CrossArenaRankType.CartDuel); });
            this.manager.OnReset2NewDay += Reset2NewDay;
        }

        protected override void OnHide()
        {
            this.manager.OnReset2NewDay -= Reset2NewDay;
        }

        private void Reset2NewDay()
        {
            this.WorshipButton_ButtonEx.interactable = true;
        }

    }
}
