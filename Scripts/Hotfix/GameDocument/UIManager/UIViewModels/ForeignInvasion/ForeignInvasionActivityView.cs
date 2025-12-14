using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;

namespace ETHotfix
{
    [UIViewModel("ForeignInvasionActivityView", EnumUIType.Window)]
    public partial class ForeignInvasionActivityView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            Btn_Reward_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<ForeignInvasionRewardView>();
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.ForeignInvasionManager.OnRankInfoChange += ForeignInvasionManager_OnRankInfoChange;
            ForeignInvasionManager_OnRankInfoChange();
        }

        private async void ForeignInvasionManager_OnRankInfoChange()
        {
            chapterTitle.text = GameDocument.Instance.ForeignInvasionManager.CurStatusEnum == NewForeignInvasionStatusEnum.NfisePrepare ? GameDocument.Instance.StrLib[884] : GameDocument.Instance.StrLib[885]; 
            var rankData =await GameDocument.Instance.ForeignInvasionManager.GetRankDataList();
            RankScrollView_LoopListView.UpdateList<NewForeignInvasionPlayerRankingInfo, ForeignInvasionActivityViewRankItem>(this, rankData);
            MyHurt.text = GameDocument.Instance.ForeignInvasionManager.SelfScore.ToString();
            MyRank.text = GameDocument.Instance.ForeignInvasionManager.SelfRank!=-1 ? GameDocument.Instance.ForeignInvasionManager.SelfRank.ToString() : GameDocument.Instance.StrLib[1068];
        }

        protected override void OnHide()
        {
            GameDocument.Instance.ForeignInvasionManager.OnRankInfoChange -= ForeignInvasionManager_OnRankInfoChange;
        }
    }
}
