using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using GameClass;
using ETHotfix.GameManager;
using GPCommon;
using ETHotfix.Proto;

namespace ETHotfix
{
    public class ActivityView_EnemyIntrusionPage : UIControllerBase
    {
        [UIFieldInit("lockTxt")]
        public Text lockTxt;
        [UIFieldInit("lockFlag")]
        public GameObject lockFlag;
        [UIFieldInit("CycleLabel")]
        public Text CycleLabel;
        [UIFieldInit("RemainLabel")]
        public Text RemainLabel;
        [UIFieldInit("CycleLabelNode")]
        public GameObject CycleLabelNode;
        [UIFieldInit("RemainLabelNode")]
        public GameObject RemainLabelNode;
        [UIFieldInit("EnemyActivity")]
        public Button ClickButton;
        [UIFieldInit("DisableMask")]
        public GameObject DisableMask;
        [UIFieldInit("RewardShower")]
        public ActivityView_RewardShowList RewardShower;

        [UISerializable]
        public int TargetActivityType;

        private GPCommon.Timer timeUiUpdateTimer;

        public Activity TargetActivity
        {
            get
            {
                if (TargetActivityType == 1)
                    return GameDocument.Instance.ActivityManager.EnemyIntrusionActivity;
                else if (TargetActivityType == 2)
                    return GameDocument.Instance.ActivityManager.PointInstanceActivity;

                return null;
            }
        }

        protected override void OnAwake()
        {
            ClickButton.onClick.Add(OnClickButton);
        }

        private void OnClickButton()
        {
            if (TargetActivityType == 1)
            {
                if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.NewForeignInvasion))
                {
                    CommonTools.FunctionUnLcokTips(EnumFunction.NewForeignInvasion);
                    return;
                }

                (TargetActivity as EnemyIntrusionActivity)?.EnterActivity();
            }
            else if (TargetActivityType == 2)
            {
                if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PointCopy))
                {
                    CommonTools.FunctionUnLcokTips(EnumFunction.PointCopy);
                    return;
                }
                (TargetActivity as PointInstanceActivity)?.OpenActivity();
            }
        }

        protected override void OnShow()
        {
            if (TargetActivity == null)
            { Hide(); return; }

            DisableMask.gameObject.SetActive(TargetActivity.State != GameManager.Activity.EnumActivityState.Activiting);
            UpdateLockUI();
            UpdateActivityTimeUI();

            timeUiUpdateTimer?.TryKill();
            timeUiUpdateTimer = GPCommon.Timer.EndlessRepeat(1, UpdateActivityTimeUI);

            if (TargetActivity is IShowRewardActivity rewardActivity)
            {
                RewardShower.SetReward(rewardActivity.ShowRewardList);
            }
               
        }

        protected override void OnHide()
        {
            timeUiUpdateTimer?.TryKill();
            timeUiUpdateTimer = null;
        }

        private void UpdateActivityTimeUI()
        {
            bool isActiviting = TargetActivity.State == GameManager.Activity.EnumActivityState.Activiting;
            CycleLabelNode.SetActive(!isActiviting);
            RemainLabelNode.SetActive(isActiviting);
            if (isActiviting)
                RemainLabel.text = TargetActivity.GetStateRelativeTimeSpan().ToAutoDayOrHMS();
            else
            {
                var time = TargetActivity.GetActivityTimeDescribe();
                CycleLabel.text = string.Format(GameDocument.Instance.StrLib[2203], time.cycleTip, time.timeRange);
            }
        }

        void UpdateLockUI()
        {
            if (TargetActivity is EnemyIntrusionActivity)
            {
                if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.NewForeignInvasion)==false) lockFlag.gameObject.SetActive(false);
                else
                {
                    lockFlag.gameObject.SetActive(true);
                    lockTxt.text = CommonTools.GetFunctionUnLcokTip(EnumFunction.NewForeignInvasion);
                }
            }
            if (TargetActivity is PointInstanceActivity)
            {
                if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.PointCopy) == false) lockFlag.gameObject.SetActive(false);
                else
                {
                    lockFlag.gameObject.SetActive(true);
                    lockTxt.text = CommonTools.GetFunctionUnLcokTip(EnumFunction.PointCopy);
                }
            }
        }
    }
}
