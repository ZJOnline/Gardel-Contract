using ETHotfix.Proto;
using ETModel;
using Excel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace ETHotfix.GameManager
{
    public enum MissionType
    {
        Mission,
        CustomRechargeMission,
        CustomBuyMission
    }
    public class GetWayMissionData
    {
        public int missionID;
        public Mission missionCfg;
        public TargetMission missionSt;
        public MissionType missionType;


        public DemonDescendsRechargeInfo rechargeinfo;
        public int NeedCountNum;

        public int BuyCount;
        public int MaxBuyCount;
        public GetWayMissionData(Mission Cfg, TargetMission targetMission)
        {
            missionID = Cfg.id;
            missionSt = targetMission;
            missionCfg = Cfg;
            missionType = MissionType.Mission;

            if (missionSt == null)
            {
                missionSt = new TargetMission() { CfgId = missionID, Progress = 0, Status = MissionStatusEnum.MseUnFinished };
            }
        }

        public GetWayMissionData(MissionType missionType, int needCoust, DemonDescendsRechargeInfo demonDescendsRechargeInfo)
        {
            this.missionType = missionType;
            NeedCountNum = needCoust;
            rechargeinfo = demonDescendsRechargeInfo;
        }

        public GetWayMissionData(MissionType missionType, int BuyCount, int MaxBuyCount)
        {
            this.missionType = missionType;
            this.BuyCount = BuyCount;
            this.MaxBuyCount = MaxBuyCount;
        }
    }

    public class PetTurntableRecord
    {
        public PetTurntableRecord(SC_DemonDescendsRewardRecord msg)
        {
            LuckyManName = msg.PlayerName;
            Bonus = new List<RewardView>();
            foreach (var reward in msg.Rewards)
                Bonus.Add(new RewardView(reward));
        }
        public string LuckyManName { get; private set; }
        public List<RewardView> Bonus { get; private set; }
    }

    public partial class PetTurntableManager : GameDocManagerBase
    {
        public const int CustomRechargeMissionId = -1;
        public const int CustomBuyMissionId = -2;
        public event Action OnRecordMessageUpdated;
        public Action MissionUpdate;
        public Action PetTurntableInit;
        public DemonDescendsConfig Paramconfig;
        private Stack<PetTurntableRecord> m_bingRecord = new Stack<PetTurntableRecord>();
        /// <summary> 最先获得的在最上面 </summary>
        public List<PetTurntableRecord> GetBingoRecord()
        {
            return m_bingRecord.ToList();
        }

        private List<Mission> dailyMissions;
        private List<GetWayMissionData> dailyMissionInfos;

        private int alreadyBugCount;
        public int AlreadyBugCount { get => alreadyBugCount; }

        public DemonDescendsRechargeInfo RechargeInfo { get => demonDescendsRechargeInfo; }
        public DemonDescendsRechargeInfo demonDescendsRechargeInfo;
        public List<GetWayMissionData> DailyMissionInfos { get => dailyMissionInfos; }
        protected override void OnInit()
        {
            dailyMissionInfos = new List<GetWayMissionData>();
            Paramconfig = GameDocument.Instance.ExcelLoader.GetExcelData<DemonDescendsConfig>()["id"][1];
            dailyMissions = new List<Mission>();
            foreach (var item in Paramconfig.dailymission)
            {
                var config = GameDoc.MissionManager.GetMissionByID(item);
                if (config != null)
                {
                    dailyMissions.Add(config);
                }
            }
        }

        public override void Reset()
        {
            initialization = false;
            alreadyBugCount = 0;
            m_bingRecord.Clear();
            dailyMissionInfos.Clear();
            demonDescendsRechargeInfo = null;
        }

        private bool initialization = false;
        public async ETTask ClaimPetTurntableData()
        {
            var response = await MessageSendHelper.CsClaimdemondescendsinfo(new CS_ClaimDemonDescendsInfo() { ActivityId = GameDoc.ActivityManager.PetTurntableActivity.ID });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        /// <summary>
        /// 抽奖
        /// </summary>
        /// <param name="isTen"></param>
        public async void Drawdemondescends(bool isTen = false)
        {
            var response = await MessageSendHelper.CsDrawdemondescends(new CS_DrawDemonDescends() { ActivityId = GameDoc.ActivityManager.PetTurntableActivity.ID, DrawCount = isTen ? 10 : 1 });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {


            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        /// <summary>
        /// 购买道具
        /// </summary>
        /// <param name="buyCount"></param>
        public async void Buydemondescendsitem(int buyCount)
        {

            var response = await MessageSendHelper.CsBuydemondescendsitem(new CS_BuyDemonDescendsItem() { ActivityId = GameDoc.ActivityManager.PetTurntableActivity.ID, BuyCount = buyCount });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {




            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }

        public async void ClaimdemonDescendsRechargeReward(int buyCount)
        {
            var response = await MessageSendHelper.CsClaimdemondescendsrechargereward(new CS_ClaimDemonDescendsRechargeReward() { ActivityId = GameDoc.ActivityManager.PetTurntableActivity.ID });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {


            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }


        public async void ClaimActivityReward(int missionCfgId)
        {
            var response = await MessageSendHelper.CsClaimactivityreward(
                 new CS_ClaimActivityReward { ActivityId = GameDoc.ActivityManager.PetTurntableActivity.ID, Index = missionCfgId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }


        }

        //记录
        [MessageHandler(MessageId.SC_DemonDescendsRewardRecord)]
        void DemonDescendsRewardRecord(SC_DemonDescendsRewardRecord response)
        {
            var record = new PetTurntableRecord(response);
            m_bingRecord.Push(record);


            StringBuilder sb = new StringBuilder();
            foreach (var reward in record.Bonus)
            {
                sb.Append($"{reward.Name}x{reward.Num},".SetColor(reward.Quality.GetQualityColor()));
            }
            var recordStr = $"{record.LuckyManName.SetColorByForamt("#3bff21")}{GameDocument.Instance.StrLib[494]}{sb.ToString().TrimEnd()}";
            //以跑马灯形式展示
            var broadcast = new Broadcast(1, recordStr);
            broadcast.broadcastType = CommonTools.BroadcastType.EMS_MainScene;
            GameDocument.Instance.BroadcastManager.AddBroadCastTip(broadcast);
            OnRecordMessageUpdated?.Invoke();
        }

        [MessageHandler(MessageId.SC_ClaimDemonDescendsInfo)]

        void ClaimDemonDescendsInfo(SC_ClaimDemonDescendsInfo response)
        {
            if (GameDoc.ActivityManager.PetTurntableActivity != null)
            {
                GameDoc.ActivityManager.PetTurntableActivity.MyRankValue = response.Score;
            }
            alreadyBugCount = response.AlreadyBugCount;
            demonDescendsRechargeInfo = response.Recharge;
            if (initialization == false)
            {
                dailyMissionInfos.Clear();
                dailyMissionInfos.Add(new GetWayMissionData(MissionType.CustomRechargeMission, Paramconfig.rechargerewardneedcoupon, response.Recharge));
                dailyMissionInfos.Add(new GetWayMissionData(MissionType.CustomBuyMission, response.AlreadyBugCount, Paramconfig.buyupperlimit));

                foreach (Mission item in dailyMissions)
                {
                    var info = response.DailyMissionPro.FirstOrDefault(s => s.CfgId == item.id);
                    dailyMissionInfos.Add(new GetWayMissionData(item, info));
                }
                PetTurntableInit?.Invoke();
                initialization = true;
            }
            else
            {
                foreach (var item in response.DailyMissionPro)
                {
                    var info = dailyMissionInfos.FirstOrDefault(s => s.missionID == item.CfgId);
                    if (info != null)
                    {
                        info.missionSt = item;
                    }
                }
                var info3 = dailyMissionInfos.FirstOrDefault(s => s.missionType == MissionType.CustomRechargeMission);
                if (info3 != null)
                {
                    info3.rechargeinfo = response.Recharge;
                }

                var info2 = dailyMissionInfos.FirstOrDefault(s => s.missionType == MissionType.CustomBuyMission);
                if (info2 != null)
                {
                    info2.BuyCount = response.AlreadyBugCount;
                }

            }

            MissionUpdate?.Invoke();
        }


        public void RestMissInfo()
        {
            if (dailyMissionInfos != null)
            {
                foreach (var item in dailyMissionInfos)
                {
                    if (item.missionType == MissionType.Mission)
                    {
                        item.missionSt.Progress = 0;
                        item.missionSt.Status = MissionStatusEnum.MseUnFinished;
                    }
                }
                MissionUpdate?.Invoke();
            }
        }
    }

}

