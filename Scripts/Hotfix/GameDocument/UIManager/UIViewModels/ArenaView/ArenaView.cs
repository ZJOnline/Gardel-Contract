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

namespace ETHotfix
{

    [UIViewModel("ArenaView", EnumUIType.Window)]
    public partial class ArenaView : UIViewModelBase
    {
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_Arena;
        ArenaManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.ArenaManager;
            BackBtn_ButtonEx.onClick.Add(Hide);
            foreach (var it in LeagueMatchs_LeagueMatchItem)
            {
                it.ClickAction += OnClick;
            }
        }
        protected override void OnWillShow()
        {
        }
        private void OnClick()
        {
            manager.ReqRankingInfo(() =>
            {
                Hide();
                GameDocument.Instance.UIManager.ShowUI<ArenaLeagueMatchView>().InitArena();
            });
        }

        protected override void OnShow()
        {
            //GameDocument.Instance.ArenaManager.RequestClaimArenaInfo();
        }
    }
}