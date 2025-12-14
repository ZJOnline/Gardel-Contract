using ETHotfix;
using ETHotfix.Proto;
using Excel;
using ExcelModelBase;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix.GameManager
{

    public class GrowthTrackMissInfo : IPoint
    {

        private Mission mission;

        private TargetMission targetMission;

        private int missionId;

        private int growthTrackConfigId;

        private int growthTrackConfigType;
        public Mission Mission { get => mission; }
        public int MissionId { get => missionId; }
        public TargetMission TargetMission { get => targetMission; }
        public int GrowthTrackConfigId { get => growthTrackConfigId; }
        public int Progress { get { return targetMission != null ? targetMission.Progress : 0; } }
        public MissionStatusEnum Status { get { return targetMission != null ? targetMission.Status : MissionStatusEnum.MseUnFinished; } }

        public int GroupIndex { get => groupIndex; }

        public int Point { get => point; }

        public int GrowthTrackConfigType { get => growthTrackConfigType; }
        public bool IsScale { get => isScale; }
        public int FuctionName { get => fuctionName; }

        private int groupIndex;

        private bool isScale;

        private int point;

        private int fuctionName;
        public GrowthTrackMissInfo(int iGroupIndex, bool bScale, int iGrowthTrackConfigId, int iType, int iMissionId, Mission mMission)
        {
            groupIndex = iGroupIndex;
            growthTrackConfigId = iGrowthTrackConfigId;
            missionId = iMissionId;
            mission = mMission;
            targetMission = null;
            growthTrackConfigType = iType;
            isScale = bScale;
            fuctionName = 0;
            point = 0;
            if (mission.missiontype == (int)TargetTypeEnum.TeeFunctionUnlock)
            {
                var Config = GameDocument.Instance.PlayerManager.FindFuctionConfigById((EnumFunction)mission.addtion);
                if (Config != null)
                {
                    point = Config.unlockneed;
                    fuctionName = Config.functionname;
                }
                //point = index;
            }
            else
            {
                point = mission.targetcount;
            }
        }
        public void SetTargetMission(TargetMission target)
        {
            targetMission = target;
        }

    }

    public class GrowthTrackManager : GameDocManagerBase
    {
        public delegate void OnGrowthTrackUpdateHandle();
        public event OnGrowthTrackUpdateHandle OnGrowthTrackUpdate;

        private MultiKeyDictionary<GrowthTrack> growthTrackConfig => GameDoc.ExcelLoader.GetExcelData<GrowthTrack>();

        public List<GrowthTrackMissInfo> ShowMissInfos { get => showMissInfos; }
        public Dictionary<int, List<GrowthTrackMissInfo>> GrowthTrackMissInfoDic { get => growthTrackMissInfoDic; }
        public Dictionary<int, GrowthTrackMissInfo> GrowthTrackMissInfoBigReward { get => growthTrackMissInfoBigReward; }
        public List<GrowthTrackMissInfo> GrowthTrackMissInfos { get => growthTrackMissInfos; }

        private Dictionary<int, List<GrowthTrackMissInfo>> growthTrackMissInfoDic = new Dictionary<int, List<GrowthTrackMissInfo>>();


        private Dictionary<int, GrowthTrackMissInfo> growthTrackMissInfoBigReward = new Dictionary<int, GrowthTrackMissInfo>();

        private List<GrowthTrackMissInfo> growthTrackMissInfos = new List<GrowthTrackMissInfo>();

        private bool IsInit = false;

        List<GrowthTrackMissInfo> showMissInfos = new List<GrowthTrackMissInfo>();
        protected override void OnInit()
        {
            GameDoc.PlayerManager.OnLevelUpdate += PlayerManager_OnLevelUpdate;
          
            foreach (var item in growthTrackConfig.ToList())
            {
                var tempList2 = new List<GrowthTrackMissInfo>();
                foreach (var missonId in item.missionlist)
                {
                    bool isBigReward = missonId == item.missionlist[item.missionlist.Count - 1];
                    var info = new GrowthTrackMissInfo(tempList2.Count / item.groupnum, isBigReward, item.id, item.growthtracktype, missonId, GameDoc.MissionManager.GetMissionByID(missonId));
                    tempList2.Add(info);
                    growthTrackMissInfos.Add(info);
                    if (isBigReward) //大奖
                    {
                        growthTrackMissInfoBigReward[item.id] = info;
                    }
                }
                growthTrackMissInfoDic[item.id] = tempList2;
            }
        }

        private void PlayerManager_OnLevelUpdate()
        {
            if (IsInit == false)
            {
                ClaimGrowthTrack();
            }
        }

        public override void Reset()
        {
            IsInit = false;
            foreach (var item in growthTrackMissInfos)
            {
                item.SetTargetMission(null);
            }
            showMissInfos.Clear();
        }


        public GrowthTrack FindGrowthTrackConfigById(int id)
        {
            var config = growthTrackConfig["id"][id];
            return config;
        }



        public async void ClaimGrowthTrack()
        {
            if (!GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.GrowthTrack))
            {
                var response = await MessageSendHelper.CsClaimgrowthtrack(new CS_ClaimGrowthTrack());
                if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
                {
                    IsInit = true;
                    foreach (var item in response.Missions)
                    {
                        var info = growthTrackMissInfos.FirstOrDefault(s => s.MissionId == item.CfgId);
                        if (info != null)
                        {
                            info.SetTargetMission(item);
                        }
                    }
                    showMissInfos.Clear();
                    foreach (var item in response.CurMissionGroupIds)
                    {
                        if (growthTrackMissInfoBigReward.TryGetValue(item, out GrowthTrackMissInfo BigRewarInfo))
                        {
                            //if (BigRewarInfo.Status == MissionStatusEnum.MseFinished ||
                            //    BigRewarInfo.Status == MissionStatusEnum.MseUnFinished)
                            {
                                showMissInfos.Add(BigRewarInfo);
                            }
                        }
                    }
                    OnGrowthTrackUpdate?.Invoke();
                }
                else
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
            }
        }

        public async void ClaimGrowTrackReward(int missionId)
        {
            var response = await MessageSendHelper.CsClaimgrowtrackreward(new CS_ClaimGrowTrackReward() { MissionCfgId = missionId },SessionType.GameServer, true);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }




        [MessageHandler(MessageId.SC_RefreshGrowTrackProgress)]
        private void scRefreshGrowTrackProgress(SC_RefreshGrowTrackProgress response)
        {
            //当达到开放等级的时候客户端会主动请求一次成长轨迹数据，这个时候服务器也会推一次这个消息 
            if (IsInit)
            {

                foreach (var item in response.Missions)
                {
                    var info = growthTrackMissInfos.FirstOrDefault(s => s.MissionId == item.CfgId);
                    if (info != null)
                    {
                        info.SetTargetMission(item);
                    }
                }
                showMissInfos.Clear();
                foreach (var item in response.CurMissionGroupIds)
                {
                    if (growthTrackMissInfoBigReward.TryGetValue(item, out GrowthTrackMissInfo BigRewarInfo))
                    {
                        //if (BigRewarInfo.Status == MissionStatusEnum.MseFinished ||
                        //    BigRewarInfo.Status == MissionStatusEnum.MseUnFinished)
                        {
                            showMissInfos.Add(BigRewarInfo);
                        }
                    }
                }
                OnGrowthTrackUpdate?.Invoke();
            }

        }
    }
}