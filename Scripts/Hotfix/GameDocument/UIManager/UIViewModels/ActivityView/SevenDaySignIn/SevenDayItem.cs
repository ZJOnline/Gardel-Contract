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
    public partial class SevenDayItem : UIControllerBase, IUIPool<IActivityMission>
    {
        [UIFieldInit("bright")]
        public UnityEngine.UI.Image bright;
        [UIFieldInit("day")]
        public GameClass.UI.LocalizationImage day;
        [UIFieldInit("CommItem")]
        public ETHotfix.CommItem CommItem_CommItem;
        [UIFieldInit("CommItem")]
        public SimpleUIBehaviour CommItem_SimpleUIBehaviour;
        [UIFieldInit("Mask")]
        public UnityEngine.UI.Image Mask;
        [UIFieldInit("nameText")]
        public UnityEngine.UI.Text nameText;
        [UIFieldInit("SevenDayItem")]
        public UnityEngine.UI.Image SevenDayItem_Image;
        [UIFieldInit("SevenDayItem")]
        public ButtonEx SevenDayItem_ButtonEx;
        [UIFieldInit("raycast")]
        public SimpleRaycast raycast;
        [UIFieldInit("title")]
        public UnityEngine.UI.Text title;

        private IActivityMission info;

        string spriteName = "qrqd_tian{0}";
        public System.Action GetRewardAction;
        protected override void OnAwake()
        {
            SevenDayItem_ButtonEx.onClick.Add(OnGo);
        }

        public void OnGo()
        {
            OnRecve(info);
        }
        private async void OnRecve(IActivityMission obj)
        {
            if (info.State == MissionStatusEnum.MseFinished)
            {
                ActivityMission activityMission = (ActivityMission)obj;
                var response = await activityMission.ClaimRewardAsync();
                if (response.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    GetRewardAction?.Invoke();
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode_);
                }
            }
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

        private void UpdateView()
        {
            if (day != null)
            {
                string iconName = string.Format(spriteName, gameObject.transform.GetSiblingIndex() + 1);
                //Debug.Log("iconName==>>" + iconName);
                day.SetSprite(iconName);
            }
            switch (info.State)
            {
                case MissionStatusEnum.MseUnFinished:
                    bright.gameObject.SetActive(false);
                    Mask.gameObject.SetActive(false);
                    raycast.gameObject.SetActive(false);
                    break;
                case MissionStatusEnum.MseFinished:
                    bright.gameObject.SetActive(true);
                    Mask.gameObject.SetActive(false);
                    raycast.gameObject.SetActive(true);
                    break;
                case MissionStatusEnum.MseFinishedAndClaim:
                    bright.gameObject.SetActive(false);
                    Mask.gameObject.SetActive(true);
                    raycast.gameObject.SetActive(false);
                    break;
                case MissionStatusEnum.MseExpired:
                    raycast.gameObject.SetActive(false);
                    break;
            }
            if (info.State == MissionStatusEnum.MseFinishedAndClaim)
            {
                CommItem_CommItem.CloesEffect();
            }
            else
            {
                CommItem_CommItem.OpenEffectByActivity();
            }
            if (info.RewardList.Count > 0)
            {
                nameText.text = (info.RewardList[0].Name).SetNameByQuality(info.RewardList[0].Quality);
                CommItem_CommItem.SetRewardView(info.RewardList[0]);
            }
            else
            {
                nameText.text = string.Empty;
                //CommItem_CommItem.SetRewardView(info.RewardList[0]);
            }
            if (title != null)
                title.text = info.MissionDescrib;
        }

        public void PoolSetData(IActivityMission data)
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

        private void OnMissionDataUpdated()
        {
            UpdateView();
        }
    }
}