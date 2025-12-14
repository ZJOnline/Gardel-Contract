using ETHotfix.GameManager;
using Excel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using DG.Tweening;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System;
using ETHotfix.Proto;
using System.Linq;
using GameClass.UI;

namespace ETHotfix
{
    [UIViewModel("TheCourageTrialView", EnumUIType.Page)]
    public partial class TheCourageTrialView : UIViewModelBase, IUIUpdator, IRevertableUI
    {
        CourageTrialManager manager;
        /// <summary>
        /// 当前进度
        /// </summary>
        int process
        {
            get
            {
                if (manager.ChallengeProgress == null)
                {
                    return 0;
                }
                return manager.ChallengeProgress.Progress;
            }
        }
        public List<CourageTrialPoint> points;
        private Dictionary<Vector2, RectTransform> lines;
        private float sizeDuration = 0.3f;
        private float delay = 0.5f;
        /// <summary>
        /// 宝箱item
        /// </summary>
        Dictionary<int, CourageTrialTreasureChestItem> ChestItemDic = new Dictionary<int, CourageTrialTreasureChestItem>();
        List<Transform> pointPoss = new List<Transform>();
        protected override void OnAwake()
        {
            points = new List<CourageTrialPoint>();
            lines = new Dictionary<Vector2, RectTransform>();
            manager = GameDocument.Instance.CourageTrialManager;
            back_ButtonEx.onClick.Add(Hide);
            shopBtn_ButtonEx.onClick.Add(() =>
            {
                ShopView.ShowShopByID(ShopTypeEnum.SteCourageTrial);
            });
            rebornBtn_ButtonEx.onClick.Add(() =>
            {
                manager.TryRequestBraveChallengeReborn();
            });
            teamBtn_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteBreaveChallenge, TeamTypeEnum.TteCourageTrial);
            });
            foreach (Transform item in pointsParent.transform)
            {
                pointPoss.Add(item);
            }
            LayoutPoint();

            resetBtn_ButtonEx.onClick.Add(OnClilckReset);
        }
        DateTime currentRefreshTime;
        float time = 0.09f;
        float nowTime;
        int level;

        protected override void OnShow()
        {
            OnInit();
            manager.RebornAction += Manager_RebornAction;
            manager.InitActin += Rest;
            manager.BraveChallengeCompleteAction += Manager_BraveChallengeCompleteAction;
            manager.ResetToNewDayAction += Manager_ResetToNewDayAction;
            manager.UpdateAction += Manager_UpdateAction;
            manager.ResetByItemAction += Manager_ResetByItemAction;
            Rest();
            if (manager.IsShowBraveComplete)
            {
                GameDocument.Instance.UIManager.ShowUI<CourageClearanceView>();

            }
            if (manager.IsFirstFail)
            {
                manager.TryRequestBraveChallengeReborn();
                manager.IsFirstFail = false;
            }
            if (manager.needDrawLine)
            {
                PlayNextEffct(1f);
            }
        }
        protected override void OnHide()
        {
            manager.RebornAction -= Manager_RebornAction;
            manager.InitActin -= Rest;
            manager.BraveChallengeCompleteAction -= Manager_BraveChallengeCompleteAction;
            manager.ResetToNewDayAction -= Manager_ResetToNewDayAction;
            manager.UpdateAction -= Manager_UpdateAction;
            manager.ResetByItemAction -= Manager_ResetByItemAction;

        }


        private void Manager_UpdateAction()
        {
            RefreshView();
        }

        private void OnInit()
        {
            if (manager.NeedShowRestMessage)//重置提示
            {
                ResetToNewDay();
            }
            else if (manager.ChallengeProgress.NewGame)
            {   //因策划需求第一次打开秘境，不需要打开编队界面
                //UseBestTeam();
            }
        }

        private void Manager_ResetToNewDayAction()
        {
            ResetToNewDay();
        }

        private void Manager_ResetByItemAction()
        {
            RefreshView();
        }

        public void UseBestTeam()
        {
            var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
            view.SetEnterType(BattleSubTypeEnum.BsteBreaveChallenge, TeamTypeEnum.TteCourageTrial);
            view.UseMainLineBestTeam();
            manager.ChallengeProgress.NewGame = false;
        }

        /// <summary>
        /// 重置到新天
        /// </summary>
        private void ResetToNewDay()
        {
            manager.ResetNeedShowRestMessage();
            //因策划需求第一次打开秘境，不需要打开编队界面
            //MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1075], MessageBox.MessageBoxStyleFlag.BTN_OK, (s) =>
            //{
            //    UseBestTeam();
            //});
        }
        private void Manager_BraveChallengeCompleteAction()
        {
            GameDocument.Instance.UIManager.ShowUI<CourageClearanceView>();
        }

        void Rest()
        {
            string difficultyName = string.Empty;
            currentRefreshTime = CommonTools.NextRefreshTime;
            difficultText.text = difficultyName;
            RefreshView();
        }
        private void RefreshRebornTip()
        {
            int number = GameDocument.Instance.PlayerManager.VipAddition.bravechallengereborntimes - manager.ChallengeProgress.TodayRebornTimes;
            rebornTip_LocalizationText.text = string.Format(GameDocument.Instance.StrLib[1297], number.ColorByCon(number > 0), GameDocument.Instance.PlayerManager.VipAddition.bravechallengereborntimes);
        }

        private void Manager_RebornAction()
        {
            PlayRebornEffect();
            RefreshRebornTip();

        }

        private void Manager_BraveChallengeFinishedAction()
        {
            SetReadyFightView(manager.ChallengeProgress.Progress + 1);
        }

        public void OnUpdate()
        {
            if (Time.realtimeSinceStartup - nowTime > time)
            {
                timeText.text = string.Format(GameDocument.Instance.StrLib[4403], (currentRefreshTime - CommonTools.ServerTime).ToStr().SetColorByForamt("#07e311"));
                nowTime = Time.realtimeSinceStartup;
            }
        }

        void LayoutPoint()
        {
            int i = 1;
            foreach (BraveChallengePoint cfg in manager.ChallengeReward)
            {
                if (cfg.pointtype == 1)
                {
                    var point = CreateChildController<CourageTrialPoint>("CourageTrialPoint", pointPoss[i - 1]);
                    point.Init(i);
                    point.ChoesAction += OnChoesDiffculty;
                    points.Add(point);
                }
                else
                {
                    //宝箱
                    var point = CreateChildController<CourageTrialTreasureChestItem>("CourageTrialTreasureChestItem", pointPoss[i - 1]);
                    point.ShowAwardAction += Point_ShowAwardAction;
                    ChestItemDic.Add(cfg.id, point);
                }
                i++;
            }

        }

        private void Point_ShowAwardAction(BravePoint obj)
        {
            CommGetView.Invoke(obj.Rewards.ToList()).HideAction = () =>
            {
                RefreshView();
                PlayNextEffct(0.5f);
            };

        }

        private void OnChoesDiffculty(int index)
        {
            if (manager.ChallengeProgress.Progress == index - 1)
            {
                SetReadyFightView(manager.ChallengeProgress.Progress + 1);
            }
        }

        public void SetReadyFightView(int progress)
        {
            var battleType = BattleSubTypeEnum.BsteBreaveChallenge;
            List<FightControlEnemyItemInfo> enemys = new List<FightControlEnemyItemInfo>();
            List<RewardView> rewardViews = new List<RewardView>();
            BravePoint point = manager.ChallengeProgress.Point[progress - 1];

            if (point.Rewards != null && point.Rewards.count > 0)
            {
                foreach (var item in point.Rewards)
                {
                    RewardView rewardView = new RewardView(item);
                    rewardViews.Add(rewardView);
                }
            }
            GameDocument.Instance.UIManager.ShowUI<ReadyFightNewView>().SetServerData(battleType, point.EnemyPets.ToList(), rewardViews, point.BossPetId, progress.ToString());
        }
        public void RefreshView()
        {
            RefreshRebornTip();
            int i = 0;
            foreach (BraveChallengePoint cfg in manager.ChallengeReward)
            {
                if (cfg.pointtype != 1) continue;
                var point = points[i];
                PointState pointState = PointState.NotPass;
                if (process < cfg.id - 1)
                {
                    pointState = PointState.NotPass;
                }
                else if (cfg.id - 1 == process)
                {
                    pointState = PointState.WillChallenge;
                }
                else
                {
                    pointState = PointState.Passed;
                }
                point.SetSate(pointState);
                i++;
            }
            if (process == 0)
            {
                points[0].SetSate(PointState.WillChallenge);
            }
            foreach (var it in manager.ChallengeProgress.Point)
            {
                if (ChestItemDic.ContainsKey(it.PointId))
                {
                    var item = ChestItemDic[it.PointId];
                    item.Init(it);
                }
            }
        }
        public void PlayNextEffct(float time)
        {
            manager.needDrawLine = false;
            var item = points.FirstOrDefault(s => s.State == PointState.WillChallenge);
            item?.PlayNextEffect(time);
        }
        float rebornEffectTime = 0;
        /// <summary>
        /// 播放恢复特效
        /// </summary>
        public async void PlayRebornEffect()
        {
            await rebornEffectTime;
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[1248]);
        }

        public void RevertUI()
        {
            RefreshView();
        }


        private void OnClilckReset()
        {
            MessageBox.Invoke(GameDocument.Instance.StrLib[333], String.Format(GameDocument.Instance.StrLib[4401], GameDocument.Instance.StrLib[201098]), MessageBox.MessageBoxStyleFlag.BTN_OK, new RewardView(GameDocument.Instance.GameConfig.bravechallengereset), (flag) =>
                 {
                     if (flag == MessageBox.MessageBoxStyleFlag.BTN_OK)
                     {
                         _ = manager.RequestBraveChallengeReset();
                     }
                 });

        }
    }
}