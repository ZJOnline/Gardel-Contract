using ETModel;
using ETModel.Proto;
using Excel;
using ExcelModelBase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ETHotfix.GameManager.DailyMissionInfo;
using static ETHotfix.MistLootPack;

namespace ETHotfix.GameManager.MistRule
{
    public enum TowardEnum
    {
        LEFT = 1,
        DOWN = 2,
        RIGHT = 3,
        UP = 4,
    }

    public class MazeMissionListLoader : MissionLoader
    {
        public override event Action OnDataUpdated;
        public override async ETTask<ETHotfix.Proto.RetCode> ClaimReward(int iMissionId)
        {
            var response = await Proto.MessageSendHelper.CsClammazemissionreward(new ETHotfix.Proto.CS_ClamMazeMissionReward() { MissionId = iMissionId }, SessionType.GameServer, true);
            if (response.RetCode.RetCode_ == Proto.RetCodeEnum.RceSuccess)
            {
                var info = dailyMissionInfos.FirstOrDefault(s => s.MissionId == iMissionId);
                if (info != null)
                {
                    info.Status = Proto.MissionStatusEnum.MseFinishedAndClaim;
                    OnDataUpdated?.Invoke();
                    EventManager.Dispatch(HotfixEventId.MistMazeMissStateChanged);
                }
            }
         
            return response.RetCode;
        }
        public MazeMissionListLoader(List<DailyMissionInfo> dailyMissions)
        {
            dailyMissionInfos = dailyMissions;
        }
        public override void Sort()
        {
            dailyMissionInfos = dailyMissionInfos.OrderBy(s => s.GetWeight()).ToList();
        }

        public override void DoUpdate(object obj)
        {
            OnDataUpdated?.Invoke();
        }
    }
    public class MazeRule : MistRule
    {
        public override EnumMistRuleKind RuleType => EnumMistRuleKind.EmrkMaze;

        private Dictionary<int, TowardEnum> record = new Dictionary<int, TowardEnum>();
        public override int RuleName => 8801;
        public int LootPackTip => 8821;
        public override int HelpTip => 8866;

        public override int ExitTip => 8822;

        public MazeMissionListLoader mazeMissionListLoader;

        public int CollectCount;

        public DateTime NextRefreshTime = DateTime.MinValue;
        public Dictionary<int, TowardEnum> Record { get => record; }

        public Action TowardUpdate;
        public MultiKeyDictionary<MistMazeExpandConfig> MistMazeExpandConfig => GameDoc.ExcelLoader.GetExcelData<MistMazeExpandConfig>();

        List<DailyMissionInfo> dailyMissions = new List<DailyMissionInfo>();
        public override void Init()
        {
            mazeMissionListLoader = new MazeMissionListLoader(dailyMissions);
        }
        public override void Loaded() { }

        public override void Unloaded() { }

        public override async ETTask UpdateRequest()
        {
            await base.UpdateRequest();
            InitInfo();
        }
        public override void Reset()
        {
            base.Reset();
            Record.Clear();
            dailyMissions.Clear();
            CollectCount = 0;
            NextRefreshTime = DateTime.MinValue;
        }


        public MistMazeExpandConfig FindById(int id)
        {
            var config = MistMazeExpandConfig["id"][id];
            return config;
        }

        public LootCarryInfo GetLootItemByLevel(int level)
        {
            var allItems = LootPack.GetCarryInfos();
            foreach (var item in allItems)
            {
                var config = FindById(item.RewardId);
                if (config != null && config.level == level)
                {
                    return item;
                }
            }
            return null;
        }

        private void InitInfo()
        {
            MessageSendHelper.SendById(MessageId.CS_UpdateMistMazeRecord);
            ETHotfix.Proto.MessageSendHelper.SendById(ETHotfix.Proto.MessageId.CS_MistMazeActivityMission);
            MessageSendHelper.SendById(MessageId.CS_MazeItemCollectCount);
        }



        public async ETTask GetMazeNextRefreshTime()
        {
            if (GameDoc.ActivityManager.MistMazeActivity.State == Activity.EnumActivityState.Activiting)
            {
                if ((CommonTools.ServerTime - NextRefreshTime).TotalSeconds > 0)
                {
                    var response = await MessageSendHelper.CsMazenextrefreshtime(new CS_MazeNextRefreshTime());
                    NextRefreshTime = CommonTools.TimestampToDateTime(response.NextRefreshTime);
                }
            }
        }


        [MessageHandler(ETHotfix.Proto.MessageId.SC_MistMazeActivityMission)]
        private void OnReceiveMistMazeActivityMission(ETHotfix.Proto.SC_MistMazeActivityMission msg)
        {
            if (dailyMissions.Count == 0)
            {
                foreach (var item in GameDoc.GameConfig.mistmazeseasonmission)
                {
                    var targetMission = msg.MissionPro.FirstOrDefault(s => s.CfgId == item);
                    var mission = GameDocument.Instance.ExcelLoader.GetExcelData<Mission>()["id"][item];
                    if (mission != null)
                        dailyMissions.Add(new DailyMissionInfo(EnumMissionType.MistMazeMisson, mission, targetMission));
                }
            }
            else
            {
                foreach (var item in msg.MissionPro)
                {
                    var info = mazeMissionListLoader.dailyMissionInfos.FirstOrDefault(s => s.MissionId == item.CfgId);
                    if (info != null)
                    {
                        info.Progress = item.Progress;
                        info.Status = item.Status;
                    }
                }
                mazeMissionListLoader.DoUpdate(msg);
            }
            EventManager.Dispatch(HotfixEventId.MistMazeMissStateChanged);
        }


        [MessageHandler(ETModel.Proto.MessageId.SC_UpdateMistMazeRecord)]
        void OnReceiveUpdateMistBaseInfo(SC_UpdateMistMazeRecord msg)
        {
            Record.Clear();
            if (msg.MazeRecordData != null)
            {
                for (int i = 0; i < msg.MazeRecordData.Level.count; i++)
                {
                    if (!Record.ContainsKey(msg.MazeRecordData.Level[i]))
                    {
                        Record.Add(msg.MazeRecordData.Level[i], (TowardEnum)msg.MazeRecordData.Toward[i]);

                    }
                    else
                    {
                        Record[msg.MazeRecordData.Level[i]] = (TowardEnum)msg.MazeRecordData.Toward[i];
                    }
                }
            }
            if (msg.MazeRecordData.RecordRefreshed)
            {
                MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[8820], MessageBox.MessageBoxStyleFlag.BTN_OK);
            }
            EventManager.Dispatch(HotfixEventId.MistMazeTowardChanged);
        }


        [MessageHandler(ETModel.Proto.MessageId.SC_MazeItemCollectCount)]
        void OnReceiveMazeItemCollectCount(SC_MazeItemCollectCount msg)
        {
            CollectCount = msg.CollectCount;
            EventManager.Dispatch(HotfixEventId.MistMazeItemCollectTimesChanged);
        }
    }
}
