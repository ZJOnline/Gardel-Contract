using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ETModel.ETTask;

namespace ETHotfix.GameManager
{
    public enum ArenaTeamEnum
    {
        /// <summary>
        /// 攻击
        /// </summary>
        Attack,
        /// <summary>
        /// 防御
        /// </summary>
        Defend
    }

    public enum ArenaMissionType
    {
        Daily,
        Challenge
    }
    public class ArenaMissonData
    {
        public Mission Mission;
        private TargetMission TargetMission => GameDocument.Instance.ArenaManager.GetTargetMission(Mission.id);
        public ArenaMissionType Type;
        public MissionStatusEnum Statue
        {
            get
            {
                if (TargetMission == null)
                {
                    return MissionStatusEnum.MseUnFinished;
                }
                return TargetMission.Status;
            }
        }
        public int Progress
        {
            get
            {
                if (TargetMission == null)
                {
                    return 0;
                }
                return TargetMission.Progress;
            }
        }
    }

    public partial class ArenaManager : GameDocManagerBase
    {
        #region 客户端数据
        int localDan;
        /// <summary>
        /// 是否打开界面需要显示段位
        /// </summary>
        bool isNeedShowDanTip = false;
        /// <summary>
        /// 是否跨越联赛
        /// </summary>
        bool isAcrossLeague = false;
        // public List<ArenaRankingPlayerInfo> rankingList;
        public List<PlayerRankingInfo> RankingInfos;
        public SC_ClaimRanking ClaimRankingData;
        /// <summary>
        /// 获得自己的联赛
        /// </summary>
        public int SelfLeague => GetArenaLeagueId(dan);
        /// <summary>
        /// 各个联赛对应段位
        /// </summary>
        public Dictionary<int, List<int>> ArenaLeagueDanDic = new Dictionary<int, List<int>>();
        public Dictionary<int, List<ArenaRankingReward>> DanRankingRewardsDic { get; private set; }
        /// <summary>
        /// 是否显示跳过战斗toggle
        /// </summary>
        public const bool IsShowJumpBattle = true;
        bool isJumpbattle;
        bool isInitJumpbalttle = false;
        /// <summary>
        /// 是否跳过战斗
        /// </summary>
        public bool IsJumpbattle
        {
            get
            {
                if (!isInitJumpbalttle)
                {
                    isInitJumpbalttle = true;
                    isJumpbattle = PlayerPrefsUtils.GetBool(PlayerPrefsUtils.IsAreanJumpBatlle, false);
                }
                return isJumpbattle;
            }
            set
            {
                isJumpbattle = value;
                PlayerPrefsUtils.SetBool(PlayerPrefsUtils.IsAreanJumpBatlle, isJumpbattle);
            }
        }
        #endregion

        #region 服务器数据
        public long EndTime;
        public int dan = 6;
        public int PlayerRanking { get; private set; }
        public int PlayerScore { get; private set; }
        public int TodayFreeChallengeTimes { get; internal set; }
        /// <summary>
        /// 直升击杀次数
        /// </summary>
        public int directUpKillCount;
        /// <summary>
        /// 今日购买门票的次数
        /// </summary>
        public int todayBuyTickTimes;
        public List<string> victoryIdx = new List<string>();
        /// <summary>
        /// 对手列表
        /// </summary>
        public List<ArenaOpponent> OpponnentInfos;
        /// <summary>
        /// 对战记录
        /// </summary>
        public List<ArenaRecord> arenaRecords = new List<ArenaRecord>();
        public List<TargetMission> Missions = new List<TargetMission>();
        #endregion

        #region 配置
        ArenaConfig arenaConfig;
        MultiKeyDictionary<ArenaRankingReward> arenaRankingReward;
        private MultiKeyDictionary<RewardConfig> rewardDataInfo;
        private MultiKeyDictionary<RewardConfig> RewardDataInfo
        {
            get
            {
                if (rewardDataInfo == null)
                {
                    rewardDataInfo = GameDoc.ExcelLoader.GetExcelData<RewardConfig>();
                }
                return rewardDataInfo;
            }
        }
        public ArenaConfig ArenaConfig { get => arenaConfig; set => arenaConfig = value; }
        /// <summary>
        /// 联赛配置
        /// </summary>
        public MultiKeyDictionary<ArenaLeague> ArenaLeagueConfig { get; private set; }

