using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using UnityEngine.UI;
using System.Linq;
using System;
using ETHotfix.Proto;

namespace ETHotfix
{
    [UIViewModel("MissionView", EnumUIType.Window)]
    public partial class MissionView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Close.onClick.Add(() => { Hide(); });
            ListToggle_Toggle.onValueChanged.Add(isOn =>
            {
                if (isOn)
                {
                    OnToggleValueChanged(ListToggle_Toggle);
                }
            });
            AppToggle_Toggle.onValueChanged.Add(isOn =>
            {
                if (isOn)
                {
                    OnToggleValueChanged(AppToggle_Toggle);
                }
            });

            Btn_FeatButton_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<FeatView>();
            });
        }

        private void OnToggleValueChanged(Toggle toggle)
        {
            ScrollView_LoopListView.gameObject.SetActive(toggle == ListToggle_Toggle);
            DailyLabel.gameObject.SetActive(toggle == ListToggle_Toggle);
            AchLabel.gameObject.SetActive(toggle == AppToggle_Toggle);
            ListToggleLabel.gameObject.SetActive(toggle != ListToggle_Toggle);
            AppToggleLabel.gameObject.SetActive(toggle != AppToggle_Toggle);
            AchScrollView_LoopListView.gameObject.SetActive(toggle == AppToggle_Toggle);
            if (toggle == ListToggle_Toggle)
            {
                Title_LocalizationText.text = GameDocument.Instance.StrLib[1001];
                MissionManager_OnDailyMissionUpdate();

            }
            else
            {
                Title_LocalizationText.text = GameDocument.Instance.StrLib[1002];
                MissionManager_OnAchievementUpdate();
            }

        }
        protected override void OnShow()
        {
            ListToggle_Toggle.isOn = true;
            OnToggleValueChanged(ListToggle_Toggle);
            UpdateFeatValue();
            GameDocument.Instance.MissionManager.OnDailyMissionUpdate += MissionManager_OnDailyMissionUpdate;
            GameDocument.Instance.MissionManager.OnAchievementUpdate += MissionManager_OnAchievementUpdate;
            GameDocument.Instance.FeatManager.OnFeatBonusDataChanged += UpdateFeatValue;
        }

        void UpdateFeatValue()
        {
            FeatInfo featInfo = null;
            GameDocument.Instance.FeatManager.FeatInfoDic.TryGetValue(0,out featInfo);
            FeatValue_Text.text = featInfo!=null? featInfo.CurrentFeatValue.ToString():0.ToString();
        }

        private void MissionManager_OnAchievementUpdate()
        {
            // var infos = GameDocument.Instance.MissionManager.TargetMissions.GroupBy((it)=>it.achievementConfig.type).ToDictionary((it)=>it.Key,(r)=>r.ToList());
            //var infos = GameDocument.Instance.MissionManager.TargetMissions.OrderBy(s => GetWeight(s) + s.UnLevel * 10 + s.achievementConfig.id).ToList();
            var infos = GameDocument.Instance.MissionManager.TargetMissions.OrderBy(s => GetWeight(s) + s.achievementConfig.id).ToList();

            AchScrollView_LoopListView.UpdateList<AchievementInfo, AchievementItem>(this, infos, (item) =>
            {
                item.action = OnClickAchievementItem;
                item.goaction = OnGoAchievementItem;
            });
        }
        private void OnClickAchievementItem(AchievementItem item)
        {
            GameDocument.Instance.MissionManager.ClaimAchievementReward(item.info.achievementConfig.id, item.info.CurIndex);

        }

        private void OnGoAchievementItem(AchievementItem item)
        {
            GameDocument.Instance.MissionManager.MissionGo((TargetTypeEnum)item.info.achievementConfig.type, () => { Hide(); });

        }
        private void MissionManager_OnDailyMissionUpdate()
        {
            var infos = GameDocument.Instance.MissionManager.DailyMissionInfos.OrderBy(s => s.GetWeight()).ToList();
            ScrollView_LoopListView.UpdateList<DailyMissionInfo, MissionViewItem>(this, infos, (item) =>
             {
                 item.action = OnClickMissionItem;
                 item.goaction = OnClickMissionItemGo;
             });
        }
        private void OnClickMissionItemGo(DailyMissionInfo info)
        {
            GameDocument.Instance.MissionManager.MissionGo(info.MissionTargetType, () => { Hide(); });
        }


        private int GetWeight(AchievementInfo s)
        {
            switch (s.Status)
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


        private void OnClickMissionItem(DailyMissionInfo info)
        {
            if (info.MissionType == DailyMissionInfo.EnumMissionType.DailyMission)
                GameDocument.Instance.MissionManager.ClaimDailyMissionReward(info.MissionId);

        }
        protected override void OnHide()
        {
            GameDocument.Instance.MissionManager.OnDailyMissionUpdate -= MissionManager_OnDailyMissionUpdate;
            GameDocument.Instance.MissionManager.OnAchievementUpdate -= MissionManager_OnAchievementUpdate;
            GameDocument.Instance.FeatManager.OnFeatBonusDataChanged -= UpdateFeatValue;
        }
    }
}
