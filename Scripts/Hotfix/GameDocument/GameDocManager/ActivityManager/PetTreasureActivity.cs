using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ETHotfix.GameManager.RankActivity;

namespace ETHotfix.GameManager
{
    public class PetTreasureRecord
    {
        public PetTreasureRecord(SC_HadesRewardsRecord msg)
        {
            SelfRecord = msg.PlayerIdx == GameDocument.Instance.PlayerManager.PlayerId;
            LuckyManName = msg.PlayerName;
            Consume = new RewardView(msg.Consume);
            Bonus = new RewardView(msg.Reward);
        }
        public bool SelfRecord { get; private set; }
        public RewardView Consume { get; private set; }
        public string LuckyManName { get; private set; }
        public RewardView Bonus { get; private set; }
    }
    public class PetTreasureActivity : Activity, IRequestableActivity
    {
        public List<GetWayMissionData> DailyMissionInfos { get => dailyMissionInfos; }
        private List<Mission> dailyMissions;
        private List<GetWayMissionData> dailyMissionInfos;

        public List<PetTreasureRecord> GetRecord()
        {
            return m_bingRecord.ToList();
        }
        //public event Action OnRecordMessageUpdated;

        //public event Action OnMissionUpdated;

        //public event Action<bool> OnEffectUpdated;
        private Stack<PetTreasureRecord> m_bingRecord = new Stack<PetTreasureRecord>();
        public override string Name => GameDocument.Instance.StrLib[821];
        private long activityId;
        public override long ID
        {
            get { return activityId; }
            protected set { activityId = value; }
        }

        public float minMultiple;
        public float maxMultiple;
        public int RemainTimes;
        public int AlreadyWorshipTimes;

        public Broadcast broadcast;
        public PetTreasureRecord SelfpetTreasureRecord;

        private bool initialization = false;

        private List<Reward> needShowReard = new List<Reward>();
        public async ETTask RequestServerData()
        {
            var response = await MessageSendHelper.CsClaimhadesinfo(new CS_ClaimHadesInfo() { ActivityId = ID });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }

        public void SetRewarList(List<Reward> rewards)
        {
            needShowReard = rewards;
        }

        /// <summary>
        /// 供奉
        /// </summary>
        public async void WorshipHads()
        {
            var response = await MessageSendHelper.CsWorshiphades(new CS_WorshipHades() { ActivityId = ID });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }


        public override void Init(ClientActivity activityData)
        {
            base.Init(activityData);
            ID = activityData.ActicityId;
        }

        public PetTreasureActivity(ClientActivity activityData) : base(activityData)
        {
            GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.PETTREASURENEW_LEAF);
            var hadesConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.HadesConfig>()["id"][1];
            dailyMissions = new List<Mission>();
            dailyMissionInfos = new List<GetWayMissionData>();
            foreach (var item in hadesConfig.dailymission)
            {
                var config = GameDocument.Instance.MissionManager.GetMissionByID(item);
                if (config != null)
                {
                    dailyMissions.Add(config);
                }
            }
            MessageDispatcher.AddListener(MessageId.SC_HadesRewardsRecord, OnNewMessageArrived);
            MessageDispatcher.AddListener(MessageId.SC_ClaimHadesInfo, OnHadesRewardsRecord);

        }

        public override void Reset()
        {
            MessageDispatcher.RemoveListener(MessageId.SC_HadesRewardsRecord, OnNewMessageArrived);
            MessageDispatcher.RemoveListener(MessageId.SC_ClaimHadesInfo, OnHadesRewardsRecord);
            initialization = false;
            needShowReard.Clear();
            AlreadyWorshipTimes = 0;
            minMultiple = 0;
            maxMultiple = 0;
            RemainTimes = 0;
            broadcast = null;
            SelfpetTreasureRecord = null;
            dailyMissionInfos.Clear();
            m_bingRecord.Clear();
            //OnRecordMessageUpdated = null;
            //OnMissionUpdated = null;
            //OnEffectUpdated = null;
        }


