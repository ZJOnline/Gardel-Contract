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
    //»ý·Ö°ñ
    [UIViewModel("GodOfWarListPassView", EnumUIType.Window)]
    public partial class GodOfWarListPassView : UIViewModelBase
    {
        private GodOfWarListManager manager;
        private IList<CrossArenaRankItem> ranks;
        private GodOfWarListManager.WorshipType worshipType = GodOfWarListManager.WorshipType.Score;
        protected override void OnAwake()
        {
            this.manager = GameDocument.Instance.GodOfWarListManager;
            this.BackBtn.onClick.Add(() => { this.Hide(); });
            this.WorshipButton_ButtonEx.onClick.Add(async () => { await this.manager.CsCrossArenaNoteWorship(CrossArenaNoteType.InsPass); });
        }

        protected override async void OnShow()
        {
            this.ranks = await this.manager.CsCrossArenaRank(CrossArenaRankType.CartScore);
            WorshipButton_ButtonEx.interactable = !this.manager.Worshiped.Contains((int)this.worshipType);
            LoopListScrollView_LoopListView.UpdateList<CrossArenaRankItem, GodOfWarListEntity>(this, this.ranks, (item) => { item.SetRankType(CrossArenaRankType.CartScore); });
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