        public MultiKeyDictionary<ArenaRankingReward> ArenaRankingReward { get => arenaRankingReward; set => arenaRankingReward = value; }
        private MultiKeyDictionary<ArenaDan> arenaDans;
        public MultiKeyDictionary<ArenaDan> ArenaDanConfig { get => arenaDans; set => arenaDans = value; }
        /// <summary>
        /// 队伍设置
        /// </summary>
        public Dictionary<int, Dictionary<int, int>> TeamCfgSetting { get; private set; }
        public Dictionary<ArenaMissionType, List<ArenaMissonData>> MissionDatas { get; private set; } = new Dictionary<ArenaMissionType, List<ArenaMissonData>>();
        #endregion

        #region 事件
        /// <summary>
        /// 刷新对手
        /// </summary>
        public Action RefreshOpponentAction;
        public Action GetRecordAction;
        public Action<ArenaRecord> NewRecordAction;
        public System.Action InitArenaAction;
        public event System.Action<string> HitBackSuccessAction;
        public event System.Action MissionUpdate;
        public event System.Action ArenaBattleResultAction;
        /// <summary>
        /// 同步更新
        /// </summary>
        public event System.Action RefreshArenaAction;
        #endregion

        protected override void OnInit()
        {
            TeamCfgSetting = new Dictionary<int, Dictionary<int, int>>();
            DanRankingRewardsDic = new Dictionary<int, List<ArenaRankingReward>>();
            arenaConfig = GameDoc.ExcelLoader.GetExcelData<ArenaConfig>()["id"][1];
            arenaRankingReward = GameDoc.ExcelLoader.GetExcelData<ArenaRankingReward>();
            ArenaLeagueConfig = GameDoc.ExcelLoader.GetExcelData<ArenaLeague>();
            ArenaDanConfig = GameDoc.ExcelLoader.GetExcelData<ArenaDan>();
            var temp = new Dictionary<int, List<ArenaRankingReward>>();
            foreach (ArenaRankingReward it in arenaRankingReward)
            {
                if (!temp.ContainsKey(it.danid))
                {
                    temp.Add(it.danid, new List<ArenaRankingReward>());
                }
                temp[it.danid].Add(it);
            }
            foreach (var it in temp)
            {
                DanRankingRewardsDic.Add(it.Key, it.Value.OrderBy((s) => s.startranking).ToList());
            }
            try
            {
                foreach (ArenaLeague it in ArenaLeagueConfig)
                {
                    ArenaLeagueDanDic.Add(it.id, new List<int>());
                    TeamCfgSetting.Add(it.id, new Dictionary<int, int>());
                    int startDan = it.startdan;
                    int endDan = it.enddan;
                    foreach (var s in it.canuseteamnumandpetcount)
                    {
                        TeamCfgSetting[it.id].Add(s[0], s[1]);
                    }
                    for (int i = startDan; i <= endDan; i++)
                    {
                        ArenaLeagueDanDic[it.id].Add(i);
                    }

                }
            }
            catch (Exception ex)
            {
                Debug.LogError("策划 ArenaPartitionConfig和ArenaLeague 配置有问题 " + ex);
            }
            InitMissions();
        }


