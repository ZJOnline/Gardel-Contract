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
    /// <summary>
    /// 联赛item
    /// </summary>
    public partial class LeagueMatchItem : UIControllerBase
    {
        
        /// <summary>
        /// 联赛等级
        /// </summary>
        [UISerializable]
        public int leagueId;
        [UIFieldInit("Tip")]
        private Text Tip;
        [UIFieldInit("LockTip")]
        private Text LockTip;
        [UIFieldInit("SegmentEnd")]
        private Text SegmentEnd;
        [UIFieldInit("SegmentStart")]
        private Text SegmentStart;
        [UIFieldInit("Lock")]
        private GameObject Lock;
        [UIFieldInit("Button")]
        private ButtonEx Button;
        [UIFieldInit("Promotion")]
        private GameObject Promotion;
        [UIFieldInit("-")]
        private GameObject Dividers;
        ArenaManager manager;
        int first;
        int last;
        public System.Action ClickAction;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.ArenaManager;
            Button.onClick.Add(OnClick);
            ArenaLeague config = manager.GetArenaLeagueConfig(leagueId);
            Tip.text = GameDocument.Instance.StrLib[config.tip];
            LockTip.text = GameDocument.Instance.StrLib[config.locktip];
            first = manager.ArenaLeagueDanDic[leagueId].First();
            last = manager.ArenaLeagueDanDic[leagueId].Last();
            SegmentStart.text = manager.GetShortDanName(first);
            SegmentEnd.text = manager.GetShortDanName(last);
            if (first == last) {
                SegmentEnd.gameObject.SetActive(false);
                Dividers.SetActive(false);
            }
            RefreshView();
        }

        private void OnClick()
        {
            ClickAction?.Invoke();
        }

        protected override void OnShow()
        {
            RefreshView();
        }
        public void RefreshView()
        {
            Promotion.SetActive(manager.SelfLeague > leagueId);
            Lock.SetActive(manager.SelfLeague < leagueId);
            Button.enabled = manager.SelfLeague == leagueId;
        }


    }
}