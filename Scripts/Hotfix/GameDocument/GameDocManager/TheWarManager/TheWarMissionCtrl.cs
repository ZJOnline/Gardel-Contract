using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel.Proto;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MessageId = ETHotfix.Proto.MessageId;
using MessageSendHelper = ETHotfix.Proto.MessageSendHelper;

namespace ETHotfix
{

    public class TheWarMissionDetails
    {
        private int missionId;
        private int progress;
        private TheWarTargetConfig missionConfig;
        private MissionStatusEnum status;
        public TheWarMissionDetails(WarSeasonMission theWarMissionInfo)
        {
            missionId = theWarMissionInfo.WarTask.CfgId;
            progress = theWarMissionInfo.WarTask.Progress;
            var missionConf = GameDocument.Instance.ExcelLoader.GetExcelData<TheWarTargetConfig>()["id"][theWarMissionInfo.WarTask.CfgId];
            if (missionConf != null)
            {
                missionConfig = missionConf;
            }
            status = theWarMissionInfo.Status;
        }
        public MissionStatusEnum Status { get => status; }
        public int MissionId { get => missionId; }
        public int Progress { get => progress; }
        public TheWarTargetConfig MissionConfig { get => missionConfig; }
        public List<RewardView> RewardViews
        {
            get
            {
                List<RewardView> res = new List<RewardView>();
                if (missionConfig != null)
                {
                    res.AddRange(CommonTools.GetRewardView(missionConfig.finishnormalreward));
                    foreach (var info in missionConfig.finishwarreward)
                    {
                        WarReward reward = new WarReward { RewardType = (TheWarResourceType)info[0], RewardId = info[1], RewardCount = info[2] };
                        res.Add(new RewardView(reward));
                    }
                }
                return res;
            }
        }

        public void UpdateProgress(int iProgress, MissionStatusEnum status)
        {
            progress = iProgress;
            this.status = status;
        }
    }

    public class TheWarMissionCtrl
    {
        private TheWarMissionDetails theWarMissionDetails;
        public TheWarMissionDetails CurMissionDetails { get => theWarMissionDetails; }

        public delegate void OnTheWarMissionUpdateHandle();
        public event OnTheWarMissionUpdateHandle OnTheWarMissionUpdate;
        public TheWarMissionCtrl(WarSeasonMission theWarMissionInfo)
        {
            theWarMissionDetails = null;
            if (theWarMissionInfo != null)
            {
                theWarMissionDetails = new TheWarMissionDetails(theWarMissionInfo);
            }
            _initMessageHandle();
        }
        private void _initMessageHandle()
        {
            MessageDispatcher.AddListener(MessageId.SC_UpdateTheWarMission, OnReceivedUpdateTheWarMissionMsg);
        }

        private void OnReceivedUpdateTheWarMissionMsg(object obj_msg)
        {
            if (obj_msg is SC_UpdateTheWarMission msg)
            {
                if (theWarMissionDetails != null)
                {
                    if (msg.CurMission != null && theWarMissionDetails.MissionId != msg.CurMission.WarTask.CfgId)
                    {
                        theWarMissionDetails = new TheWarMissionDetails(msg.CurMission);
                    }
                    else if (msg.CurMission != null && theWarMissionDetails.MissionId == msg.CurMission.WarTask.CfgId)
                    {
                        theWarMissionDetails.UpdateProgress(msg.CurMission.WarTask.Progress, msg.CurMission.Status);
                    }
                    else
                    {
                        theWarMissionDetails = null;
                    }
                    OnTheWarMissionUpdate?.Invoke();
                }
            }
        }

        public async void ClaimTheWarMissionReward()
        {
            var response = await MessageSendHelper.CsClaimthewarmissionreward(new CS_ClaimTheWarMissionReward());
            if (response.RetCode != TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);

            }
            else
            {

            }
        }

        public void Dispose()
        {
            MessageDispatcher.RemoveListener(MessageId.SC_UpdateTheWarMission, OnReceivedUpdateTheWarMissionMsg);
        }
    }
}
