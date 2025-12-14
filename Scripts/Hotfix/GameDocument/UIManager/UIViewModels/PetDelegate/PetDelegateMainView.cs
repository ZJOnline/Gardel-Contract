using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GameClass;
using ETHotfix.GameManager;
using ETModel;
using System;
using GPCommon;
using System.Linq;
using ETHotfix.Proto;

namespace ETHotfix
{
    [UIViewModel("PetDelegateMainView", EnumUIType.Page)]
    public partial class PetDelegateMainView : UIViewModelBase, IUIUpdator
    {
        public List<TaskItem.ItaskItemContext> taskItem;

        private PetDelegateManager manager;
        private PlayerManager playerManager;
        private BagManager bagManager;
        /// <summary>
        /// 需要配置时间
        /// </summary>
        float refreshTime = 24;
        DateTime endTiem;
        private GPCommon.Timer timer;
        private List<TaskItem> taskItems = new List<TaskItem>();
        private List<string> finishedItemsId = new List<string>();//已完成，还未领取奖励的委托id
        FilterType filterType = 0;
        public enum FilterType
        {
            All,
            CanAccept,
            CanQuick,
            CanGet
        }
        public override CommonTools.BroadcastType broadcastType => base.broadcastType | CommonTools.BroadcastType.EMS_PetMission;
        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetDelegateManager;
            bagManager = GameDocument.Instance.BagManager;
            playerManager = GameDocument.Instance.PlayerManager;
            taskItem = new List<TaskItem.ItaskItemContext>();

            update_ButtonEx.onClick.Add(() =>
            {
                if (ResUtil.TryUseResNotShowTip((int)manager.NextRefreshConsume.RewardType, manager.NextRefreshConsume.Id, manager.NextRefreshConsume.Count))
                {
                    if (manager.PetmissionInfo.FirstOrDefault((s) => s.petmissionProto.MissionType == Proto.PetMissionType.PmtLimit) != null)
                    {
                        MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[1992],
                            MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (s) =>
                           {
                               if (s == MessageBox.MessageBoxStyleFlag.BTN_OK)
                               {
                                   manager.PetMissionUpdate();
                               }
                           });
                    }
                    else
                    {
                        manager.PetMissionUpdate();
                    }

                }
            });
            delegate_ButtonEx.onClick.Add(() =>
            {
                if ((manager.PetmissionInfo.Count + manager.AcceptedPetMissionInfo.Count) >= GameDocument.Instance.GameConfig.petmissionmaxnumber)
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[1350]);
                    return;
                }

