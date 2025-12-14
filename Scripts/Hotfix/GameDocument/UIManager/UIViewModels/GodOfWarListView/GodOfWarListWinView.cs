using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Excel;
using GameClass.UI;

namespace ETHotfix
{
    //Á¬Ê¤°ñ
    [UIViewModel("GodOfWarListWinView", EnumUIType.Window)]
    public partial class GodOfWarListWinView : UIViewModelBase
    {
        private GodOfWarListManager manager;
        private IList<CrossArenaRankItem> ranks;
        private GodOfWarListManager.WorshipType worshipType = GodOfWarListManager.WorshipType.Win;
        private Color chooseTextColor = new Color(1f, 0.6862f, 0.6705f, 1f);
        private Color notChooseTextColor = new Color(0.6470f, 0.4705f, 0.2666f, 1f);
        protected override void OnAwake()
        {
            this.manager = GameDocument.Instance.GodOfWarListManager;
            this.BackBtn.onClick.Add(() => { this.Hide(); });
            this.WorshipButton_ButtonEx.onClick.Add(async () => { await this.manager.CsCrossArenaNoteWorship(CrossArenaNoteType.ContWin); });
            this.Toggle1.onValueChanged.AddListener(isOn => { this.RequestInfos(1, isOn, this.Toggle1); });
            this.Toggle2.onValueChanged.AddListener(isOn => { this.RequestInfos(2, isOn, this.Toggle2); });
            this.Toggle3.onValueChanged.AddListener(isOn => { this.RequestInfos(3, isOn, this.Toggle3); });
            this.Toggle4.onValueChanged.AddListener(isOn => { this.RequestInfos(4, isOn, this.Toggle4); });
            this.Toggle5.onValueChanged.AddListener(isOn => { this.RequestInfos(5, isOn, this.Toggle5); });
        }

        protected override void OnShow()
        {
            //this.ranks = await this.manager.CsCrossArenaRank(CrossArenaRankType.CartSerialWin);
            //WorshipButton_ButtonEx.interactable = !this.manager.Worshiped.Contains((int)this.worshipType);
            //LoopListScrollView_LoopListView.UpdateList<CrossArenaRankItem, GodOfWarListEntity>(this, this.ranks, (item) => { item.SetRankType(CrossArenaRankType.CartSerialWin); });
            this.Toggle1.isOn = true;
            this.RequestInfos(1, true, this.Toggle1);
            this.manager.OnReset2NewDay += Reset2NewDay;
        }

        private async void RequestInfos(int arenaId, bool isOn, Toggle toggle)
        {
            LocalizationText text = toggle.GetComponentInChildren<LocalizationText>();
            if (text != null)
            {
                text.color = isOn ? this.chooseTextColor : this.notChooseTextColor;
            }

            if (isOn)
            {
                this.ranks = await this.manager.CsCrossArenaRank(CrossArenaRankType.CartSerialWin, arenaId);
                WorshipButton_ButtonEx.interactable = !this.manager.Worshiped.Contains((int)this.worshipType);
                LoopListScrollView_LoopListView.UpdateList<CrossArenaRankItem, GodOfWarListEntity>(this, this.ranks, (item) => { item.SetRankType(CrossArenaRankType.CartSerialWin); });
            }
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
