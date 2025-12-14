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
using SuperScrollView;
using GPCommon;
using GameClass.UI;

namespace ETHotfix
{
    /// <summary>
    /// 新手积分
    /// </summary>
    [UIViewModel("ActivityNoviceCreditView", EnumUIType.Window)]
    public partial class ActivityNoviceCreditView : UIViewModelBase, IRevertableUI
    {

        NoviceCreditManager manager;
        private List<NoviceDayToggleItem> dayToggleItems;
        private List<IActivityMission> noviceActivityMissions = new List<IActivityMission>();
        GPCommon.Timer timer;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.NoviceCreditManager;

            ActivityDetailBtnControl_ActivityDetailBtnControl.SetDetail(GameDocument.Instance.ActivityManager.NoviceCreditDataActivity);
            if (manager.ActivityMissions != null)
                InitView();
            Btn_Close1.onClick.Add(Hide);
        }

        private void InitChoesDay()
        {
            var find = dayToggleItems.FirstOrDefault((it) => (int)it.ItemDay == currentChoesDay);
            if (find == null)
                find = dayToggleItems.Last();
            find.ChoesIt();
        }

        void InitView()
        {
            dayToggleItems = new List<NoviceDayToggleItem>();
            foreach (var activity in manager.ActivityMissions)
            {
                var item = CreateChildController<NoviceDayToggleItem>("NoviceDayToggleItem", TitleBg_ToggleGroup.transform);
                item.SetDay(activity.Key, TitleBg_ToggleGroup, OnChoseDay);
                dayToggleItems.Add(item);
            }
            foreach (Excel.NoviceCredit credit in manager.NoviceCreditCfg)
            {
                CreateChildController<NoviceCreditItem>(credit.prefabskin, Points.transform).SetInfo(credit.points, new RewardView(credit.award));
            }

        }
        private void OnSetData(GeneralActivityItem item)
        {
            item.recvAction = OnRecvTask;
        }

        private void OnRecvTask(IActivityMission obj)
        {
            manager.RequestClaimNoviceReward(1, obj.MissionId);
        }
        int currentChoesDay;

        private void RefreshView()
        {
            noviceActivityMissions = manager.ActivityMissions[currentChoesDay].OrderBy((it) =>
                     {
                         if (!it.IsStart)
                         {
                             return 2;
                         }
                         switch (it.State)
                         {
                             case MissionStatusEnum.MseFinished:
                                 return 1;
                             case MissionStatusEnum.MseUnFinished:
                                 return 2;
                             case MissionStatusEnum.MseFinishedAndClaim:
                                 return 3;
                         }
                         return 4;
                     }).ToList();

            LoopList_LoopListView.UpdateList<IActivityMission, GeneralActivityItem>(this, noviceActivityMissions, OnSetData);
            LoopList_LoopListView.MovePanelToItemIndex(0, 0);
            OnUpdateCredit();
        }

        private void OnChoseDay(object day, bool isChoes)
        {
            if (!isChoes)
                return;
            currentChoesDay = (int)day;
            RefreshView();
            return;

        }
        private void OnUpdateCredit()
        {
            currentNumber.text = manager.CurrentCredit.ToString();
            int minPoint = -1;
            int i = 0;
            foreach (Excel.NoviceCredit credit in manager.NoviceCreditCfg)
            {
                if (manager.CurrentCredit >= credit.points)
                {
                    minPoint = i;
                }
                i++;
            }

            float currentProgress = 0;
            if (minPoint >= manager.NoviceCreditCfg.Count() - 1)
            {
                currentProgress = 1;
            }
            else
            {
                if (minPoint == -1)
                {
                    currentProgress = (float)manager.CurrentCredit / manager.NoviceCreditCfg.First().points / manager.NoviceCreditCfg.Count();
                }
                else
                {
                    currentProgress = (minPoint + 1) / (float)manager.NoviceCreditCfg.Count() + (float)(manager.CurrentCredit - manager.NoviceCreditCfg.ToList()[minPoint].points) / (manager.NoviceCreditCfg.ToList()[minPoint + 1].points - manager.NoviceCreditCfg.ToList()[minPoint].points) / manager.NoviceCreditCfg.Count();
                }
            }
            ProgressBar_Slider.value = currentProgress;
        }


        protected override void OnShow()
        {
            currentChoesDay = manager.CurrentDay;
            InitChoesDay();
            manager.UpdateProgress += OnUpdateCredit;
            manager.HasCanGet += OnNewCanGet;
            manager.RestToNewDayAction += Manager_RestToNewDayAction;
            RefreshView();
            timer = Timer_Repeat((float)manager.EndTime.TotalSeconds, 1, ShowTime, null, "ActivityNoviceCreditView");
        }

        private void Manager_RestToNewDayAction()
        {
            currentChoesDay = manager.CurrentDay;
            InitChoesDay();
            RefreshView();
            RemoveAndKillTimer(timer);
            timer = Timer_Repeat((float)manager.EndTime.TotalSeconds, 1, ShowTime, null, "ActivityNoviceCreditView");
        }
        private void ShowTime()
        {
            remainingDay_LocalizationText.text = GameDocument.Instance.StrLib[2097] + manager.EndTime.ToAutoDHMS();
        }
        private void OnNewCanGet(int obj)
        {
            RefreshView();
        }

        protected override void OnHide()
        {
            base.OnHide();
            manager.UpdateProgress -= OnUpdateCredit;
            manager.HasCanGet -= OnNewCanGet;
            manager.RestToNewDayAction -= Manager_RestToNewDayAction;
        }

        public void RevertUI()
        {
            RefreshView();
        }
    }
}