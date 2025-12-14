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
    [UIViewModel("ArenaMissionView", EnumUIType.Window)]
    public partial class ArenaMissionView : UIViewModelBase
    {
        ArenaManager manager;
        ArenaMissionType type = 0;
        Dictionary<ArenaMissionType, List<ArenaMissonData>> orderDic = new Dictionary<ArenaMissionType, List<ArenaMissonData>>();
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(Hide);
            manager = GameDocument.Instance.ArenaManager;
            DayToggle_Toggle.onValueChanged.Add(OnDayToggle);
            RankToggle_Toggle.onValueChanged.Add(OnRankToggle);

        }
        private void SetDefaultType(ArenaMissionType missionType)
        {
            switch (missionType)
            {
                case ArenaMissionType.Daily:
                    DayToggle_Toggle.isOn = true;
                    RankToggle_Toggle.isOn = false;
                    break;
                case ArenaMissionType.Challenge:
                    DayToggle_Toggle.isOn = false;
                    RankToggle_Toggle.isOn = true;
                    break;
            }
        }
        private void OnDayToggle(bool obj)
        {
            if (obj)
            {
                type = ArenaMissionType.Daily;
                UpdateView();
            }
        }

        private void OnRankToggle(bool obj)
        {
            if (obj)
            {
                type = ArenaMissionType.Challenge;
                UpdateView();
            }
        }


        protected override void OnShow()
        {
            SetDefaultType(ArenaMissionType.Daily);
            manager.MissionUpdate += Manager_MissionUpdate;
            Manager_MissionUpdate();
        }


        protected override void OnHide()
        {
            manager.MissionUpdate -= Manager_MissionUpdate;
        }

        private void Manager_MissionUpdate()
        {
            orderDic.Clear();
            foreach (var keyValue in manager.MissionDatas)
            {
                var orderList = keyValue.Value.OrderBy((it) =>
                 {
                     switch (it.Statue)
                     {
                         case MissionStatusEnum.MseExpired:
                             return 3;
                         case MissionStatusEnum.MseUnFinished:
                             return 2;
                         case MissionStatusEnum.MseFinished:
                             return 1;
                         case MissionStatusEnum.MseFinishedAndClaim:
                             return 4;
                     }
                     return default;
                 }).ToList();
                orderDic.Add(keyValue.Key, orderList);
            }
            UpdateView();
        }

        private void UpdateView()
        {
            tip.gameObject.SetActive(type == ArenaMissionType.Challenge);
            scrollView_LoopListView.UpdateList<ArenaMissonData, ArenaMissionItem>(this, orderDic[type], (s) => s.ReceiveAction = OnReceiveMission);
        }
        private async void OnReceiveMission(ArenaMissonData obj)
        {
            await manager.ReqClaimArenaMissionReward(obj.Mission.id);

        }

    }
}