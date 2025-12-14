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
    [UIViewModel("ArenaChallengeView", EnumUIType.Window)]
    public partial class ArenaChallengeView : UIViewModelBase
    {
        ArenaManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.ArenaManager;
            BackBtn.onClick.Add(Hide);
            Btn_Refresh_ButtonEx.onClick.Add(OnReqRefrsh);
        }

        private void OnReqRefrsh()
        {
            manager.RequestRefreshOpponent();
        }

        protected override void OnShow()
        {
            OnUpdateInfo();
            manager.RefreshArenaAction += OnUpdateInfo;
            manager.RefreshOpponentAction += OnUpdateInfo;
        }
        protected override void OnHide()
        {
            manager.RefreshArenaAction -= OnUpdateInfo;
            manager.RefreshOpponentAction -= OnUpdateInfo;
        }

        private void SetTip()
        {
            ArenaDan arenaDan = manager.GetArenaDan(manager.dan);
            int max = arenaDan.upgradedirectcount;
            //连续击败{0}次带直升标记的玩家可获得直升机会（{1}）
            Tip.gameObject.SetActive(arenaDan.needsettledan);
            Tip.text = string.Format(GameDocument.Instance.StrLib[1293], max.ToString().SetColor(Color.green), (manager.directUpKillCount).TargetColorBySelfCon(max) + "/" + max);
        }
        public List<ArenaOpponent> OpponnentInfos = new List<ArenaOpponent>();
        private void OnUpdateInfo()
        {
            SetTip();
            ArenaOpponent DerectUp = null;
            OpponnentInfos.Clear();
            List<ArenaOpponent> list = manager.OpponnentInfos.OrderByDescending((it) => it.SimpleInfo.Score).ToList();
            foreach (var it in list)
            {
                if (it.DerectUp)
                {
                    DerectUp = it;
                    continue;
                }
                OpponnentInfos.Add(it);
            }
            if (DerectUp != null)
                OpponnentInfos.Insert(0, DerectUp);
            LoopList_LoopListView.UpdateList<ArenaOpponent, ArenaInfoItem>(this, OpponnentInfos);
        }
    }
}