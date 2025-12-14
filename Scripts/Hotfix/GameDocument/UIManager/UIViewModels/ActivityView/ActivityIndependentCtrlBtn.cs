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
    public partial class ActivityIndependentCtrlBtn : UIControllerBase
    {
        [UIFieldInit("ActivityIndependentCtrlBtn")]
        public CImage ActivityIndependentCtrlBtn_Image;
        [UIFieldInit("ActivityIndependentCtrlBtn")]
        public ButtonEx ActivityIndependentCtrlBtn_ButtonEx;
        [UIFieldInit("comRedPoint")]
        public RedPoint comRedPoint;
        [UIFieldInit("Title")]
        public GameClass.UI.LocalizationText Title_LocalizationText;
        [UIFieldInit("Title")]
        public UnityEngine.UI.Outline Title_Outline;
        [UIFieldInit("Title")]
        public UnityEngine.UI.ContentSizeFitter Title_ContentSizeFitter;
        [UIFieldInit("Time")]
        public GameClass.UI.LocalizationText Time_LocalizationText;
        [UIFieldInit("Time")]
        public UnityEngine.UI.Outline Time_Outline;
        [UIFieldInit("Time")]
        public UnityEngine.UI.ContentSizeFitter Time_ContentSizeFitter;



        [UISerializable]
        bool nameByActiviyName = false;
        [UISerializable]
        bool isShowTime = false;

        Func<Activity> getActivity;
        TargetView getUITarget;
        public Activity ActivityGet => getActivity?.Invoke();

        [UISerializable]
        public ShowTimeType timeFormat;

        protected override void OnAwake()
        {
            ActivityIndependentCtrlBtn_ButtonEx.onClick.Add(OnClick);
            GameDocument.Instance.ActivityManager.ActivityInit += ActivityManager_ActivityInit;
            EventManager.Regist(ETHotfix.HotfixEventId.MainViewUpdate, OnTimeUpdate);
        }

        private void OnTimeUpdate()
        {
            var activityIns = ActivityGet;
            bool isEnable = UpdateBtnEnable(activityIns);
            if (isEnable && isShowTime)
            {
                TimeSpan timeSpan = activityIns.GetStateRelativeTimeSpan();
                Time_LocalizationText.gameObject.SetActive(true);
                Time_LocalizationText.text = timeSpan.ToStr(timeFormat);
            }
            else
            {
                Time_LocalizationText.gameObject.SetActive(false);
            }
        }

        private bool UpdateBtnEnable(Activity activity)
        {
            if (activity == null)
                return false;
            if (activity.State == Activity.EnumActivityState.Activiting)
            {
                Show();
                return true;
            }
            else
            {
                Hide();
                return false;
            }
        }

        private void ActivityManager_ActivityInit(Activity activity)
        {
            if (activity == ActivityGet)
            {
                InitActivity(activity);
                UpdateBtnEnable(activity);
            }
        }

        private void InitActivity(Activity activityIns)
        {
            if (activityIns != null)
            {
                comRedPoint.SetPoint(RedTreeNodeName.ACTIVITIESINDEPENDENTINS_LEAF, activityIns.ID.ToString());
                if (nameByActiviyName)
                {
                    Title_LocalizationText.text = activityIns.Name;
                }
            }
        }

        public void SetInfo(Func<Activity> getActivity, TargetView getUITarget)
        {
            this.getUITarget = getUITarget;
            this.getActivity = getActivity;
            InitActivity(ActivityGet);
        }
        private void OnClick()
        {
            var activityIns = ActivityGet;
            if (activityIns == null)
                return;
            if (activityIns.IsLookDisableRedPoint)
                GameDocument.Instance.ActivityManager.LookActivity(activityIns);
            TargetManager.GoToView(getUITarget);
        }
        protected override void OnDispose()
        {
            base.OnDispose();
            GameDocument.Instance.ActivityManager.ActivityInit -= ActivityManager_ActivityInit;
            EventManager.UnRegist(ETHotfix.HotfixEventId.MainViewUpdate, OnTimeUpdate);
        }
    }
}