        private void InitMissions()
        {
            MissionDatas.Clear();
            var type = ArenaMissionType.Challenge;
            MissionDatas.Add(type, new List<ArenaMissonData>());
            for (int i = 0; i < arenaConfig.challengemission.Count; i++)
            {
                int id = arenaConfig.challengemission[i];
                var mission = GameDocument.Instance.ExcelLoader.GetExcelData<Mission>()["id"][id];
                if (mission == null)
                {
                    Debug.LogError("策划大大，竞技场挑战任务ArenaConfig.challengemission在mission表里找不到 id：" + id);
                }
                ArenaMissonData missonData = new ArenaMissonData() { Mission = mission, Type = type };
                MissionDatas[type].Add(missonData);
            }
            type = ArenaMissionType.Daily;
            MissionDatas.Add(type, new List<ArenaMissonData>());
            for (int i = 0; i < arenaConfig.dailymission.Count; i++)
            {
                int id = arenaConfig.dailymission[i];
                var mission = GameDocument.Instance.ExcelLoader.GetExcelData<Mission>()["id"][id];
                if (mission == null)
                {
                    Debug.LogError("策划大大，竞技场每日任务ArenaConfig.dailymission在mission表里找不到 id：" + id);
                }
                ArenaMissonData missonData = new ArenaMissonData() { Mission = mission, Type = type };
                MissionDatas[type].Add(missonData);
            }
        }
        public override void Reset()
        {
            localDan = 0;
            isAcrossLeague = false;
            isNeedShowDanTip = false;
            RankingInfos?.Clear();
            lastReqRankTime = 0;
            EndTime = 0;
            dan = 6;
            PlayerRanking = 0;
            PlayerScore = 0;
            TodayFreeChallengeTimes = 0;
            directUpKillCount = 0;
            todayBuyTickTimes = 0;
            victoryIdx.Clear();
            OpponnentInfos = null;
            arenaRecords.Clear();
            isRequsetRecord = false;
            Missions.Clear();
            isInitJumpbalttle = false;//切换账号，需要更新数据
        }

        public ArenaDan GetArenaDan(int id)
        {
            return ArenaDanConfig["id"][id];
        }
        /// <summary>
        /// 获得简短名字
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetShortDanName(int id)
        {
            var dan = GetArenaDan(id);
            if (dan != null)
                return GameDoc.StrLib[dan.name];
            return string.Empty;
        }
        /// <summary>
        /// 获得名字
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public string GetDanName(int id)
        {
            var dan = GetArenaDan(id);
            if (dan != null)
                return GameDoc.StrLib[dan.arenaname];
            return string.Empty;
        }
        public ArenaRankingReward FindRankingReward(int id)
        {
            return ArenaRankingReward["id"][id];
        }
        public RewardConfig RewardById(int id)
        {
            return RewardDataInfo["rewardId"][id];
        }
        public int GetArenaLeagueId(int dan)
        {
            foreach (var it in ArenaLeagueDanDic)
            {
                if (it.Value.Contains(dan))
                    return it.Key;
            }
            return 0;
        }
        public Dictionary<int, int> GetSelfTeamCfg()
        {
            return TeamCfgSetting[SelfLeague];
        }
        /// <summary>
        /// 自己是否拥有多个队伍
        /// </summary>
        /// <returns></returns>
        public bool IsSelfHasMultipleTeams()
        {
            return TeamCfgSetting[SelfLeague].Count > 2;
        }
        public bool IsTeamNumberUnLock(TeamNumEnum teamNum)
        {
            return TeamCfgSetting[SelfLeague].ContainsKey((int)teamNum);
        }
        /// <summary>
        /// 获得联赛配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public ArenaLeague GetArenaLeagueConfig(int id)
        {
            return ArenaLeagueConfig["id"][id];
        }

