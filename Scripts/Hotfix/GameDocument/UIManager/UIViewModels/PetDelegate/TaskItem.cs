using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using GameClass;
using UnityEngine.UI;
using ETHotfix.Proto;
using System;
using GPCommon;
using ETHotfix.UI;
using UnityEngine.EventSystems;
using System.Linq;

namespace ETHotfix
{
    public class TaskItem : UIControllerBase, ILoopListItem<TaskItem.ItaskItemContext>, IHeedCallUI
    {
        [UIFieldInit("taskItem")]
        public Image taskItem;
        [UIFieldInit("abandonBtn")]
        public Button abandonBtn_Button;
        [UIFieldInit("abandonBtn")]
        public Image abandonBtn;
        [UIFieldInit("quickBtn")]
        public Button quickBtn;
        [UIFieldInit("quickObj")]
        public GameObject quickObj;
        [UIFieldInit("quickBar")]
        public ConsumeBar quickBar;
        [UIFieldInit("CommItem")]
        public CommItem commItem;
        [UIFieldInit("dispatchresiduetime")]
        public Text dispatchresiduetime;
        [UIFieldInit("accomplishTime")]
        public Text accomplishTime;
        [UIFieldInit("taskName")]
        public Text taskName;
        [UIFieldInit("taskScheduleSlider")]
        public Slider taskScheduleSlider;
        [UIFieldInit("starBg")]
        public PetDelegateStar star;
        [UIFieldInit("dispatchtime")]
        public Text dispatchtime;
        [UIFieldInit("getAward")]
        public Button getAward;
        [UIFieldInit("receptionTask")]
        public Button receptionTask;
        [UIFieldInit("ok")]
        public Transform ok;
        [UIFieldInit("finshedText")]
        public GameObject finshedText;
        [UIFieldInit("receptionTaskText")]
        public Text receptionTaskText;
        [UIFieldInit("effect")]
        public GameObject effect;
        [UIFieldInit("LimitMark")]
        public UnityEngine.GameObject LimitMark;
        [UIFieldInit("LimitNum")]
        public GameClass.UI.LocalizationText LimitNum_LocalizationText;
        private int getStar;
        private string id;
        private bool isButtonTask = false;
        private bool isPerform = false;
        public bool IsPerform
        {
            get { return isPerform; }
        }

        public HashSet<EnumHeedCallTypeFlag> CanHeedtype => new HashSet<EnumHeedCallTypeFlag>() { EnumHeedCallTypeFlag.PetDelegateMainViewAccept, EnumHeedCallTypeFlag.PetDelegateMainViewQuickComplet, EnumHeedCallTypeFlag.PetDelegateMainViewReceive };

        public IPointerClickHandler InterableUI => FindTarget();

        private float time = 0;
        private long endTimeTrick;
        private TimeSpan endTimeSpan;
        private long countTime = 0;

        private bool isTask;
        private TaskInfo taskInfo;
        private PetDelegateManager manager;
        private StrLib strlib;
        private RewardView rewardView;
        /// <summary>
        /// 快速完成需要的钻石
        /// </summary>
        int quickFinshDiamond = 20;
        PlayerManager PlayerManager;


        protected override void OnAwake()
        {
            manager = GameDocument.Instance.PetDelegateManager;
            PlayerManager = GameDocument.Instance.PlayerManager;
            strlib = GameDocument.Instance.StrLib;
            taskInfo = new TaskInfo();
            //abandonBtn_Button.onClick.Add(() =>
            //{
            //    GameDocument.Instance.UIManager.ShowUI<MessageBox>();
            //    MessageBox.Invoke(strlib[539], strlib[540], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (style) =>
            //    {
            //        if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
            //        {
            //            manager.PetMissionAbandon(id);
            //        }
            //    });
            //});
            getAward.onClick.Add(() =>
            {
                if (taskInfo.petmission.MissionType == PetMissionType.PmtLimit)
                {
                    GameDocument.Instance.UIManager.ShowUI<LimitDisPatchPetView>().LoadTaskInfo(taskInfo);
                }
                else
                {
                    GameDocument.Instance.UIManager.ShowUI<DisPatchPetView>().LoadTaskInfo(taskInfo);
                }
            });
            receptionTask.onClick.Add(() => { manager.PetMissionComplete(id); });
            quickBtn.onClick.Add(() =>
            {
                int quickDiamond = (Mathf.CeilToInt((float)(endTimeSpan.TotalMinutes) / 60) * quickFinshDiamond);
                if (PlayerManager.Diamond >= quickDiamond)
                {
                    if (manager.showQuickFinish)
                    {
                        MessageBox.Invoke(strlib[333], string.Format(strlib[175], quickDiamond.ToString().SetColorByForamt(ColorStringUtil.greenFromat)), MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_TOGGLE, (it) =>
                         {
                             if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                             {
                                 manager.PetMissionFinish(id);
                             }
                         }, null, null, 4055, (donotShow) =>
                         {
                             manager.showQuickFinish = !donotShow;
                         });
                    }
                    else
                    {
                        manager.PetMissionFinish(id);
                    }
                }
                else
                {
                    ResUtil.DiamondLack();
                }
            });
            quickFinshDiamond = GameDocument.Instance.GameConfig.petmissionfinishconsume;

        }
        protected override void OnShow()
        {
            manager.petMissionCompleteHandle += OnMissionComplete;
        }

