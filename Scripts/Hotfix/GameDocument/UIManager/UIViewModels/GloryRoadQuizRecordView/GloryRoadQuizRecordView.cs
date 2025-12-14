using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using GPCommon;
using System;

namespace ETHotfix
{
    [UIViewModel("GloryRoadQuizRecordView", EnumUIType.Window)]
    public partial class GloryRoadQuizRecordView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            EventManager.Dispatch(HotfixEventId.OnLookGloryRoadRecord);
            UPDateUI();

            EventManager.Regist(HotfixEventId.OnGloryRoadBettingRecordReceived, OnReceivedNewRecord);
        }
        protected override void OnHide()
        {
            EventManager.UnRegist(HotfixEventId.OnGloryRoadBettingRecordReceived, OnReceivedNewRecord);
        }

        private void UPDateUI()
        {
            var records = GameDocument.Instance.GloryRoadManager.BettingManul.BettingRecordList;
            if (records.Count == 0)
            {
                NoItemTip.gameObject.SetActiveEx(true);
                ScrollRoot.gameObject.SetActiveEx(false);
            }
            else
            {
                NoItemTip.gameObject.SetActiveEx(false);
                ScrollRoot.gameObject.SetActiveEx(true);

                RankList_LoopListView.UpdateList<GloryBettingManul.BettingRecord, QuizRewardItem>(this, records);
            }
        }

        private void OnReceivedNewRecord(object obj)
        {
            UPDateUI();
        }
    }
}