        public async void RequestClaimArenaInfo(System.Action onfinsh = null)
        {
            ReportLogManager.Instance.ReportRecording(FeaturesEnum.ClaimArenaInfo);
            var response = await MessageSendHelper.CsClaimarenainfo(new CS_ClaimArenaInfo());
            ReportLogManager.Instance.ReportRecordEnd(FeaturesEnum.ClaimArenaInfo);
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                dan = response.Dan;

                EndTime = response.NextSettleDanTime;
                OpponnentInfos = response.OpponnentInfo.ToList();
                TodayFreeChallengeTimes = response.TodayFreeChallengeTimes;
                directUpKillCount = response.DirectUpKillCount;
                victoryIdx = response.VictoryIdx.ToList();
                todayBuyTickTimes = response.TodayBuyTimes;
                onfinsh?.Invoke();
                InitArenaAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        ///// <summary>
        ///// 请求对手阵容信息
        ///// </summary>
        ///// <param name="playerId"></param>
        //public async void RequestClaimOponentTeamInfo(string playerId, Action<SC_ClaimOpponentTeamInfo> GetOpponentTeamInfoAction)
        //{
        //    var response = await MessageSendHelper.CsClaimopponentteaminfo(new CS_ClaimOpponentTeamInfo() { PlayerIdx = playerId });
        //    if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
        //    {
        //        GetOpponentTeamInfoAction?.Invoke(response);
        //    }
        //    else
        //    {
        //        TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
        //    }
        //}
        /// <summary>
        /// 刷新对手数据
        /// </summary>
        public async void RequestRefreshOpponent()
        {
            var response = await MessageSendHelper.CsRefreshopponent(new CS_RefreshOpponent());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                OpponnentInfos = response.OpponnentInfo.ToList();
                victoryIdx.Clear();
                RefreshOpponentAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public event System.Action BuyArenaTicktAction;
        /// <summary>
        /// 购买门票
        /// </summary>
        /// <param name="count"></param>
        public async void RequestBuyArenaChallengeItem(int count)
        {
            var response = await MessageSendHelper.CsBuyarenachallengeitem(new CS_BuyArenaChallengeItem() { BuyCount = count });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                //购买成功
                todayBuyTickTimes++;
                BuyArenaTicktAction?.Invoke();
                EventManager.Dispatch(HotfixEventId.BuyTicketTimesChange, GameDocument.Instance.PlayerManager.VipAddition.arenaticketbuylimit - GameDocument.Instance.ArenaManager.todayBuyTickTimes);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        bool isRequsetRecord = false;
        /// <summary>
        /// 已经请求返回false
        /// </summary>
        /// <returns></returns>
        public bool TryRequestClaimArenaRecords()
        {
            if (isRequsetRecord)
            {
                return false;
            }
            RequestClaimArenaRecords();
            return true;
        }
        /// <summary>
        /// 请求记录
        /// </summary>
        public async void RequestClaimArenaRecords()
        {
            var response = await MessageSendHelper.CsClaimarenarecords(new CS_ClaimArenaRecords());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                isRequsetRecord = true;
                arenaRecords = response.Records.ToList();
                GetRecordAction?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }

        }
        /// <summary>
        /// 有新的记录时服务器主动推送
        /// </summary>
        [MessageHandler(MessageId.SC_AddNewArenaRecord)]
        public void OnAddNewArenaRecord(SC_AddNewArenaRecord record)
        {
            arenaRecords.Add(record.Record);
            NewRecordAction?.Invoke(record.Record);
        }
        [MessageHandler(MessageId.SC_HitBackSuccessfully)]
        public void OnHitHitBackSuccessfully(SC_HitBackSuccessfully sC_HitBack)
        {
            foreach (var it in arenaRecords)
            {
                if (it.OpponentIdx == sC_HitBack.OpponentIdx)
                {
                    it.HitBackSuccessfully = true;
                }
            }
            HitBackSuccessAction?.Invoke(sC_HitBack.OpponentIdx);
        }
        public Action GetRankingAction;
        private float lastReqRankTime;

        public async void ReqRankingInfo(Action onFinish=null)
        {
            if ((lastReqRankTime != 0) && (Time.realtimeSinceStartup - lastReqRankTime < arenaConfig.rankrefrshtime))
            {
                GetRankingAction?.Invoke();
                onFinish?.Invoke();
                return;
            }            
            var response = await MessageSendHelper.CsClaimranking(new CS_ClaimRanking { RankingType = EnumRankingType.ErtArenaGainScore });
            if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                return;
            }
            
            lastReqRankTime = Time.realtimeSinceStartup;
            PlayerRanking = response.PlayerRanking;
            PlayerScore = (int)response.PlayerScore;

            var orderList = response.RankingInfo.OrderBy(r => r.Ranking).ToList();
            response.RankingInfo = new Google.Protobuf.Collections.RepeatedField<PlayerRankingInfo>();
            response.RankingInfo.AddRange(orderList);
            
            RankingInfos = response.RankingInfo.ToList();
            ClaimRankingData = response;
            
            GetRankingAction?.Invoke();
            onFinish?.Invoke();            
        }
        
        /// <summary>
        /// 请求排行榜数据
        /// </summary>
        // public async void RequestClaimArenaRanking(System.Action onfinsh = null)
        // {
        //     if ((lastReqRankTime != 0) && (Time.realtimeSinceStartup - lastReqRankTime < arenaConfig.rankrefrshtime))
        //     {
        //         GetRankingAction?.Invoke();
        //         onfinsh?.Invoke();
        //         return;
        //     }
        //     var response = await MessageSendHelper.CsClaimarenaranking(new CS_ClaimArenaRanking());
        //     if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
        //     {
        //         lastReqRankTime = Time.realtimeSinceStartup;
        //         PlayerRanking = response.PlayerRanking;
        //         PlayerScore = response.PlayerScore;
        //         rankingList = response.RankingInfo.ToList();
        //         GetRankingAction?.Invoke();
        //         onfinsh?.Invoke();
        //     }
        //     else
        //     {
        //         TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
        //     }
        // }
        public void SaveTipState()
        {
            string str = isAcrossLeague ? PlayerPrefsUtils.OneStr : PlayerPrefsUtils.ZeroStr;
            PlayerPrefsUtils.SetString(PlayerPrefsUtils.ArenaShowDanSetKey, str);
        }
        public void CleanTipSate()
        {
            isNeedShowDanTip = false;
            PlayerPrefsUtils.SetString(PlayerPrefsUtils.ArenaShowDanSetKey, string.Empty);
        }
        /// <summary>
        /// 段位结算
        /// </summary>
        [MessageHandler(MessageId.SC_ArenaDanSettle)]
        public void OnArenaDanSettle(SC_ArenaDanSettle notify)
        {
            int lastDan = dan;
            lastReqRankTime = 0;
            UIViewModelBase uIViewModel = GameDoc.UIManager.GetUIViewModel<PetFightView>();
            if (uIViewModel != null && uIViewModel.UIState == UIObject.EnumViewState.Shown)
            {
                isNeedShowDanTip = true;
                SaveTipState();
            }
            RequestClaimArenaInfo(() =>
            {
                if (GetArenaLeagueId(dan) > GetArenaLeagueId(lastDan))
                {//跨联赛

                    isAcrossLeague = true;
                }
                else
                {
                    isAcrossLeague = false;
                }
                SaveTipState();
                if (!isNeedShowDanTip)
                {
                    if (lastDan < dan)
                    {
                        ShowArenaDanUpViewQueue(dan, isAcrossLeague);
                    }
                    CleanTipSate();
                }

                ReqRankingInfo();
            });
        }
        /// <summary>
        /// 段位直升
        /// </summary>
        [MessageHandler(MessageId.SC_ArenaDirectUp)]
        public void OnArenaDirectUp(SC_ArenaDirectUp notify)
        {
            UIViewModelBase uIViewModel = GameDoc.UIManager.GetUIViewModel<PetFightView>();
            if (uIViewModel != null && uIViewModel.UIState == UIObject.EnumViewState.Shown)
            {
                isNeedShowDanTip = true;
            }
            int lastDan = dan;
            lastReqRankTime = 0;
            RequestClaimArenaInfo(() =>
            {
                if (GetArenaLeagueId(dan) > GetArenaLeagueId(lastDan))
                {//跨联赛
                    isAcrossLeague = true;
                }
                else
                {
                    isAcrossLeague = false;
                }
                SaveTipState();
                if (!isNeedShowDanTip)
                {
                    ShowArenaDanUpViewQueue(dan, isAcrossLeague);
                    CleanTipSate();
                }

                ReqRankingInfo();
            });

        }
        /// <summary>
        /// 同步更更新
        /// </summary>
        [MessageHandler(MessageId.SC_RefreshArena)]
        public void OnRefreshArena(SC_RefreshArena notify)
        {
            directUpKillCount = notify.DirectUpKillCount;
            PlayerScore = notify.NewScore;
            victoryIdx = notify.DefeatPlayerIdx.ToList();
            TodayFreeChallengeTimes = notify.TodayFreeChallenageTimes;
            RefreshArenaAction?.Invoke();
        }
        /// <summary>
        /// 请求玩家所有信息
        /// </summary>
        public async void RequestClaimArenaOpponentTotalInfo(string playerId, System.Action<ArenaOpponentTotalInfo> onfinsh)
        {
            var response = await MessageSendHelper.CsClaimarenaopponenttotalinfo(new CS_ClaimArenaOpponentTotalInfo() { PlayerIdx = playerId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                onfinsh?.Invoke(response.TotalInfo);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public SC_ArenaBattleResult LastBattleResult;
        [MessageHandler(MessageId.SC_ArenaBattleResult)]
        public void OnArenaBattleResult(SC_ArenaBattleResult notify)
        {
            LastBattleResult = notify;
            ArenaBattleResultAction?.Invoke();
        }
        public void RestToNewDayData()
        {//新的一天刷新刷新
            ReqClaimArenaMission();
            TodayFreeChallengeTimes = 0;
        }
        public async void ReqClaimArenaMission()
        {
            var response = await MessageSendHelper.CsClaimarenamission(new CS_ClaimArenaMission());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                Missions = response.Mission.ToList();
                MissionUpdate?.Invoke();
            }
        }
        public async ETTask ReqClaimArenaMissionReward(int id)
        {
            var response = await MessageSendHelper.CsClaimarenamissionreward(new CS_ClaimArenaMissionReward() { Index = id });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                var mission = Missions.FirstOrDefault((s) => s.CfgId == id);
                if (mission != null)
                {
                    mission.Status = MissionStatusEnum.MseFinishedAndClaim;
                }
                MissionUpdate?.Invoke();
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
            }
        }
        public TargetMission GetTargetMission(int cfgId)
        {
            return Missions.FirstOrDefault((s) => s.CfgId == cfgId);
        }

        [MessageHandler(MessageId.SC_RefreshArenaMissionPro)]
        public void OnRefreshArenaMissionPro(SC_RefreshArenaMissionPro response)
        {
            foreach (var it in response.Mission)
            {
                var s = GetTargetMission(it.CfgId);
                if (s == null)
                {
                    Missions.Add(it);
                }
                else
                {
                    s.Progress = it.Progress;
                    s.Status = it.Status;
                }
            }
            MissionUpdate?.Invoke();
        }
        public void BuyArenaTicket()
        {
            BuyTicketView.Invoke(new RewardView(RewardTypeEnum.RteItem, (int)ItemIDEnum.ArenaTicket,1), ArenaConfig.ticketprice, GameDocument.Instance.PlayerManager.VipAddition.arenaticketbuylimit - todayBuyTickTimes, () =>
               {
                   RequestBuyArenaChallengeItem(1);
               });
        }
        public void TryChallenge(string playerId, bool isFromRecord)
        {
            var firstOrDefault = GameDoc.PrepareWarManager.GetUnlockArenaTeams(ArenaTeamEnum.Defend)[0].PetMap.FirstOrDefault((s) => (s != null && !string.IsNullOrEmpty(s.PetIdx)));
            if (firstOrDefault == null)
            {
                MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[1784], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (it) =>
                {
                    if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        var war = GameDocument.Instance.UIManager.ShowUI<PrepareWar>();
                        war.SetEnterType(BattleSubTypeEnum.BsteArena, TeamTypeEnum.TteArena, null, ArenaTeamEnum.Defend);
                        war.SetArenaTeamLock(GetSelfTeamCfg()[(int)war.CurTeamInfo.TeamNum]);
                    }
                }, GameDoc.StrLib[171]);
                return;
            }
            if (TodayFreeChallengeTimes >= ArenaConfig.dailyfreetimes)
            {
                if (ResUtil.TryUseResNotShowTip(ArenaConfig.challengeconsume, () =>
                {//需要购买门票
                    GameDocument.Instance.ArenaManager.BuyArenaTicket();
                }))
                {
                    RequestClaimArenaOpponentTotalInfo(playerId, (obj) =>
                    {
                        if (obj.OpponnentInfo.SimpleInfo.Dan != dan)
                        {
                            TipsView.ShowTipsView(GameDoc.StrLib[1319]);
                        }
                        else
                        {
                            GameDocument.Instance.UIManager.ShowUI<ArenaReadyFightView>().SetInfo(obj, isFromRecord, IsShowJumpBattle, IsJumpbattle);
                        }
                    });
                }
            }
            else//免费挑战
            {
                RequestClaimArenaOpponentTotalInfo(playerId, (obj) =>
                {
                    if (obj.OpponnentInfo.SimpleInfo.Dan != dan)
                    {
                        TipsView.ShowTipsView(GameDoc.StrLib[1319]);
                    }
                    else
                    {
                        GameDocument.Instance.UIManager.ShowUI<ArenaReadyFightView>().SetInfo(obj, isFromRecord, IsShowJumpBattle, IsJumpbattle);
                    }
                });
            }
        }
        /// <summary>
        /// 获取包含服务器的名字
        /// </summary>
        /// <param name="playerName"></param>
        /// <param name="serverId"></param>
        /// <returns></returns>
        public string GetContinsServerName(string playerName, int serverId)
        {
            string serverName = GameDocument.Instance.LoginManager.GetServerNameByIndex(serverId);
            return playerName + (string.IsNullOrEmpty(serverName) ? string.Empty : ("-" + serverName));
        }
        public void TryShowDanTip()
        {
            isNeedShowDanTip = false;
            if (localDan == 0)
            {
                GetLocalDan();
            }
            if (localDan != 0 && localDan < dan)
            {
                Debug.Log("LocalDan==>>" + localDan + " currenDan" + dan);
                isNeedShowDanTip = true;
                if (GetArenaLeagueId(dan) > GetArenaLeagueId(localDan))
                {//跨联赛
                    isAcrossLeague = true;
                }
                else
                {
                    isAcrossLeague = false;
                }
            }
            if (dan != localDan)
            {
                localDan = dan;
                SaveLocalDan();
            }
            if (!isNeedShowDanTip)
            {
                string tip = PlayerPrefsUtils.GetString(PlayerPrefsUtils.ArenaShowDanSetKey);
                if (!string.IsNullOrEmpty(tip))
                {
                    Debug.Log("tip==>>" + tip);
                    isNeedShowDanTip = true;
                    if (tip == PlayerPrefsUtils.OneStr)
                    {
                        isAcrossLeague = true;
                    }
                    else
                    {
                        isAcrossLeague = false;
                    }
                }
            }
            if (isNeedShowDanTip)
            {
                ShowArenaDanUpViewQueue(dan, isAcrossLeague);
            }
            CleanTipSate();
        }