        private MultiKeyDictionary<HadesWorshipConfig> hadesWorshipConfig => GameDocument.Instance.ExcelLoader.GetExcelData<HadesWorshipConfig>();
        public RewardView GetConsumeByCount()
        {
            var count = AlreadyWorshipTimes + 1;
            var MaxCount = hadesWorshipConfig.Count();

            if (count < MaxCount)
            {
                var oneItem = hadesWorshipConfig["id"][count];

                maxMultiple = oneItem.returnrewards.Max(s => s[0]) * 1.0f / 100;
                minMultiple = oneItem.returnrewards.Min(s => s[0]) * 1.0f / 100;
                return new RewardView(oneItem.consume);
            }
            else
            {
                var oneItem = hadesWorshipConfig["id"][MaxCount];
                maxMultiple = oneItem.returnrewards.Max(s => s[0]) * 1.0f / 100;
                minMultiple = oneItem.returnrewards.Min(s => s[0]) * 1.0f / 100;
                return new RewardView(oneItem.consume);
            }
        }


        private void OnHadesRewardsRecord(object msgObj)
        {
            if (msgObj is SC_ClaimHadesInfo response)
            {
                RemainTimes = response.RemainTimes;
                AlreadyWorshipTimes = response.AlreadyWorshipTimes;

                if (initialization == false)
                {
                    foreach (Mission item in dailyMissions)
                    {
                        var info = response.MissionStatus.FirstOrDefault(s => s.CfgId == item.id);
                        if (info != null)
                        {
                            dailyMissionInfos.Add(new GetWayMissionData(item, info));
                        }
                        else
                        {
                            dailyMissionInfos.Add(new GetWayMissionData(item,new TargetMission() { CfgId=item.id, Progress= 0, Status= MissionStatusEnum.MseUnFinished }));
                        }
                    }
                    initialization = true;
                }
                else
                {

                    foreach (var item in response.MissionStatus)
                    {
                        var info = dailyMissionInfos.FirstOrDefault(s => s.missionID == item.CfgId);
                        if (info != null)
                        {
                            info.missionSt = item;
                        }
                    }

                }
                //OnMissionUpdated?.Invoke();
                EventManager.Dispatch(HotfixEventId.OnMissionUpdated);
                GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.PETTREASUREDO_LEAF);
                GameDocument.Instance.RedNoticeManager.UpdateNodeState(RedTreeNodeName.PETTREASUREGET_LEAF);
            }
        }

        private void OnNewMessageArrived(object msgObj)
        {
            if (msgObj is SC_HadesRewardsRecord msg)
            {
                var itemRecord = new PetTreasureRecord(msg);
                if (msg.NeedMarquee)
                {
                    var Temptext = string.Format(GameDocument.Instance.StrLib[696], $"<color=#FFE139>{itemRecord.Consume.Num}</color>{itemRecord.Consume.Name}");
                    var recordStr = $"{itemRecord.LuckyManName.SetColorByForamt("#3bff21")}{Temptext}<color=#FFE139>{itemRecord.Bonus.Num}</color>{itemRecord.Bonus.Name}";
                    var broadcastTemp = new Broadcast(1, recordStr);
                    broadcastTemp.broadcastType = CommonTools.BroadcastType.EMS_MainScene;

                    if (itemRecord.SelfRecord)
                    {
                        this.broadcast = broadcastTemp;
                    }
                    else
                    {
                        GameDocument.Instance.BroadcastManager.AddBroadCastTip(broadcastTemp);
                    }
                }
                if (itemRecord.SelfRecord)
                {
                    // OnEffectUpdated?.Invoke(msg.NeedMarquee);
                    EventManager.Dispatch(HotfixEventId.OnEffectUpdated, msg.NeedMarquee);
                    SelfpetTreasureRecord = itemRecord;
                    m_bingRecord.Push(itemRecord);
                }
                else
                {
                    m_bingRecord.Push(itemRecord);

                    // OnRecordMessageUpdated?.Invoke();
                    EventManager.Dispatch(HotfixEventId.OnRecordMessageUpdated);
                }
            }

        }


        public void RecordMessageUpdata()
        {
            if (broadcast != null)
            {
                GameDocument.Instance.BroadcastManager.AddBroadCastTip(broadcast);
                broadcast = null;
            }

            //if (SelfpetTreasureRecord != null)
            //{
            //    m_bingRecord.Push(SelfpetTreasureRecord);
            //}
            EventManager.Dispatch(HotfixEventId.OnRecordMessageUpdated);
            // OnRecordMessageUpdated?.Invoke();
            CommGetView.Invoke(needShowReard);
        }

        public async void ClaimActivityReward(int missionCfgId)
        {
            var response = await MessageSendHelper.CsClaimactivityreward(
                 new CS_ClaimActivityReward { ActivityId = ID, Index = missionCfgId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }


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
                EventManager.Dispatch(HotfixEventId.OnMissionUpdated);
            }
        }
    }
}