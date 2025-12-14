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
    public partial class RuneMissionItem : UIControllerBase, ILoopListItem<RuneTreasureMission>
    {
        [UIFieldInit("Name")]
        public GameClass.UI.LocalizationText Name;
        [UIFieldInit("Num")]
        public UnityEngine.UI.Text Num;
        [UIFieldInit("Receive")]
        public UnityEngine.UI.Image Receive;
        [UIFieldInit("ReceiveBtn")]
        public UnityEngine.UI.Image ReceiveBtn_Image;
        [UIFieldInit("ReceiveBtn")]
        public ButtonEx ReceiveBtn_ButtonEx;
        [UIFieldInit("GoBtn")]
        public UnityEngine.UI.Image GoBtn_Image;
        [UIFieldInit("GoBtn")]
        public ButtonEx GoBtn_ButtonEx;
        [UIFieldInit("Mask")]
        public UnityEngine.UI.Image Mask;
        [UIFieldInit("MseExpiredBtn")]
        public UnityEngine.UI.Image MseExpiredBtn;
        [UIFieldInit("RemainingTime")]
        public UnityEngine.UI.Text RemainingTime;
        [UIFieldInit("Description")]
        public GameClass.UI.LinkImageText Description;
        [UIFieldInit("progressSlider")]
        public UnityEngine.UI.Slider progressSlider;
        [UIFieldInit("TimeGroup")]
        public UnityEngine.UI.HorizontalLayoutGroup TimeGroup;
        [UIFieldInit("GoBtnText")]
        public GameClass.UI.LocalizationText GoBtnText;
        [UIFieldInit("LockText")]
        public UnityEngine.UI.Text LockText;
        [UIFieldInit("RewardGrid")]
        public UnityEngine.UI.HorizontalLayoutGroup RewardGrid_HorizontalLayoutGroup;
        [UIFieldInit("RewardGrid")]
        public ETHotfix.UIControlPool RewardGrid_UIControlPool;
        [UIFieldInit("Started")]
        public UnityEngine.GameObject Started;
        [UIFieldInit("NotStarted")]
        public UnityEngine.UI.Image NotStarted_Image;
        [UIFieldInit("NotStarted")]
        public ButtonEx NotStarted_ButtonEx;
        [UIFieldInit("progressGroup")]
        public UnityEngine.UI.LayoutElement progressGroup;



        public Action UpdateDataAction;
        public Action GoAction;
        private RuneTreasureMission info;

        protected override void OnAwake()
        {
            ReceiveBtn_ButtonEx.onClick.Add(OnReceive);
            GoBtn_ButtonEx.onClick.Add(OnGo);
        }
        protected override void OnShow()
        {
           
        }

        protected override void OnHide()
        {
            if (info != null)
            {
                info.OnMissionDataUpdated -= OnMissionDataUpdated;
            }
        }

        public void OnReceive()
        {
            info.ClaimRewardAsync();
        }
        public void OnGo()
        {
            GoAction?.Invoke();
            GameDocument.Instance.MissionManager.MissionGo((TargetTypeEnum)info.MissionType, () =>
            {
            });
        }

        public void SetData(RuneTreasureMission data)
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
        void UpdateView()
        {
            if (info == null)
                return;
            int currentStep = info.Step;
            int maxStep = info.MaxStep;
            if (info.NotShowPro)//显示0/1
            {
                currentStep = info.Step >= info.MaxStep ? 1 : 0;
                maxStep = 1;
            }
            string stepString = "(" + maxStep.TargetColorByConCom(currentStep) + ")";

            Description.text = info.MissionDescrib + stepString;
            RewardGrid_UIControlPool.UpdateList<RewardView, CommItem>(info.RewardList);

            Started.SetActive(info.IsStart);
            NotStarted_Image.gameObject.SetActive(!info.IsStart);
            if (info.IsStart)
            {
                ReceiveBtn_ButtonEx.gameObject.SetActive(info.State == MissionStatusEnum.MseFinished);
                GoBtn_ButtonEx.gameObject.SetActive(info.State == MissionStatusEnum.MseUnFinished);
                Receive.gameObject.SetActive(info.State == MissionStatusEnum.MseFinishedAndClaim);
                Mask.gameObject.SetActive(info.State == MissionStatusEnum.MseFinishedAndClaim || info.State == MissionStatusEnum.MseExpired);
                MseExpiredBtn.gameObject.SetActive(info.State == MissionStatusEnum.MseExpired);
                TimeGroup.gameObject.SetActive(info.IsTimelimitMission);

                MissionManager missionManager = GameDocument.Instance.MissionManager;
                var tips = missionManager.MissionTips((TargetTypeEnum)info.MissionType);
                LockText.text = tips;
                LockText.gameObject.SetActive(!string.Empty.Equals(tips));
                GoBtnText.gameObject.SetActive(string.Empty.Equals(tips));
                GoBtnText.text = GameDocument.Instance.StrLib[171];
                GoBtn_ButtonEx.interactable = missionManager.CanMissionGo((TargetTypeEnum)info.MissionType) && string.Empty.Equals(tips);
            }
            else
            {
                TimeGroup.gameObject.SetActive(false);
                Mask.gameObject.SetActive(false);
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