        public void GetLocalDan()
        {
            string dan = PlayerPrefsUtils.GetString(PlayerPrefsUtils.ArenaDanKey);
            if (!string.IsNullOrEmpty(dan))
            {
                localDan = int.Parse(dan);
            }
        }
        public void SaveLocalDan()
        {
            PlayerPrefsUtils.SetString(PlayerPrefsUtils.ArenaDanKey, localDan.ToString());
            Debug.Log("记录段位===" + localDan);
        }

        #region view队列

        private async void ShowArenaDanUpViewQueue(int dan, bool isAcrossLeague)
        {
            if (LastBattleResult != null)
            {//有战斗需要等待积分变化ui
                await CommonTools.AwaitUIShowAndHide<ArenaScoreChangeView>();
                ShowArenaDanUpView(dan, isAcrossLeague);
            }
            else
            {
                ShowArenaDanUpView(dan, isAcrossLeague);
            }
        }

        private void ShowArenaDanUpView(int dan, bool isAcrossLeague)
        {
            GameDoc.UIManager.ShowUI<ArenaDanUpView>().ShowTip(true, dan, () =>
            {
                if (isAcrossLeague)
                {
                    GameDoc.UIManager.ShowUI<ArenaView>();
                }
                else
                {
                    GameDoc.UIManager.ShowUI<ArenaLeagueMatchView>().InitArena();
                }
            });
            localDan = dan;
            SaveLocalDan();
        }

        public void ShowScoreChangeViewQueue()
        {
            if (LastBattleResult == null)
                return;
            bool isWin = LastBattleResult.IsWin;
            int oldScore = LastBattleResult.OldScore;
            int newScore = LastBattleResult.NewScore;
            ShowScoreChange(isWin, oldScore, newScore);
        }
        private void ShowScoreChange(bool isWin, int oldScore, int newScore)
        {
            GameDocument.Instance.UIManager.ShowUI<ArenaScoreChangeView>().SetInfo(isWin, oldScore, newScore);
        }
        #endregion

        #region 竞技场最新增的排行榜处理
        public async ETTask<SC_ClaimRanking> Send_CS_ClaimRanking(EnumRankingType _type)
        {
            var request = await MessageSendHelper.CsClaimranking(new CS_ClaimRanking { RankingType = _type });
            if(request != null && request.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                return request;
            }
            return null;
        }
        #endregion
    }
}