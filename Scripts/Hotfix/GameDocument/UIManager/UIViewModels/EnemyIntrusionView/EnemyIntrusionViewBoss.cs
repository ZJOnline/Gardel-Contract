using ETHotfix;
using SuperScrollView;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using System;
using GPCommon;

namespace ETHotfix
{
    public class EnemyIntrusionViewBoss : UIControllerBase
    {
        [UIFieldInit("RewardButton")]
        public Button RewardButton;
        [UIFieldInit("BossRawImage")]
        public RawImage BossRawImage;
        [UIFieldInit("BossRawImage")]
        public Button BossRawImageBtn;
        [UIFieldInit("MyRank")]
        public Text MyRank;
        [UIFieldInit("MyHurt")]
        public Text MyHurt;
        [UIFieldInit("RankScrollView")]
        public LoopListView RankScrollView;

        [UIFieldInit("BossLeavTime")]
        public Text BossLeavTime;

        [UIFieldInit("Slider")]
        public Slider BossLeavpr;

        [UIFieldInit("Rank")]
        public GameObject RankGo;


        [UIFieldInit("bloodText")]
        public Text bloodText;
        [UIFieldInit("back")]
        public Button back;
        [UIFieldInit("diamondCurrencyBar")]
        public CurrecyBar diamondCurrencyBar;

        [UIFieldInit("goldCurrencyBar")]
        public CurrecyBar goldCurrencyBar;

        private GPCommon.Timer _timer;
        protected override void OnAwake()
        {
            RewardButton.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<EnemyIntrusionRankRewardView>();
            });
            back.onClick.Add(() =>
            {
                var view = GameDocument.Instance.UIManager.GetUIViewModel<EnemyIntrusionView>();
                if (view != null)
                {
                    view.Hide();
                }
            });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.EnemyIntrusionManager.OnEnemyIntrusionRankUpdate += EnemyIntrusionManager_OnEnemyIntrusionRankUpdate;
            TimeInit(GameDocument.Instance.EnemyIntrusionManager.SettleTime, 3013);
            InitBoss();
            InitRank();
            diamondCurrencyBar.SetType(MoneyType.Diamond);
            goldCurrencyBar.SetType(MoneyType.Gold);
        }

        private void EnemyIntrusionManager_OnEnemyIntrusionRankUpdate()
        {
            InitRank();
        }

        public void InitBoss()
        {
            var fight = GameDocument.Instance.FightConfigManager;
            BossRawImage.gameObject.SetActive(fight != null);
            if (fight != null)
            {
                var enemys = fight.GetFightMakeEnemyForUI(GameDocument.Instance.EnemyIntrusionManager.BossId);
                foreach (var item in enemys)
                {
                    if (item.isBoss)
                    {
                        BossRawImage.ShowUIModel(item.petCfgId,item.petEvolutionLvl);
                        break;
                    }
                }
            }
        }

        private void TimeInit(DateTime date, int strIndex)
        {
            var timespan = date - CommonTools.ServerTime;
            BossLeavTime.transform.parent.gameObject.SetActive(timespan.TotalSeconds > 0);
            BossLeavpr.gameObject.SetActive(false);
            bloodText.gameObject.SetActive(false);
            if (timespan.TotalSeconds > 0)
            {
                BossLeavTime.text = string.Format(GameDocument.Instance.StrLib[strIndex], timespan.Minutes + ":" + timespan.Seconds);
                _timer.TryKill();
                _timer = GPCommon.Timer.Repeat((float)timespan.TotalSeconds, 1f, () =>
                {
                    var tempTime = date - CommonTools.ServerTime;
                    BossLeavTime.text = string.Format(GameDocument.Instance.StrLib[strIndex], tempTime.Minutes + ":" + tempTime.Seconds);
                }, () =>
                {
                    var view = GameDocument.Instance.UIManager.GetUIViewModel<EnemyIntrusionView>();
                    if (view != null)
                    {
                        view.Hide();
                    }
                });
            }
        }


        private void InitRank()
        {
            var mangaer = GameDocument.Instance.EnemyIntrusionManager;
            RankScrollView.UpdateList<RankingPlayerInfo, EnemyIntrusionViewRankItem>(this, mangaer.rankInfo.rankingPlayerInfos);
            MyRank.text = mangaer.rankInfo.RankNum != 0 ? mangaer.rankInfo.RankNum.ToString() : GameDocument.Instance.StrLib[614];
            MyHurt.text = string.Format("{0}", mangaer.rankInfo.BaseDamage + mangaer.rankInfo.AddtionDamage);
        }

        protected override void OnHide()
        {
            GameDocument.Instance.EnemyIntrusionManager.OnEnemyIntrusionRankUpdate -= EnemyIntrusionManager_OnEnemyIntrusionRankUpdate;

            _timer.TryKill();
        }

        protected override void OnDispose()
        {
            _timer.TryKill();
        }
    }

}

