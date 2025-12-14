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
    [UIViewModel("RuneWelfareView", EnumUIType.Window)]
    public partial class RuneWelfareView : UIViewModelBase
    {
        RuneTreasureManager manager;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.RuneTreasureManager;
            Btn_Close.onClick.Add(Hide);
        }
        private void Manager_DailyMissionUpdate()
        {
            UpdateMisison();
        }
        protected override void OnShow()
        {
            manager.DailyMissionUpdate += Manager_DailyMissionUpdate;
            UpdateMisison();
        }
        protected override void OnHide()
        {
            manager.DailyMissionUpdate -= Manager_DailyMissionUpdate;
        }
        public void UpdateMisison()
        {
            var orderList = manager.Activity.RuneTreasureMissions.OrderBy(s => GetWeight(s.State) + s.MissionId).ToList();
            scrollView_LoopListView.UpdateList<RuneTreasureMission, RuneMissionItem>(this, orderList, (s) => s.GoAction = Hide);
        }
        private int GetWeight(MissionStatusEnum Status)
        {
            switch (Status)
            {
                case Proto.MissionStatusEnum.MseUnFinished:
                    return 9000;
                case Proto.MissionStatusEnum.MseFinished:
                    return 8000;
                case Proto.MissionStatusEnum.MseFinishedAndClaim:
                    return 10000;
            }
            return 0;
        }
    }
}