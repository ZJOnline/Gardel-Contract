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
    [UIViewModel("GetWayView", EnumUIType.Window)]
    public partial class GetWayView : UIViewModelBase
    {
        private List<GetWayMissionData> Curlist;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
        }

        protected override void OnShow()
        {
            GameDocument.Instance.PetTurntableManager.MissionUpdate += ddddd;
        }


        protected override void OnHide()
        {
            GameDocument.Instance.PetTurntableManager.MissionUpdate -= ddddd;
        }

        private void ddddd()
        {
            Curlist = Curlist.OrderBy(s =>
             {
                 if (s.missionSt != null)
                 {
                     switch (s.missionSt.Status)
                     {
                         case MissionStatusEnum.MseUnFinished:
                             return 10;
                         case MissionStatusEnum.MseFinished:
                             return 1;
                         case MissionStatusEnum.MseFinishedAndClaim:
                             return 20;
                         case MissionStatusEnum.MseExpired:
                             return 100;
                     }
                 }
                 return 5;
             }).ToList();
            ScrollView_LoopListView.UpdateList<GetWayMissionData, GetWayViewItem>(this, Curlist, (item) =>
            {
                item.action = ReceiveAction;
            });
        }
        public void SetData(RewardView rewardView, List<GetWayMissionData> list)
        {
            CommItem.SetData(rewardView);
            Name.text = rewardView.Name;
            Desc.text = rewardView.Desc;
            Curlist = list;

            ddddd();

        }

        private void ReceiveAction(GetWayMissionData getWayMission)
        {
            if (getWayMission.missionType == MissionType.Mission)
            {
                GameDocument.Instance.PetTurntableManager.ClaimActivityReward(getWayMission.missionCfg.id);
            }
            else if (getWayMission.missionType == MissionType.CustomRechargeMission)
            {
                GameDocument.Instance.PetTurntableManager.ClaimdemonDescendsRechargeReward(getWayMission.rechargeinfo.CanClaimItemCount);
            }

        }
    }
}
