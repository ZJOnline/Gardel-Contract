using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETHotfix.GameManager;
using ETModel;
using System.Linq;
using ETHotfix.Proto;
using Excel;
using UnityEngine.UI;
using System;
using GameClass;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("ArenaRankListPanel", EnumUIType.Window)]
    public partial class ArenaRankListPanel : UIViewModelBase
    {
        ArenaManager manager;
        protected override void OnAwake()
        {
            //Mask.EnableRaycast = false;
            //Mask.Visible = false;
            manager = GameDocument.Instance.ArenaManager;
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            UpdateView();
        }

        protected override void OnHide()
        {
        }
        public void UpdateView()
        {
            // manager.RequestClaimArenaRanking(() =>
            // {
            //     RankList_LoopListView.UpdateList<ArenaRankingPlayerInfo, ArenaRankItem>(this, manager.rankingList);
            //     RankList_LoopListView.MovePanelToItemIndex(0, 0);
            // });

        }


    }
}