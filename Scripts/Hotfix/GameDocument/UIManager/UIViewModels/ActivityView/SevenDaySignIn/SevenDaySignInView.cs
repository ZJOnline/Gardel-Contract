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
    public partial class SevenDaySignInView : UIControllerBase
    {
        [UIFieldInit("gridLayout")]
        public UnityEngine.UI.GridLayoutGroup gridLayout_GridLayoutGroup;
        [UIFieldInit("gridLayout")]
        public ETHotfix.UIControlPool gridLayout_UIControlPool;
        [UIFieldInit("LastDayItem")]
        public CImage LastDayItem_Image;
        [UIFieldInit("LastDayItem")]
        public ETHotfix.SevenDayItem LastDayItem_SevenDayItem;
        [UIFieldInit("LastDayFloatInvoker")]
        public ETHotfix.RewardViewFloatInvoker LastDayFloatInvoker;
        [UIFieldInit("Lastday")]
        public GameClass.UI.LocalizationImage Lastday;



        /// 正常显示的任务
        /// </summary>
        List<IActivityMission> activityMissions = new List<IActivityMission>();
        /// <summary>
        /// 一个特殊的任务，单独显示
        /// </summary>
        IActivityMission specialMission;
        /// <summary>
        /// 分割天数
        /// </summary>
        const int SegmentationDay = 7;
        bool isAdvance = false;
        protected override void OnAwake()
        {
            LastDayItem_SevenDayItem.GetRewardAction = OnGetReward;
        }
        private void UpdateMissionList(GeneralActivity generalActivity)
        {
            List<IActivityMission> missionList = null;
            if (isAdvance)
            {
                missionList = generalActivity.MissionList.GetRange(SegmentationDay, SegmentationDay);
                Lastday.SetSprite(UISpriteLoader.SevenDaySignIn._qiandao_di14tian);
            }
            else
            {
                missionList = generalActivity.MissionList.GetRange(0, SegmentationDay);
                Lastday.SetSprite(UISpriteLoader.SevenDaySignIn._qiandao_di7tian);
            }

            activityMissions.Clear();
            activityMissions.AddRange(missionList);
            specialMission = activityMissions.Last();
            LastDayFloatInvoker.SetRewardView(specialMission.RewardList[0], true);
            activityMissions.Remove(specialMission);
            gridLayout_UIControlPool.UpdateList<IActivityMission, SevenDayItem>(activityMissions, (s) => s.GetRewardAction = OnGetReward);
            LastDayItem_SevenDayItem.PoolSetData(specialMission);
        }

        private void OnGetReward()
        {
            if (!isAdvance)
            {
                var activity = GameDocument.Instance.ActivityManager.SevenDayActivity;
                UpdateIsAdvance(activity);
                if (isAdvance)
                {
                    UpdateMissionList(activity);//当领完7天时，跳到显示14天
                }
            }

        }

        private void UpdateIsAdvance(GeneralActivity generalActivity)
        {
            isAdvance = true;
            //是否进入到了进阶模式（即领取了所有分割天数钱的奖励）
            for (int i = 0; i < SegmentationDay; i++)
            {
                if (generalActivity.MissionList[i].State != MissionStatusEnum.MseFinishedAndClaim)
                {
                    isAdvance = false;
                }
            }
        }

        private void UdateActivity(GeneralActivity generalActivity)
        {
            if (generalActivity == null)
            {
                return;
            }
            UpdateIsAdvance(generalActivity);
            UpdateMissionList(generalActivity);
        }

        public void SetData(GeneralActivity generalActivity)
        {
            UdateActivity(generalActivity);
        }
        protected override void OnShow()
        {
            SetData(GameDocument.Instance.ActivityManager.SevenDayActivity);
        }
        protected override void OnHide()
        {
        }
    }
}