        public IPointerClickHandler FindTarget()
        {
            if (data.isPerform)
            {
                return receptionTask;
            }
            if (data.acceptedPetMissionInfo != null)
            {
                return quickBtn;
            }
            else
            {
                return getAward;
            }

        }

        protected override void OnHide()
        {
            manager.petMissionCompleteHandle -= OnMissionComplete;
        }

        private void SetDisableReception()
        {
            receptionTask.interactable = false;
            receptionTaskText.text = GameDocument.Instance.StrLib[72];
            effect.SetActive(false);
        }

        private void OnMissionComplete(string id)
        {
            if (this.id == id)
            {
                data.hasGetAwared = true;
                SetDisableReception();

            }
        }
        public void RefreashTime()
        {
            if (isTask && IsPerform)
            {
                TaskSucceed();
            }
            else if (endTimeSpan.TotalSeconds > 0)
            {
                ShowTime();
            }
        }
        public ItaskItemContext data;
        public void SetData(ItaskItemContext data)
        {
            this.data = data;
            InitButton();
            isPerform = data.isPerform;
            if (data.hasGetAwared)
            {
                SetDisableReception();
            }
            else
            {
                receptionTask.interactable = true;
                receptionTaskText.text = GameDocument.Instance.StrLib[533];
                effect.SetActive(true);
            }
            if (data.isPerform)
            {
                id = data.acceptedPetMissionInfo.acceptedPetMissionProto.MissionId;
                receptionTask.gameObject.SetActive(true);
                finshedText.gameObject.SetActive(true);
                taskScheduleSlider.gameObject.SetActive(true);
                return;
            }
            ok.transform.gameObject.SetActive(false);
            if (data.acceptedPetMissionInfo != null)//已接收的任务
            {
                taskInfo.acceptedPetMission = data.acceptedPetMissionInfo.acceptedPetMissionProto;

                //abandonBtn_Button.transform.gameObject.SetActive(true);//取消放弃按钮
                id = data.acceptedPetMissionInfo.acceptedPetMissionProto.MissionId;

                isButtonTask = false;

                quickObj.transform.gameObject.SetActive(true);
                accomplishTime.gameObject.SetActive(false);
                taskScheduleSlider.gameObject.SetActive(true);
                dispatchresiduetime.gameObject.SetActive(true);
                LimitMark.gameObject.SetActive(false);
                commItem.Show();

                taskName.text = GameDocument.Instance.StrLib[data.acceptedPetMissionInfo.acceptedPetMissionProto.MissionDescription].SetNameByQuality(data.acceptedPetMissionInfo.acceptedPetMissionProto.MissionLvl);
                star.StarShow(data.acceptedPetMissionInfo.acceptedPetMissionProto.MissionLvl);
                getStar = data.acceptedPetMissionInfo.acceptedPetMissionProto.MissionLvl;

                Reward rewards = data.acceptedPetMissionInfo.acceptedPetMissionProto.Reward;
                rewardView = new RewardView(rewards);

                commItem.SetRewardView(rewardView);
                endTimeTrick = data.acceptedPetMissionInfo.acceptedPetMissionProto.TimeStamp;
                countTime = data.acceptedPetMissionInfo.acceptedPetMissionProto.Time;

                ShowTime();
                isTask = true;
            }
            else//未接受的任务
            {
                Reward reward = data.petmissionInfos.petmissionProto.Reward;
                switch (data.petmissionInfos.petmissionProto.MissionType)
                {
                    case PetMissionType.PmtNormal:
                        rewardView = new RewardView(reward);
                        commItem.SetRewardView(rewardView);
                        commItem.Show();
                        LimitMark.gameObject.SetActive(false);
                        break;
                    case PetMissionType.PmtLimit:
                        commItem.Hide();
                        LimitMark.gameObject.SetActive(true);
                        LimitNum_LocalizationText.text = reward.Count.ToString();
                        break;
                    case PetMissionType.PmtNull:
                        break;
                }

                getAward.gameObject.SetActive(true);
                taskScheduleSlider.gameObject.SetActive(false);
                id = data.petmissionInfos.petmissionProto.MissionId;
                taskInfo.petmission = data.petmissionInfos.petmissionProto;
                star.StarShow(data.petmissionInfos.petmissionProto.MissionLvl);


                isButtonTask = true;

                accomplishTime.gameObject.SetActive(true);

                TimeSpan dataTime = TimeSpan.FromMilliseconds(data.petmissionInfos.petmissionProto.Time);
                accomplishTime.text = string.Format(GameDocument.Instance.StrLib[528], string.Format(" {0} ", dataTime.ToString().SetColorByForamt("#07e311")));
                taskName.text = GameDocument.Instance.StrLib[data.petmissionInfos.petmissionProto.MissionDescription].SetNameByQuality(data.petmissionInfos.petmissionProto.MissionLvl);

                getStar = data.petmissionInfos.petmissionProto.MissionLvl;
                isTask = false;
            }
        }
        private void InitButton()
        {
            getAward.gameObject.SetActive(false);
            receptionTask.gameObject.SetActive(false);
            finshedText.gameObject.SetActive(false);
            abandonBtn_Button.gameObject.SetActive(false);
            dispatchresiduetime.gameObject.SetActive(false);
            quickObj.gameObject.SetActive(false);
        }

