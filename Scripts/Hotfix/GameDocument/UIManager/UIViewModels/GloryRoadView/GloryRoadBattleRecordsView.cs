using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("GloryRoadBattleRecordsView", EnumUIType.Window)]
    public partial class GloryRoadBattleRecordsView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
        }

        public void SetData(string playerId)
        {
            var records = GameDocument.Instance.GloryRoadManager.GetGloryBattleRecords(playerId);
            if (records.Count == 0)
            {
                NoItemTip.gameObject.SetActiveEx(true);
                ScrollRoot.gameObject.SetActiveEx(false);
            }
            else
            {
                NoItemTip.gameObject.SetActiveEx(false);
                ScrollRoot.gameObject.SetActiveEx(true);

                RankList_LoopListView.UpdateList<GloryBattleRecord, GloryRecordtem>(this, records);
            }
        }
    }
}