                if (ResUtil.TryUseResNotShowTip(3, ((int)ItemIDEnum.ScrollDelegate), 1))
                {
                    manager.PetMissionAdd();
                }
            });
            back_ButtonEx.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<MainView>(); });
            Dropdown_DropBtn.OnClickItem += OnDropChange;
            TipBtn_ButtonEx.onClick.Add(OnShowMissionTip);
            currecyBars_UIControlPool.UpdateList<List<int>, CurrecyBar>(GameDocument.Instance.GameConfig.petmissionshowcurrecybar);
            oneKeyFinish_ButtonEx.onClick.Add(() =>
            {
                manager.PetMissionOneKeyFinish();
            });
        }

        private void OnShowMissionTip()
        {
            GameDocument.Instance.UIManager.ShowUI<PetMissionLvlView>();
        }

        private void OnDropChange(DropBtnItem dropType)
        {
            filterType = (FilterType)dropType.Index;
            FilterList();
        }

        void SetRefreshTime()
        {
            endTiem = CommonTools.NextRefreshTime;
            timer.TryKill();
            timer = GPCommon.Timer.Repeat(refreshTime * 3600, 1, () => { ShowCountTime(); });
            setcountDown_CountDownPlayerCtrl.SetEndTime((long)(endTiem - CommonTools.BaseTime).TotalMilliseconds);
        }
        void ShowCountTime()
        {
            if (endTiem < CommonTools.ServerTime)
                SetRefreshTime();
            foreach (TaskItem it in taskItems)
            {
                if (!it.IsPerform)
                    it.RefreashTime();
            }
        }
        protected override void OnShow()
        {
            Init();
            manager.petMissionInit += UpdateTask;
            manager.petMissionRemoveHandle += UpdateTask;
            manager.petMissionAcceptHandle += UpdateTask;
            manager.petDelegateUpdateHandle += UpdateTask;
            manager.petMissionCompleteHandle += Manager_petMissionCompleteHandle; ;
            manager.petMisssionAcceptLoserHandle += PetMisssionAcceptLoser;
            manager.QuickComplteAction += UpdateTask;
            manager.MissionLvlChangeAction += Manager_MissionLvlChangeAction;
        }

        private void Manager_petMissionCompleteHandle(string id)
        {
            var lastPos = taskScrollView_ScrollRect.content.localPosition;
            UpdateTask();
            taskScrollView_ScrollRect.content.localPosition = lastPos;
        }

        protected override void OnHide()
        {
            manager.petMissionInit -= UpdateTask;
            manager.petMissionRemoveHandle -= UpdateTask;
            manager.petMissionAcceptHandle -= UpdateTask;
            manager.petDelegateUpdateHandle -= UpdateTask;
            manager.petMissionCompleteHandle -= Manager_petMissionCompleteHandle;
            manager.petMisssionAcceptLoserHandle -= PetMisssionAcceptLoser;
            manager.QuickComplteAction -= UpdateTask;
            manager.MissionLvlChangeAction -= Manager_MissionLvlChangeAction;
            timer.TryKill();
        }
        private void Init()
        {
            List<string> str = new List<string>();
            str.Add(GameDocument.Instance.StrLib[1320]);
            str.Add(GameDocument.Instance.StrLib[1321]);
            str.Add(GameDocument.Instance.StrLib[1322]);
            str.Add(GameDocument.Instance.StrLib[1323]);
            Dropdown_DropBtn.InitStr(str, (int)filterType, false, DropBtn.AssetList.NotBtnDropBtnItem, false);
            manager.PetMissionInit();

            SetRefreshTime();
            UpdateTask(); ;
        }

        private void UpdateMissionLvl()
        {
            MissionLvl_Text.text = string.Format(GameDocument.Instance.StrLib[1844], manager.CurrentLvl);
        }

        private void Manager_MissionLvlChangeAction()
        {
            UpdateMissionLvl();
        }
        private void UpdateTask()
        {
            UpdateView();
            if (manager.NextRefreshConsume != null)
            {
                int refreshConsume = manager.NextRefreshConsume.Count;
                updateBarText.gameObject.SetActiveEx(refreshConsume <= 0);
                updateBarCount_RollNumberText.gameObject.SetActiveEx(refreshConsume > 0);
                updateDeleagetBar_ConsumeBar.SetInfo((int)manager.NextRefreshConsume.RewardType, manager.NextRefreshConsume.Id, refreshConsume);

            }
            FilterList();
            int count = manager.PetmissionInfo.Count + manager.AcceptedPetMissionInfo.Count;
            taskNumber_Text.text = count + "/" + GameDocument.Instance.GameConfig.petmissionmaxnumber;
            update_ButtonEx.interactable = manager.PetmissionInfo.Count > 0;
            CheckFinishedMission();
        }
        public void FilterList()
        {
            taskItem.Clear();
            if (filterType == FilterType.All || filterType == FilterType.CanAccept)
            {
                var orderByDescending = manager.PetmissionInfo.OrderByDescending((it) =>
               (it.petmissionProto.MissionLvl * 10) + RewardView.GetRewardQuality(it.petmissionProto.Reward.RewardType, it.petmissionProto.Reward.Id));
                foreach (var item in orderByDescending)
                {

                    taskItem.Add(new TaskItemData()
                    {
                        petmissionInfos = item,
                        isPerform = false,
                    });
                }
            }
            if (filterType != FilterType.CanAccept)
            {
                var orderByDescending = manager.AcceptedPetMissionInfo.OrderBy((it) => it.acceptedPetMissionProto.TimeStamp <= CommonTools.CurrentTimestamp ? 1 : 0);
                foreach (AcceptedPetMissionInfo item in orderByDescending)
                {
                    if ((filterType == FilterType.All) || (filterType == FilterType.CanQuick && item.acceptedPetMissionProto.TimeStamp > CommonTools.CurrentTimestamp) || (filterType == FilterType.CanGet && item.acceptedPetMissionProto.TimeStamp <= CommonTools.CurrentTimestamp))
                    {
                        taskItem.Add(new TaskItemData()
                        {
                            acceptedPetMissionInfo = item,
                            isPerform = false
                        });
                    }
                }
            }
            taskScrollView_LoopListView.UpdateList<TaskItem.ItaskItemContext, TaskItem>(this, taskItem, OnSetData);
            NoItemTip.gameObject.SetActive(taskItem.Count == 0);

            NoItemTip.SetTip(GameDocument.Instance.StrLib[895]);
        }
        private void OnSetData(TaskItem obj)
        {
            if (!taskItems.Contains(obj))
                taskItems.Add(obj);
        }

        public void PetMisssionAcceptLoser()
        {
            TipsView.ShowTipsView(GameDocument.Instance.StrLib[551]);
        }


        private void UpdateView()
        {
            long itemNumber = bagManager.GetItemNumber((int)ItemIDEnum.ScrollDelegate);
            addDeleagetBar_ConsumeBar.SetCfgInfo(GameDocument.Instance.GameConfig.petmissionaddconsume);
            UpdateMissionLvl();
        }

        /// <summary>
        /// 查找已完成，还未领取奖励的委托
        /// </summary>
        private void CheckFinishedMission()
        {
            finishedItemsId.Clear();
            long endTimeTrick;
            TimeSpan endTimeSpan;
            for (int i = 0; i < taskItem.Count; ++i)
            {
                if (taskItem[i].acceptedPetMissionInfo == null)
                {
                    continue;
                }
                endTimeTrick = taskItem[i].acceptedPetMissionInfo.acceptedPetMissionProto.TimeStamp;
                endTimeSpan = TimeSpan.FromMilliseconds(endTimeTrick - CommonTools.CurrentTimestamp);
                if (endTimeSpan.TotalSeconds <= 0)
                {
                    taskItem[i].isFinish = true;
                    finishedItemsId.Add(taskItem[i].acceptedPetMissionInfo.acceptedPetMissionProto.MissionId);
                }
                else
                {
                    taskItem[i].isFinish = false;
                }
            }

            //没有已完成任务时，一键领取按钮置灰
            bool hasFinished = finishedItemsId.Count > 0 ? true : false;
            oneKeyFinish_ButtonEx.interactable = hasFinished;
        }
        float refreshInterval = 0.5f;
        float lastTime;
        public void OnUpdate()
        {
            if (Time.time - lastTime >= refreshInterval)
            {
                lastTime = Time.time;
                foreach (var item in taskItem)
                {
                    if (item.acceptedPetMissionInfo != null)
                    {
                        if (!item.isFinish && item.acceptedPetMissionInfo.acceptedPetMissionProto.TimeStamp < CommonTools.CurrentTimestamp)
                        {
                            CheckFinishedMission();
                            break;
                        }
                    }
                }
            }
            //if (Input.GetKeyDown(KeyCode.A))
            //{
            //    endTiem = CommonTools.ServerTime.AddMinutes(-10);
            //}
        }
    }
    public class TaskItemData : TaskItem.ItaskItemContext
    {
        public PetmissionInfo petmissionInfos { get; set; }
        public AcceptedPetMissionInfo acceptedPetMissionInfo { get; set; }
        public bool isPerform { get; set; }
        public bool hasGetAwared { get; set; } = false;
        public bool isFinish { get; set; }
    }
}