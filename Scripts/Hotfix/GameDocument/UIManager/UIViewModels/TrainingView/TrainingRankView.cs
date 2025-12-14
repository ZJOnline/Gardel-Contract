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
    [UIViewModel("TrainingRankView", EnumUIType.Window)]
    public partial class TrainingRankView : UIViewModelBase
    {
        private TrainingManager mgr;

        private int curMapId;

        protected override void OnAwake()
        {
            mgr = GameDocument.Instance.TrainingManager;
            Btn_Close.onClick.Add(Hide);
            ButtonAward_ButtonEx.onClick.Add(OnAward);
        }

        protected override void OnShow()
        {
            mgr.action_UPdateRankRewardRedPoint += OnUpdateRankRewardRedPoint;
            OnUpdateRankRewardRedPoint();
        }

        public void SetData(int mapid)
        {
            curMapId = mapid;
            var cfg = mgr.GetMapCfg(mapid);
            if (cfg == null)
            {
                return;
            }

            //NeedText.text = string.Format(GameDocument.Instance.StrLib[9410], cfg.star);
            mgr.ReqTrainRank(mapid, request =>
            {
                if (request.SelfRank <= 0)
                {
                    SelfRankValue_Text.text = GameDocument.Instance.StrLib[9206];
                }
                else
                {
                    SelfRankValue_Text.text = request.SelfRank.ToString();
                }
                RankList_LoopListView.UpdateList<TrainRankInfo, TrainingRankViewItem>(this, request.Infos.ToList(), (item) =>
                {
                    item.SetRewards(mapid);
                });
                RankList_LoopListView.MovePanelToItemIndex(0, 0);
            });
        }

        private async void OnAward()
        {
            var b = await mgr.Send_CS_TrainUpdateTask(curMapId);
            if (b)
            {
                GameDocument.Instance.UIManager.ShowUI<TrainingRankRewardView>();
            }
        }

        protected override void OnHide()
        {
            mgr.action_UPdateRankRewardRedPoint -= OnUpdateRankRewardRedPoint;
        }

        private void OnUpdateRankRewardRedPoint()
        {
            RedPoint.gameObject.SetActive(mgr.ShowRedPoint);
        }
    }
}