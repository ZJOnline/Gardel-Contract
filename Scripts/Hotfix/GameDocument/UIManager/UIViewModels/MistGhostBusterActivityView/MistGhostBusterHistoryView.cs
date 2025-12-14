using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using ETHotfix.GameManager.MistRule;
using System;

namespace ETHotfix
{
    [UIViewModel("MistGhostBusterHistoryView", EnumUIType.Window)]
    public partial class MistGhostBusterHistoryView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(()=> { Hide(); });
        }

        protected override void OnShow()
        {

            RankList_LoopListView.UpdateList<GhostBusterHistoryRecord, MistGhostBusterHistoryItem>(this, GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.GhostBusterHistoryRecords,(item)=> 
            {
                item.SetBg(GameDocument.Instance.MistBattleManager.RuleLoader.GhostBusterRule.GhostBusterHistoryRecords.IndexOf(item.info));
            });
        }
    }
}
