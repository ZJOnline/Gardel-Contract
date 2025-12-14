using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System.Collections.Generic;
using System.Linq;

namespace ETHotfix
{
    [UIViewModel("PetTreasureGetWayView", EnumUIType.Window)]
    public partial class PetTreasureGetWayView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => Hide());
        }

        protected override void OnShow()
        {
            //GameDocument.Instance.ActivityManager.PetTreasureActivity.OnMissionUpdated += OnMissionUpdated;
            EventManager.Regist(HotfixEventId.OnMissionUpdated, OnMissionUpdated);
        }

        protected override void OnHide()
        {
            //GameDocument.Instance.ActivityManager.PetTreasureActivity.OnMissionUpdated -= OnMissionUpdated;
            EventManager.UnRegist(HotfixEventId.OnMissionUpdated, OnMissionUpdated);
        }

        private void OnMissionUpdated()
        {
            SetData(GameDocument.Instance.ActivityManager.PetTreasureActivity.DailyMissionInfos);
        }

        public void SetData(List<GetWayMissionData> getWayMissionDatas)
        {
            var infos = getWayMissionDatas.OrderBy(s =>
            {
                if (s.missionSt != null)
                {
                    switch (s.missionSt.Status)
                    {
                        case MissionStatusEnum.MseUnFinished:
                            return 1000;
                        case MissionStatusEnum.MseFinished:
                            return 100;
                        case MissionStatusEnum.MseFinishedAndClaim:
                            return 2000;
                        case MissionStatusEnum.MseExpired:
                            return 10000;
                    }
                }
                return 10000;
            }).ToList();
            ScrollView_LoopListView.UpdateList<GetWayMissionData, GetWayViewItem>(this, infos, (item) =>
            {
                item.action = ReceiveAction;
            });
        }
        private void ReceiveAction(GetWayMissionData getWayMission)
        {
            if (getWayMission.missionType == MissionType.Mission)
            {
                GameDocument.Instance.ActivityManager.PetTreasureActivity.ClaimActivityReward(getWayMission.missionCfg.id);
            }
        }

    }
}
