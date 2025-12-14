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
    [UIViewModel("GloryRoadView", EnumUIType.Page)]
    public partial class GloryRoadView : UIViewModelBase/*, IUIUpdator*/, IRevertableUI
    {
        GloryRoadManager manager;
        List<PlayerRankingInfo> rankInfoList = new List<PlayerRankingInfo>();
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.GloryRoadManager;
            BackBtn_ButtonEx.onClick.Add(Hide);
            GloryWallBtn_ButtonEx.onClick.Add(OnGloryWall);
            PrepareButton_ButtonEx.onClick.Add(OnPrepare);
            EnterBtn_ButtonEx.onClick.Add(OnEnter);
        }

        protected override void OnShow()
        {
            manager.UpdateRanking += Manager_UpdateRanking;
            manager.RefreshBattleScheduleAction += Manager_RefreshBattleScheduleAction;
            SetView();
        }

        protected override void OnHide()
        {
            manager.UpdateRanking -= Manager_UpdateRanking;
            manager.RefreshBattleScheduleAction -= Manager_RefreshBattleScheduleAction;
        }

        private void Manager_RefreshBattleScheduleAction()
        {
            SetView();
        }

        private void OnPrepare()
        {
            GameDocument.Instance.UIManager.ShowUI<PrepareWar>().SetEnterType(BattleSubTypeEnum.BsteGloryRoad, TeamTypeEnum.TteGloryRoad); ;
        }

        private void OnEnter()
        {
            GameDocument.Instance.UIManager.ShowUI<GloryRoadRaceView>();
        }

        private void OnGloryWall()
        {
            UniversalRankView.Invoke(EnumRankingType.ErtGloryRoad);
        }
        private void Manager_UpdateRanking()
        {
            LastRank.text = manager.RankingInfo.PlayerRanking > 0 ? manager.RankingInfo.PlayerRanking.ToString() : GameDocument.Instance.StrLib[9206];
            rankInfoList.Clear();
            for (int i = 0; i < GloryRankItems.Count; i++)
            {
                if (manager.RankingInfo.RankingInfo.count > i)
                {
                    rankInfoList.Add(manager.RankingInfo.RankingInfo[i]);
                }
                else
                {
                    rankInfoList.Add(null);
                }
                GloryRankItems[i].PoolSetData(rankInfoList[i]);
            }
        }
        public void SetView()
        {
            manager.ReqGetRank();
            if (manager.NextOpenTime > CommonTools.CurrentTimestamp || manager.CurrentSchedule.Stage == EnumGloryRoadSchedule.EgrsNull)
            { //还未开始
                CurrentSchedule.text = GameDocument.Instance.StrLib[9203];
                StartTimeNode_CountDownPlayerCtrl.Show();
                DoingNode.gameObject.SetActive(false);
                StartTimeNode_CountDownPlayerCtrl.SetEndTime(manager.NextOpenTime);
            }
            else
            {
                var config = manager.GetGloryRoadStageConfig((int)manager.CurrentSchedule.Stage);
                CurrentSchedule.text = GameDocument.Instance.StrLib[config.name];
                StartTimeNode_CountDownPlayerCtrl.Hide();

                DoingNode.gameObject.SetActive(true);
            }
            MaxRank.text = manager.TopRank > 0 ? manager.TopRank.ToString() : GameDocument.Instance.StrLib[9207];

            {
                int titleId = GameDocument.Instance.ArenaManager.SelfLeague;
                var config = GameDocument.Instance.PlayerManager.TitleSytemConfig["id"][titleId];
                AbilityRank.text = manager.LocalAreanaRank > 0 ? string.Format(GameDocument.Instance.StrLib[9210], (GameDocument.Instance.StrLib[config.name] + manager.LocalAreanaRank.ToString())) : GameDocument.Instance.StrLib[9206];
            }

        }
        public static void ShowView()
        {
            GameDocument.Instance.UIManager.ShowUI<GloryRoadView>();
            if (GameDocument.Instance.PrepareWarManager.AllTeams[TeamNumEnum.TneGloryRoad1].PetMap.FirstOrDefault(s => s != null && s.PetIdx != null) == null)//编队是否有宠物
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[9239], MessageBox.MessageBoxStyleFlag.BTN_OK, (it) =>
            {//是否使用主线编队

                var view = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                view.SetEnterType(BattleSubTypeEnum.BsteGloryRoad, TeamTypeEnum.TteGloryRoad);
                view.UseMainLineBestTeam();
            });
            }
        }

        public void RevertUI()
        {
            SetView();
        }

        //public void OnUpdate()
        //{
        //    if (Input.GetKeyDown(KeyCode.A))
        //    {
        //        manager.Restart();
        //    }
        //}

    }
}