        private void ShowTime()
        {
            if (data.acceptedPetMissionInfo == null)
                return;
            endTimeSpan = TimeSpan.FromMilliseconds(endTimeTrick - CommonTools.CurrentTimestamp);
            dispatchtime.text = endTimeSpan.ToAutoDHMS();
            taskScheduleSlider.value = Mathf.Min(1, 1 - (float)(endTimeSpan.TotalMilliseconds / countTime));
            if (endTimeSpan.TotalSeconds <= 0)
            {
                TaskSucceed();
                ok.transform.gameObject.SetActive(true);
                abandonBtn_Button.gameObject.SetActive(false);
                receptionTask.gameObject.SetActive(true);
                finshedText.gameObject.SetActive(true);
                data.isFinish = true;
            }
            else
            {
                quickBar.SetMoneyInfo(MoneyType.Diamond, (Mathf.CeilToInt((float)(endTimeSpan.TotalMinutes) / 60) * quickFinshDiamond));
                data.isFinish = false;
            }
        }
        private void TaskSucceed()
        {
            dispatchresiduetime.gameObject.SetActive(false);
            quickObj.gameObject.SetActive(false);
        }

        public bool CanHeedCall(EnumHeedCallTypeFlag heedCallType)
        {

            if (heedCallType == EnumHeedCallTypeFlag.PetDelegateMainViewAccept)
            {
                var item = GameDocument.Instance.PetDelegateManager.PetmissionInfo.FirstOrDefault();
                return data.petmissionInfos != null && data.petmissionInfos.petmissionProto.MissionId == item.petmissionProto.MissionId && data.petmissionInfos.petmissionProto.MissionType == PetMissionType.PmtLimit;
            }
            if (heedCallType == EnumHeedCallTypeFlag.PetDelegateMainViewQuickComplet)
            {
                var item = GameDocument.Instance.PetDelegateManager.AcceptedPetMissionInfo.FirstOrDefault();
                return data.acceptedPetMissionInfo != null && data.acceptedPetMissionInfo.acceptedPetMissionProto.MissionId == item.acceptedPetMissionProto.MissionId;
            }
            if (heedCallType == EnumHeedCallTypeFlag.PetDelegateMainViewReceive)
            {
                var item = GameDocument.Instance.PetDelegateManager.AcceptedPetMissionInfo.FirstOrDefault(s => CommonTools.CurrentTimestamp >= s.acceptedPetMissionProto.Time);
                return data.acceptedPetMissionInfo != null && data.acceptedPetMissionInfo.acceptedPetMissionProto.MissionId == item.acceptedPetMissionProto.MissionId;
            }

            return false;
        }

        public interface ItaskItemContext
        {
            PetmissionInfo petmissionInfos { get; }
            AcceptedPetMissionInfo acceptedPetMissionInfo { get; }
            bool isPerform { get; }
            bool hasGetAwared { get; set; }
            bool isFinish { get; set; }//是否完成任务条件，可以领取奖励了
        }
    }
    public class TaskInfo
    {
        public PetMission petmission;
        public AcceptedPetMission acceptedPetMission;

    }
}