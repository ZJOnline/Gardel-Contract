using ETModel;
using ETModel.Proto;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETHotfix.GameManager.MistRule
{
    public class GhostBusterHistoryRecord
    {
        public int RankIndex;
        public DateTime DateTime;
        public long Score;
    }

    public class GhostBusterRule : MistRule
    {
        public override EnumMistRuleKind RuleType => EnumMistRuleKind.EmrkGhostBuster;

        public override void Init() { }

        public override int RuleName => 4211;

        public override int HelpTip => 4211;
        /// <summary> 每日免费进入次数最大值 </summary>
        public int DailyFreeEntryCountMax => GameDoc.PlayerManager.VipAddition.ghostbusterfreecount;

        private GhostBusterRoomState curRoomState;

        private long curStateEndTime;
        public GhostBusterRoomState CurRoomState { get => curRoomState; set => curRoomState = value; }
        public long CurStateEndTime { get => curStateEndTime; set => curStateEndTime = value; }
        public List<GhostBusterHistoryRecord> GhostBusterHistoryRecords { get => ghostBusterHistoryRecords; }

        public List<GhostBusterRankData> GhostBusterRankDatas { get => ghostBusterRankDatas; }
        private List<GhostBusterRankData> ghostBusterRankDatas = new List<GhostBusterRankData>();

        public GhostBusterHistoryRecord MyBestRecords { get => myBestRecords; }
        public List<int> GhostCountType { get => ghostCountDataDict.Keys.ToList(); }
        public int GhoseTotalScore { get => ghoseTotalScore; }

        private int ghoseTotalScore;
        /// <summary> 当前玩法鬼怪的数量 </summary>
        private Dictionary<int, int> ghostCountDataDict = new Dictionary<int, int>();

        private List<GhostBusterHistoryRecord> ghostBusterHistoryRecords = new List<GhostBusterHistoryRecord>();
        private GhostBusterHistoryRecord myBestRecords = null;

        public List<MistGhostRankReward> RewardConfigs { get; private set; }
        public override void Loaded()
        {
            InitInfo();
            RewardConfigs= GameDocument.Instance.ExcelLoader.GetExcelData<MistGhostRankReward>().ToList();
        }

        public override void Unloaded()
        {
            ghostCountDataDict.Clear();

        }

        public override async ETTask UpdateRequest()
        {
            await base.UpdateRequest();
            MessageSendHelper.SendById(MessageId.CS_GhostBusterTotalScore);
        }

        public override void Reset()
        {
            base.Reset();
            ghostBusterHistoryRecords.Clear();
            myBestRecords = null;
        }


        public void InitInfo()
        {
            MessageSendHelper.SendById(MessageId.CS_GhostBusterRankData);
            MessageSendHelper.SendById(MessageId.CS_GhostBusterGhostCount);
        }

        public int GetGhostNumberByType(int ghostType)
        {
            ghostCountDataDict.TryGetValue(ghostType, out int value);
            return value;
        }


        public async void Stopmatchghostbuster()
        {
            var response = await MessageSendHelper.CsStopmatchghostbuster(new CS_StopMatchGhostBuster(), SessionType.GameServer, true);
            if (response.RetCode == MistRetCode.MrcSuccess)
            {

            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }


        public void CSLoadGhostBusterFinish()
        {
            MessageSendHelper.SendById(MessageId.CS_LoadGhostBusterFinish);
        }


        [MessageHandler(MessageId.SC_StartMatchGhostBuster)]
        private void scStartMatchGhostBuster(SC_StartMatchGhostBuster msg)
        {
            GameDoc.UIManager.ShowUI<MatchPlayerView>().SetData(msg.StartMatchTime);
        }

        [MessageHandler(MessageId.SC_GhostBusterMatchInfo)]
        private async void scGhostBusterMatchInfo(SC_GhostBusterMatchInfo msg)
        {
            var view = GameDoc.UIManager.GetUIViewModel<MatchPlayerView>();
            if (view != null && view.UIState == UIObject.EnumViewState.Shown)
            {
                view.SetEnd();
            }
            await Awaiters.Seconds(1f);
            GameDoc.MistBattleManager.GhostBusterRuleRoomInfo(msg.RoomInfo);
            for (int i = 0; i < msg.RoomInfo.PlayerInfoList.count; i++)
            {
                if (msg.RoomInfo.PlayerInfoList[i] != null)
                {
                    ghostBusterRankDatas.Add(new GhostBusterRankData() { Exited = false, PlayerInfo = msg.RoomInfo.PlayerInfoList[i], Rank = -1, Score = 0 });
                }
            }
        }

        [MessageHandler(MessageId.SC_GhostBusterRoomStateTime)]
        private void scGhostBusterRoomStateTime(SC_GhostBusterRoomStateTime msg)
        {
            CurRoomState = msg.RoomState;
            CurStateEndTime = msg.StateEndTime;
            EventManager.Dispatch(HotfixEventId.MistGhostBusterRoomStateChaned);
        }


        private static readonly float UPDATE_RANKDATA_COOLDOWN = 60 * 1;
        private float lastUpdateTime = -UPDATE_RANKDATA_COOLDOWN;

        public async ETTask<List<GhostBusterHistoryRecord>> ClaimGhostBusterRecord()
        {
            if (Time.time - lastUpdateTime > UPDATE_RANKDATA_COOLDOWN)
            {
                var response = await MessageSendHelper.CsPlayerghostbusterrecord(new CS_PlayerGhostBusterRecord());
                ghostBusterHistoryRecords.Clear();
                foreach (var item in response.RecentRecords)
                {
                    ghostBusterHistoryRecords.Add(new GhostBusterHistoryRecord() { RankIndex = item.Rank, DateTime = CommonTools.TimestampToDateTime(item.FightTime), Score = item.Score });
                }
                lastUpdateTime = Time.time;
                if (response.HighestRecord != null)
                {
                    myBestRecords = new GhostBusterHistoryRecord() { Score = response.HighestRecord.Score, DateTime = CommonTools.TimestampToDateTime(response.HighestRecord.FightTime), RankIndex = response.HighestRecord.Rank };
                }
                else
                {
                    myBestRecords = null;
                }
            }
            return ghostBusterHistoryRecords;
        }

        [MessageHandler(MessageId.SC_GhostBusterRankData)]
        private void scGhostBusterRankData(SC_GhostBusterRankData msg)
        {
            if (msg.RandData != null && msg.RandData.count > 0)
            {
                ghostBusterRankDatas = msg.RandData.ToList();
                EventManager.Dispatch(HotfixEventId.MistGhostBusterRankDataStateChaned);
            }
        }

        [MessageHandler(MessageId.SC_GhostBusterGhostCount)]
        private void scGhostBusterGhostCount(SC_GhostBusterGhostCount msg)
        {
            for (int i = 0; i < msg.GhostType.count; i++)
            {
                ghostCountDataDict[msg.GhostType[i]] = msg.GhostCount[i];
            }
            EventManager.Dispatch(HotfixEventId.MistGhostBusterCountStateChaned);
        }

        [MessageHandler(MessageId.SC_GhostBusterTotalScore)]
        private void scGhostBusterTotalScore(SC_GhostBusterTotalScore msg)
        {
            ghoseTotalScore = msg.GhoseTotalScore;
            EventManager.Dispatch(HotfixEventId.MistGhostBusterTotalScoreChaned);
        }


        [MessageHandler(Proto.MessageId.SC_GhostBusterSettleData)]
        private void scGhostBusterSettleData(Proto.SC_GhostBusterSettleData msg)
        {
            List<List<int>> CurLootPack = new List<List<int>>();
            var lootPack = GameDocument.Instance.MistBattleManager.GetCurrentMistLootPack();
            if (lootPack != null)
            {
                //显示迷雾森林战利品背包中的奖励
                foreach (var item in lootPack.GetAllItems())
                {
                    var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][item.RewardId];
                    if (conf != null && conf.onlyuseinmist == false)
                        CurLootPack.Add(new List<int> { item.RewardType, item.RewardId, item.Amount });
                }
            }
            if (GameDoc.MistBattleManager.MistEnv != null && !GameDoc.MistBattleManager.MistEnv.ConnectVirtualServer)
                GameDoc.MistBattleManager.ExitMistBattleNotSwitchScene();

            GhostBusterRankData selfInfo = null;
            foreach (var item in msg.RandData)
            {
                if (item.PlayerInfo.Id == GameDoc.PlayerManager.PlayerId)
                {
                    selfInfo = item;
                    break;
                }
            }
            GameDocument.Instance.UIManager.ShowUI<MistGhostSettlementView>().SetData(msg.Rewards.ToList(), selfInfo, CurLootPack);
        }
    }
}
