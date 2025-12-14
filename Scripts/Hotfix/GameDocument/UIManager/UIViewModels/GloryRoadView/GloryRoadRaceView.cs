using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using GameClass.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    [UIViewModel("GloryRoadRaceView", EnumUIType.Page)]
    public partial class GloryRoadRaceView : UIViewModelBase, IRevertableUI
    {
        GloryRoadManager manager;
        EnumGloryRoadSchedule currentToggleStage = EnumGloryRoadSchedule.Egrs6432;
        GloryRoad_RacePanel currentRacePanel;
        RoadRaceType roadRaceType = RoadRaceType._64;

        public enum RoadRaceType
        {
            _64 = 6,
            _8 = 3,
            _2 = 1,
            Bet
        }
        protected override void OnAwake()
        {
            BackBtn_ButtonEx.onClick.Add(Hide);
            PrepareButton_ButtonEx.onClick.Add(OnPrepare);
            manager = GameDocument.Instance.GloryRoadManager;
            _2Toggle_CommToggle.ChoesAction += On2Toggle;
            _8Toggle_CommToggle.ChoesAction += On8Toggle;
            _64Toggle_CommToggle.ChoesAction += On64Toggle;
            _betToggle_CommToggle.ChoesAction += OnBetToggle;
            leftBtn_ButtonEx.onClick.Add(OnLeft);
            rightBtn_ButtonEx.onClick.Add(OnRight);
            leftGourpBtn_ButtonEx.onClick.Add(OnLeft);
            rightGourpBtn_ButtonEx.onClick.Add(OnRight);
            betRecordBtn_ButtonEx.onClick.Add(OnBetRecord);
            currentRacePanel = GloryRoad_RacePanel64;
        }

        private void OnBetRecord()
        {
            GameDocument.Instance.UIManager.ShowUI<GloryRoadQuizRecordView>();
        }

        private void OnRight()
        {
            currentRacePanel?.ChangeIndex(1);
            UpdateGroupTip();
        }

        private void OnLeft()
        {
            currentRacePanel?.ChangeIndex(-1);
            UpdateGroupTip();
        }

        private void OnBetToggle(object arg1, bool arg2)
        {
            if (arg2)
            {
                roadRaceType = RoadRaceType.Bet;
                currentRacePanel = null;
                UpdateNodeView();
            }
        }

        private void On64Toggle(object arg1, bool arg2)
        {
            if (arg2)
            {
                roadRaceType = RoadRaceType._64;
                currentRacePanel = GloryRoad_RacePanel64;
                UpdateNodeView();
            }
        }

        private void On8Toggle(object arg1, bool arg2)
        {
            if (arg2)
            {
                roadRaceType = RoadRaceType._8;
                currentRacePanel = GloryRoad_RacePanel8;
                UpdateNodeView();
            }
        }

        private void On2Toggle(object arg1, bool arg2)
        {
            if (arg2)
            {
                roadRaceType = RoadRaceType._2;
                currentRacePanel = GloryRoad_RacePanel2;
                UpdateNodeView();
            }
        }

        void UpdateNodeView()
        {
            leftBtn_ButtonEx.gameObject.SetActive(false);
            rightBtn_ButtonEx.gameObject.SetActive(false);
            GroupTip.gameObject.SetActive(false);
            switch (roadRaceType)
            {
                case RoadRaceType._64:
                    GloryRoad_RacePanel64.Show();
                    GloryRoad_RacePanel8.Hide();
                    GloryRoad_RacePanel2.Hide();
                    Bet.gameObject.SetActive(false);


                    leftBtn_ButtonEx.gameObject.SetActive(true);
                    rightBtn_ButtonEx.gameObject.SetActive(true);
                    GroupTip.gameObject.SetActive(true);
                    UpdateGroupTip();
                    roadRaceNode.gameObject.SetActive(true);
                    break;
                case RoadRaceType._8:
                    GloryRoad_RacePanel64.Hide();
                    GloryRoad_RacePanel2.Hide();
                    Bet.gameObject.SetActive(false);
                    GloryRoad_RacePanel8.Show();

                    roadRaceNode.gameObject.SetActive(true);
                    break;
                case RoadRaceType._2:
                    GloryRoad_RacePanel64.Hide();
                    GloryRoad_RacePanel8.Hide();
                    Bet.gameObject.SetActive(false);
                    GloryRoad_RacePanel2.Show();

                    roadRaceNode.gameObject.SetActive(true);
                    break;
                case RoadRaceType.Bet:
                    GloryRoad_RacePanel64.Hide();
                    GloryRoad_RacePanel8.Hide();
                    GloryRoad_RacePanel2.Hide();
                    Bet.gameObject.SetActive(true);

                    roadRaceNode.gameObject.SetActive(false);
                    break;
            }
            groupNode.gameObject.SetActive(CurrentHasGroup());
        }
        public bool CurrentHasGroup()
        {
            if (currentRacePanel == null)
                return false;
            return currentRacePanel.HasGroup;
        }
        void UpdateGroupTip()
        {
            if (CurrentHasGroup())
            {
                if (GloryRoad_RacePanel64.ArrayIndex == GloryRoad_RacePanel64.SelfIndex)
                {
                    GroupTip.text = string.Format(GameDocument.Instance.StrLib[9218], GloryRoad_RacePanel64.ArrayIndex + 1) + GameDocument.Instance.StrLib[9219];

                }
                else
                {
                    GroupTip.text = string.Format(GameDocument.Instance.StrLib[9218], GloryRoad_RacePanel64.ArrayIndex + 1);
                }
                int index = GloryRoad_RacePanel64.ArrayIndex;
                var leftIndex = GloryRoad_RacePanel64.GetIndex(index - 1);
                var rightIndex = GloryRoad_RacePanel64.GetIndex(index + 1);
                if (GloryRoad_RacePanel64.SelfIndex == leftIndex)
                {
                    leftTip.text = string.Format(GameDocument.Instance.StrLib[9218], leftIndex + 1) + GameDocument.Instance.StrLib[9219];
                }
                else
                {
                    leftTip.text = string.Format(GameDocument.Instance.StrLib[9218], leftIndex + 1);
                }
                if (GloryRoad_RacePanel64.SelfIndex == rightIndex)
                {
                    rightTip.text = string.Format(GameDocument.Instance.StrLib[9218], rightIndex + 1) + GameDocument.Instance.StrLib[9219];
                }
                else
                {
                    rightTip.text = string.Format(GameDocument.Instance.StrLib[9218], rightIndex + 1);
                }
            }
        }
        private void OnPrepare()
        {
            GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteGloryRoad, TeamTypeEnum.TteGloryRoad); ;
        }
        private void Manager_GloryRoadBattleRefresh(List<int> obj)
        {
            currentRacePanel?.UpdateView(obj);
        }
        public const string colorFormat = "#42ff46";
        void SetView()
        {
            var currentStage = manager.CurrentSchedule.Stage;//当前阶段
            EnumScheduleGroup group = manager.GetGroup((int)currentStage);
            if (manager.CurrentSchedule.Stage == EnumGloryRoadSchedule.EgrsNull)
            { //整个赛程都没开始
                if (manager.CurrentSchedule.StartTime > CommonTools.CurrentTimestamp)
                {
                    CurrentSchedule.text = GameDocument.Instance.StrLib[9203];
                }
                else
                {
                    CurrentSchedule.text = GameDocument.Instance.StrLib[9230];
                }
                Time_CountDownPlayerCtrl.gameObject.SetActive(false);
            }
            else
            {
                Time_CountDownPlayerCtrl.gameObject.SetActive(true);
                var config = manager.GetGloryRoadStageConfig((int)manager.CurrentSchedule.Stage);
                CurrentSchedule.text = GameDocument.Instance.StrLib[config.name];
                switch (manager.CurrentSchedule.State)
                {
                    case ScheduleState.NotStarted:
                        Time_CountDownPlayerCtrl.SetEndTime(manager.CurrentSchedule.StartTime, (s) =>
                        {
                            return string.Format(GameDocument.Instance.StrLib[9216], TimeSpan.FromMilliseconds(s).ToAutoDayOrHMS().SetColorByForamt(colorFormat));
                        });
                        break;
                    case ScheduleState.Doing:
                        Time_CountDownPlayerCtrl.SetEndTime(manager.CurrentSchedule.StartTime, (s) =>
                        {
                            return string.Format(GameDocument.Instance.StrLib[9217], TimeSpan.FromMilliseconds(s).ToAutoDayOrHMS().SetColorByForamt(colorFormat));
                        });
                        break;
                    case ScheduleState.End:
                        break;
                }
                _2effect.gameObject.SetActive(false);
                _8effect.gameObject.SetActive(false);
                _64effect.gameObject.SetActive(false);
                switch (group)
                {
                    case EnumScheduleGroup.Egrs21:
                        _2effect.gameObject.SetActive(true);
                        break;
                    case EnumScheduleGroup.Egrs84:
                        _8effect.gameObject.SetActive(true);
                        break;
                    case EnumScheduleGroup.Egrs6432:
                        _64effect.gameObject.SetActive(true);
                        break;
                }
            }
            UpdateNodeView();
        }

        protected override void OnShow()
        {
            manager.GloryRoadBattleRefresh += Manager_GloryRoadBattleRefresh;
            manager.RefreshBattleScheduleAction += Manager_RefreshBattleScheduleAction;
            manager.ClaimGloryRoadBattleTreeAction += Manager_ClaimGloryRoadBattleTreeAction;
            manager.ReqClaimGloryRoadBattleTree();
            SetView();
            if (manager.CurrentSchedule.Stage != EnumGloryRoadSchedule.EgrsNull)//设置默认分页
            {
                EnumScheduleGroup group = manager.GetGroup((int)manager.CurrentSchedule.Stage);
                SetToggle((RoadRaceType)group);
            }
        }

        protected override void OnHide()
        {
            manager.GloryRoadBattleRefresh -= Manager_GloryRoadBattleRefresh;
            manager.RefreshBattleScheduleAction -= Manager_RefreshBattleScheduleAction;
            manager.ClaimGloryRoadBattleTreeAction -= Manager_ClaimGloryRoadBattleTreeAction;
        }
        private void Manager_RefreshBattleScheduleAction()
        {
            SetView();
        }


        private void Manager_ClaimGloryRoadBattleTreeAction()
        {
            SetView();
        }
        public void SetToggle(RoadRaceType roadRaceType)
        {
            switch (roadRaceType)
            {
                case RoadRaceType._64:
                    _64Toggle_CommToggle.ChoesIt();
                    break;
                case RoadRaceType._8:
                    _8Toggle_CommToggle.ChoesIt();
                    break;
                case RoadRaceType._2:
                    _2Toggle_CommToggle.ChoesIt();
                    break;
                case RoadRaceType.Bet:
                    _betToggle_CommToggle.ChoesIt();
                    break;
            }
        }

        public void RevertUI()
        {
            manager.ReqClaimGloryRoadBattleTree();
            SetView();
        }
    }
}