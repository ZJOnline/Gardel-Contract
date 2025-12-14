using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class GeneralActivityItem : UIControllerBase, IUIUpdator, ILoopListItem<IActivityMission>
    {
        [UIFieldInit("RemainingTime")]
        public Text RemainingTime;

        [UIFieldInit("Mask")]
        public Image Mask;

        [UIFieldInit("MseExpiredBtn")]
        public Image MseExpiredBtn;

        [UIFieldInit("GoBtn")]
        public Button GoBtn;

        [UIFieldInit("ReceiveBtn")]
        public Button ReceiveBtn;

        [UIFieldInit("Receive")]
        public GameObject Receive;

        [UIFieldInit("Num")]
        public Text Num;

        [UIFieldInit("progressSlider")]
        public Slider progressSlider;

        [UIFieldInit("Name")]
        public Text Name;

        [UIFieldInit("Description")]
        public Text Description;
        [UIFieldInit("RewardGrid")]
        public UIControlPool pool;

        [UIFieldInit("TimeGroup")]
        public GameObject TimeGroup;

        [UIFieldInit("LockText")]
        public Text LockText;
        [UIFieldInit("GoBtnText")]
        public Text GoBtnText;

        [UIFieldInit("Started")]
        public GameObject Started;
        [UIFieldInit("NotStarted")]
        public GameObject NotStarted;

        [UIFieldInit("progressGroup")]
        public GameObject progressGroup;

        public Action<IActivityMission> recvAction;
        public Action<IActivityMission> goAction;
        public Action UpdateDataAction;
        private IActivityMission info;
        protected override void OnAwake()
        {
            MseExpiredBtn.SetUIGray();
            ReceiveBtn.onClick.Add(OnReceive);
            GoBtn.onClick.Add(OnGo);
        }
        public void OnReceive()
        {
            recvAction?.Invoke(info);
        }
        public void OnGo()
        {
            //注册了事件或者类型为0时则不执行自动前往逻辑
            if (goAction == null || info.MissionType == 0)
            {
                GameDocument.Instance.MissionManager.MissionGo((TargetTypeEnum)info.MissionType, () =>
                {
                    //ActivityView activityView = GameDocument.Instance.UIManager.GetUIViewModel<ActivityView>();
                    //if (activityView != null)
                    //{
                    //    if (activityView.UIState == EnumViewState.Shown)
                    //        activityView.Hide();
                    //}
                });
            }
            else
            {
                goAction.Invoke(info);
            }
        }
        public void SetData(IActivityMission data)
        {
            if (info != null)
            {
                info.OnMissionDataUpdated -= OnMissionDataUpdated;
            }
            if (data != null)
            {
                data.OnMissionDataUpdated += OnMissionDataUpdated;
            }
            info = data;
            UpdateView();
        }
        protected override void OnHide()
        {
            if (info != null)
            {
                info.OnMissionDataUpdated -= OnMissionDataUpdated;
            }
        }
        void UpdateView()
        {
            if (info == null)
                return;
            if (Num == null)
            {
                Debug.Log("Num is null");
                return;
            }
            //progressGroup.SetActive(!info.NotShowPro);
            int currentStep = info.Step;
            int maxStep = info.MaxStep;
            if (info.NotShowPro)//显示0/1
            {
                currentStep = info.Step >= info.MaxStep ? 1 : 0;
                maxStep = 1;
            }
            string stepString = "(" + maxStep.TargetColorByConCom(currentStep) + ")";

            Num.text = stepString;
            progressSlider.value = (float)currentStep / maxStep;

            Description.text = info.MissionDescrib + stepString;
            //Debug.Log("stepString=>" + stepString);
            pool.UpdateList<RewardView, CommItem>(info.RewardList, (it) => it.OpenEffectByActivity());

            Started.SetActive(info.IsStart);
            NotStarted.SetActive(!info.IsStart);
            if (info.IsStart)
            {
                ReceiveBtn.gameObject.SetActive(info.State == MissionStatusEnum.MseFinished);
                GoBtn.gameObject.SetActive(info.State == MissionStatusEnum.MseUnFinished);
                Receive.gameObject.SetActive(info.State == MissionStatusEnum.MseFinishedAndClaim);
                Mask.gameObject.SetActive(info.State == MissionStatusEnum.MseFinishedAndClaim || info.State == MissionStatusEnum.MseExpired);
                MseExpiredBtn.gameObject.SetActive(info.State == MissionStatusEnum.MseExpired);
                TimeGroup.gameObject.SetActive(info.IsTimelimitMission);

                MissionManager missionManager = GameDocument.Instance.MissionManager;
                var tips = missionManager.MissionTips((TargetTypeEnum)info.MissionType);
                LockText.text = tips;
                bool isLock = !string.Empty.Equals(tips);
                LockText.gameObject.SetActive(isLock);
                if (isLock)
                {
                    GoBtnText.text = GameDocument.Instance.StrLib[3003];
                }
                else
                {
                    GoBtnText.text = GameDocument.Instance.StrLib[171];
                }
                GoBtn.interactable = missionManager.CanMissionGo((TargetTypeEnum)info.MissionType) && string.Empty.Equals(tips);
                UpdateSpeicalActivity();
            }
            else
            {
                TimeGroup.gameObject.SetActive(false);
                Mask.gameObject.SetActive(false);
            }
        }
        /// <summary>
        /// 刷新前置活动
        /// </summary>
        public void UpdateSpeicalActivity()
        {
            if (info is ActivityMission)
            {
                ActivityMission mission = ((ActivityMission)info);
                if (mission.HostActivity is IPreconditionsByActivity preConditionActivity)
                {
                    if (info.State == MissionStatusEnum.MseUnFinished)
                    {
                        GoBtn.interactable = false;
                        GoBtnText.text = GameDocument.Instance.StrLib[2408];
                    }
                    else
                    {
                        if (preConditionActivity.IsContent)
                        {

                        }
                        else
                        {
                            ReceiveBtn.gameObject.SetActive(false);
                            GoBtn.gameObject.SetActive(true);
                            GoBtn.interactable = true;
                            GoBtnText.text = preConditionActivity.Parameter[1];
                        }
                    }

                }
                if (mission.NotShowPro)
                {
                    if (info.State == MissionStatusEnum.MseUnFinished)
                    {
                        GoBtn.interactable = false;
                        GoBtnText.text = GameDocument.Instance.StrLib[2408];
                    }
                }
            }
        }
        float time = 0.09f;
        float nowTime;
        public void OnUpdate()
        {
            if (Time.realtimeSinceStartup - nowTime > time)
            {
                RemainingTime.text = "(" + info.EndTimeRemain.ToStr(ShowTimeType.NotShowSeceond) + ")";
                nowTime = Time.realtimeSinceStartup;
            }

        }
        public void OnTimeUpdate()
        {
            if (info != null)
            {
                UpdateView();
            }
        }
        private void OnMissionDataUpdated()
        {
            if (info != null)
            {
                UpdateView();
                UpdateDataAction?.Invoke();
            }
        }
    }

}

