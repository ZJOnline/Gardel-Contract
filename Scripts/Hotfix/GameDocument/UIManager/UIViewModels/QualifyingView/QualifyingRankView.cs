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
    [UIViewModel("QualifyingRankView", EnumUIType.Window)]
    public partial class QualifyingRankView : UIViewModelBase
    {
        QualifyingManager mgr;
        private EnumRankingType enumRankingType = EnumRankingType.ErtMatchArenaLocal;
        protected override void OnAwake()
        {
            //Mask.EnableRaycast = false;
            //Mask.Visible = false;
            mgr = GameDocument.Instance.QualifyingManager;
            Btn_Close.onClick.Add(Hide);
        }
        
        protected override void OnShow()
        {
            // UpdateView();
        }
        
        protected override void OnHide()
        {
        }

        public void SetRankType(EnumRankingType eType)
        {
            enumRankingType = eType;
            UpdateView();
        }
        public void UpdateView()
        {
            mgr.GetAndReqRankingList(enumRankingType,(msg) =>
            {
                RankList_LoopListView.UpdateList<PlayerRankingInfo, QualifyingRankView_RankItem>(this, msg.RankingInfo.ToList());
                // RankList_LoopListView.MovePanelToItemIndex(0, 0);
            });
        
        }


    }
}