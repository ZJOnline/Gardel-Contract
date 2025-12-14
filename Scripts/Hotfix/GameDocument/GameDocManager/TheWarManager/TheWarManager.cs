using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using FightLogic_Hotfix.Scripts.Skill;
using GameClass;
using GPPlatform;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix
{
    public class TheWarManager : GameDocManagerBase, IUpdatableManager, ISelfFightPowerManger, IEnemyFightPowerManger
    {
        public TheWarEnvironment Environment { get; private set; }
        /// <summary> 远征活动状态的相关信息 </summary>
        public TheWarPlan CurrentPlan { get; private set; } = new TheWarPlan();
        /// <summary> 职位奖励 </summary>
        public Dictionary<int, List<RewardView>> JobTilesRewards { get; private set; } = new Dictionary<int, List<RewardView>>();
        /// <summary> 最高职位 </summary>
        public int JobTilesMaxLevel { get; private set; }
        public Excel.TheWarConstConfig ConstConfig { get; private set; }
        /// <summary> 攻打记录 </summary>
        public List<TheWarRecordData> RecordList { get; private set; } = new List<TheWarRecordData>();
        public event Action OnRecordUpdated;
        /// <summary> 战场奖励缓存 </summary>
        SC_TheWarBattleReward m_cachedTheWarBattleReward;
        /// <summary> 战场追赶奖励缓存 </summary>
        SC_UpdatePursuitRewards m_cachedPursuitRewards;

        public TheWarMissionCtrl TheWarMissionCtrl { get; private set; }

        /// <summary> 指示战斗环境是否正在初始化 </summary>
        public bool EnvironmentIniting { get; private set; }

        //自己的排名
        public int SelfRank { get => selfRank; }
        private int selfRank;
        //杀敌数量
        public long SelfKill { get => selfkill; }
        private long selfkill;
        public List<PlayerRankingInfo> RankingInfo { get => rankingInfo; set => rankingInfo = value; }
        List<PlayerRankingInfo> rankingInfo = new List<PlayerRankingInfo>();
        public List<TheWarSeasonRankingReward> TheWarSeasonRankRewarList
        {
            get => theWarSeasonRankingReward.ToList();
        }
        private MultiKeyDictionary<TheWarSeasonRankingReward> theWarSeasonRankingReward => GameDoc.ExcelLoader.GetExcelData<TheWarSeasonRankingReward>();

        // 上一次收取远征挂机资源时间戳
        public long LastCollectTime
        {
            get => GameDoc.PlayerManager.LastCollectTime;
            set => GameDoc.PlayerManager.LastCollectTime = value;
        }

        public bool HasCollection
        {
            get
            {
                if (LastCollectTime <= 0) return false;
                if (GameDocument.Instance.PlayerManager.FunctionLockStatus(EnumFunction.TheWar)) return false;
                if (CurrentPlan.State != TheWarPlan.PlanStateEnum.Activity) return false;

                var timeGap = CommonTools.ServerTime - CommonTools.TimestampToDateTime(LastCollectTime);
                return timeGap.TotalMinutes >= ConstConfig.cooldown_of_claimafkreward;
            }
        }
        public OccTileViewAgent OccTileViewAgent = new OccTileViewAgent();
        protected override void OnInit()
        {
            ConstConfig = GameDoc.ExcelLoader.GetExcelData<Excel.TheWarConstConfig>().ToList()[0];

            foreach (Excel.TheWarJobTileConfig conf in GameDoc.ExcelLoader.GetExcelData<Excel.TheWarJobTileConfig>())
            {
                JobTilesMaxLevel = Mathf.Max(JobTilesMaxLevel, conf.id);
                JobTilesRewards.Add(conf.id, new List<RewardView>());
                foreach (var rawData in conf.jobtilereward)
                {
                    JobTilesRewards[conf.id].Add(new RewardView(rawData));
                }
            }
            TheWarEnvironment.EnterChatChannel = (string roomIdx) => GameDoc.ChatManager.JoinChannelChatServices(roomIdx, "远征世界聊天", true);
            TheWarEnvironment.ExitChatChannel = (string roomIdx) => GameDoc.ChatManager.ExitChannelChatServices(roomIdx);
            TheWarEnvironment.GetServerTime = () => CommonTools.ServerTime;
            TheWarEnvironment.GetJobtileMaxLevel = () => JobTilesMaxLevel;
            TheWarEnvironment.UpdateRedNotice_Equip_CanLevelUp = () => UpdateEquipRedPoint(RedTreeNodeName.THEWAR_EQUIP_CANUPGRADE_LEAF);
            TheWarEnvironment.UpdateRedNotice_Equip_CanMerge = () => UpdateEquipRedPoint(RedTreeNodeName.THEWAR_EQUIP_CANMERGE_LEAF);
            TheWarEnvironment.UpdateRedNotice_PetLib_HasEmptySLot = () => UpdatePetLibRedPoint(RedTreeNodeName.THEWAR_PETLIBBTN_LEAF);
            TheWarEnvironment.UpdateRedNotice_JobTile_CanUpLevel = () => UpdateJobTileRedPoint(RedTreeNodeName.THEWAR_JOBTILEBTN_LEAF);

            EventManager.Regist(ETModel.EventId.LastClaimAFKRewardTimeChanged, OnLastRewardTimeChanged);
        }

        private void OnLastRewardTimeChanged()
        {
            LastCollectTime = Environment.SelfExtraInfo.LastClaimAFKRewardTime.DateTimeToTimestamp();
        }

        private void UpdatePetLibRedPoint(string redNodeName)
        {
            GameDoc.RedNoticeManager.UpdateNodeState(redNodeName);
        }

        private void UpdateJobTileRedPoint(string redNodeName)
        {
            GameDoc.RedNoticeManager.UpdateNodeState(redNodeName);
        }

        private void UpdateEquipRedPoint(string redNodeName)
        {
            foreach (string valueStr in TheWarItemPool.classEnumName)
            {
                GameDoc.RedNoticeManager.UpdateNodeState(redNodeName, valueStr);
            }
        }

        public void ExitBattle()
        {
            DisposeEnviroment();
            MessageSendHelper.Send(new CS_ExitTheWar());
        }

        public TheWarEnvironment.InitData GetInitData(SC_TheWarTotalInfo info)
        {
            TheWarEnvironment.InitData res = new TheWarEnvironment.InitData();
            res.RoomIdx = info.RoomIdx;
            res.CollectionPos = new List<UnityEngine.Vector2Int>();
            res.LastOpPos = new Vector2Int(info.PlayerData.LatestPos.X, info.PlayerData.LatestPos.Y);
            res.CampInfoList = info.CampInfo;
            res.BuyBackTime = info.BuyBackTimes;
            res.BuyStamiaTime = info.BuyStamiaTimes;
            res.FirstEntryRoom = info.IsFirstEnter;
            foreach (var pos in info.CollectionPos)
            {
                res.CollectionPos.Add(new UnityEngine.Vector2Int(pos.X, pos.Y));
            }
            res.RoomMembers = new List<TheWarPlayerInfo>();
            foreach (var playerData in info.RoomMembers)
            {
                res.RoomMembers.Add(new TheWarPlayerInfo().FillInfo(playerData));
            }
            res.OwnedGrids = new List<ETModel.Proto.TheWarGridData>(info.OwnedGrids);
            res.ExtraInfo = info.PlayerData;
            return res;
        }

        /// <summary> 获得阵营格子填充背景图 </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public string GetGroupBg(int groupId)
        {
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.TheWarGroupConfig>()["groupid"][groupId];
            if (conf == null)
                return default;
            else
                return conf.groupoccbg;
        }

        /// <summary> 获得阵营图标 </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public string GetGroupIcon(int groupId)
        {
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.TheWarGroupConfig>()["groupid"][groupId];
            if (conf == null)
                return default;
            else
                return conf.groupicon;
        }


        /// <summary> 获得阵营名称 </summary>
        public int GetGroupName(int groupId)
        {
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.TheWarGroupConfig>()["groupid"][groupId];
            if (conf == null)
                return default;
            else
                return conf.groupname;
        }

        /// <summary> 获得阵营小地图颜色 </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public Color GetGroupMinimapColor(int groupId)
        {
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.TheWarGroupConfig>()["groupid"][groupId];
            if (conf == null)
                return Color.black;
            else
                return conf.groupocccolor.ToColor();
        }

        /// <summary> 获取远征额外奖励缓存 </summary>
        /// <returns></returns>
        public List<RewardView> GetBattleRewards()
        {
            if (m_cachedTheWarBattleReward == null || m_cachedTheWarBattleReward.WarRewards.Count == 0) return default;

            List<RewardView> rewards = new List<RewardView>();
            foreach (var rewardData in m_cachedTheWarBattleReward.WarRewards)
            {
                rewards.Add(new RewardView(rewardData));
            }
            m_cachedTheWarBattleReward = null;
            return rewards;
        }

        /// <summary> 获取远征追赶奖励 </summary>
        public List<RewardView> GetPursuitRewards()
        {
            if (m_cachedPursuitRewards == null) return default;

            List<RewardView> rewards = new List<RewardView>();
            foreach (var rewardData in m_cachedPursuitRewards.WarRewards)
            {
                rewards.Add(new RewardView(rewardData));
            }

            //特殊处理,显示体力
            if (m_cachedPursuitRewards.GainStamina > 0)
                rewards.Add(new RewardView(m_cachedPursuitRewards.GainStamina));
            m_cachedPursuitRewards = null;
            return rewards;
        }

        /// <summary> 申请进入远征 </summary>
        /// <param name="forceEnter"></param>
        /// <returns></returns>
        public async ETTask<bool> RequestEnter(bool forceEnter = false)
        {
            if (!forceEnter)
            {
                if (CurrentPlan == null) return false;
                if (CurrentPlan.State != TheWarPlan.PlanStateEnum.Activity) return false;
            }
            ReportLogManager.Instance.ReportRecording(FeaturesEnum.EnterTheWar);
            var response = await MessageSendHelper.CsEnterthewar(new CS_EnterTheWar { IsResume = forceEnter });
            if (response.RetCode != ETModel.Proto.TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }

            MessageSendHelper.CsQuerywargridrecord(new CS_QueryWarGridRecord());

            return true;
        }
        private static readonly float UPDATE_RANKDATA_COOLDOWN = 60 * 1;
        private float lastUpdateTime = -UPDATE_RANKDATA_COOLDOWN;
        public async ETTask<List<PlayerRankingInfo>> ClaimRankTheWarRanking()
        {
            if (Time.time - lastUpdateTime > UPDATE_RANKDATA_COOLDOWN)
            {
                var response = await MessageSendHelper.CsClaimranking(new CS_ClaimRanking() { RankingType = EnumRankingType.ErtTheWarKillMonster });
                if (response.RetCode.RetCode_ != RetCodeEnum.RceSuccess)
                {
                    TipsView.ShowTipsView(response.RetCode.RetCode_, response.RetCode.Params);
                }
                else
                {
                    lastUpdateTime = Time.time;
                    selfRank = response.PlayerRanking;
                    selfkill = response.PlayerScore;
                    rankingInfo = response.RankingInfo.ToList();
                }
            }
            return rankingInfo;
        }


        /// <summary> 买活 </summary>
        /// <returns></returns>
        public async ETTask<bool> BuyBack()
        {
            var response = await MessageSendHelper.CsBuyback(new CS_BuyBack());
            if (response.RetCode != ETModel.Proto.TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }

            return true;
        }

        /// <summary> 买体力 </summary>
        public async ETTask<bool> BuyStamia()
        {
            var response = await MessageSendHelper.CsBuystamia(new CS_BuyStamia());
            if (response.RetCode != ETModel.Proto.TheWarRetCode.TwrcSuccess)
            {
                TipsView.ShowTipsView(response.RetCode);
                return false;
            }

            return true;
        }

        /// <summary> 获取买活消耗 </summary>
        /// <returns></returns>
        public RewardView GetBuyBackCost()
        {
            if (ConstConfig.buybackcost.Count <= Environment.SelfExtraInfo.BuyBackTimes)
                return new RewardView(ConstConfig.buybackcost[ConstConfig.buybackcost.Count - 1]);
            else
                return new RewardView(ConstConfig.buybackcost[Environment.SelfExtraInfo.BuyBackTimes]);
        }

        /// <summary> 获取购买体力消耗 </summary>
        public RewardView GetBuyStamiaCost()
        {
            if (ConstConfig.buystamiacost.Count <= Environment.SelfExtraInfo.BuyStamiaTimes)
                return new RewardView(ConstConfig.buystamiacost[ConstConfig.buystamiacost.Count - 1]);
            else
                return new RewardView(ConstConfig.buystamiacost[Environment.SelfExtraInfo.BuyStamiaTimes]);
        }


        async void LoadMapByTheWarInfo(SC_TheWarTotalInfo msg)
        {
            if (TheWarMissionCtrl == null)
            {
                TheWarMissionCtrl = new TheWarMissionCtrl(msg.CurMission);
            }
            if (Environment == null)
            {
                m_cachedPursuitRewards = null;
                Environment = new TheWarEnvironment();
            }

            if (GameDoc.FightManager.IsFighting) return;

            EnvironmentIniting = true;
            var LastOpPos = new Vector2Int(msg.PlayerData.LatestPos.X, msg.PlayerData.LatestPos.Y);
            if (TheWarMapController.Instance == null)
            {
                await SceneSwitcher.BeginSwitch<TheWarView>("TheWarScene", LoadingView.ViewStyle.Function, LoadingView.ViewSubStyle.TheWar,
                async (setProgress) =>
                {
                    await Awaiters.Until(() => TheWarMapController.Instance != null);
                    var conf = GameDoc.ExcelLoader.GetExcelData<Excel.TheWarMapConfig>()["mapname"][msg.MapName];
                    var itor = TheWarMapController.Instance.LoadMapAsyn(msg.MapName, GameDoc.ResourcesManager, conf.effectlist, conf.selectz);
                    while (itor.MoveNext())
                    {
                        setProgress((float)itor.Current * 0.8f);
                        await Awaiters.NextFrame;
                    }
                    TheWarMapController.Instance.CameraJumpToTile(LastOpPos);
                    //初始化逻辑环境
                    var initInfo = GetInitData(msg);
                    setProgress(0.8f);
                    InitEnviroment(msg, initInfo);

                    setProgress(0.9f);
                    await Environment.TeamManager.QueryTeamInfo();
                    setProgress(0.95f);
                    await Environment.PlayerPetPool.PullPetPoolInfo();
                    setProgress(1f);
                });
                var theWar = GameDoc.UIManager.GetUIViewModel<TheWarView>();
                theWar.Init(true);
                theWar.AutoCollection();
            }
            else
            {
                var conf = GameDoc.ExcelLoader.GetExcelData<Excel.TheWarMapConfig>()["mapname"][msg.MapName];
                if (TheWarMapController.Instance.MapName != msg.MapName)
                {
                    var itor = TheWarMapController.Instance.LoadMapAsyn(msg.MapName, GameDoc.ResourcesManager, conf.effectlist, conf.selectz);
                    while (itor.MoveNext()) ;
                }

                TheWarMapController.Instance.CameraJumpToTile(LastOpPos);
                //初始化逻辑环境
                var initInfo = GetInitData(msg);
                InitEnviroment(msg, initInfo);
                await Environment.TeamManager.QueryTeamInfo();
                await Environment.PlayerPetPool.PullPetPoolInfo();
                GameDoc.UIManager.GetUIViewModel<TheWarView>().Init(false);
            }

            EnvironmentIniting = false;
        }

        [MessageHandler(MessageId.SC_UpdateWarReward)]
        void OnReceivedUpdateWarReward(SC_UpdateWarReward msg)
        {
            List<RewardView> rewards = new List<RewardView>();

            foreach (var data in msg.Rewards)
                rewards.Add(new RewardView(data));
            foreach (var data in msg.WarRewards)
                rewards.Add(new RewardView(data));

            if (rewards.Count > 0)
            {
                CommGetView.Invoke(rewards);
            }
        }

        [MessageHandler(MessageId.SC_QueryWarGridRecord)]
        void OnReceivedQueryWarGridRecord(SC_QueryWarGridRecord msg)
        {
            RecordList.Clear();
            foreach (var info in msg.RecordData)
            {
                RecordList.Add(new TheWarRecordData(info));
            }
        }

        [MessageHandler(MessageId.SC_UpdateWarGridRecord)]
        void OnReceivedUpdateWarGridRecord(SC_UpdateWarGridRecord msg)
        {
            RecordList.Add(new TheWarRecordData(msg.RecordData));
            OnRecordUpdated?.Invoke();
        }

        [MessageHandler(MessageId.SC_UpdatePursuitRewards)]
        void OnReceivedUpdatePursuitRewards(SC_UpdatePursuitRewards msg)
        {
            m_cachedPursuitRewards = msg;
        }

        [MessageHandler(MessageId.SC_TheWarBattleReward)]
        void OnReceivedBattleReward(SC_TheWarBattleReward msg)
        {
            m_cachedTheWarBattleReward = msg;

            EventManager.Dispatch(ETModel.EventId.OnExtraBattleRewardGet);
        }

        [MessageHandler(MessageId.SC_UpdateNewMemberJoin)]
        void OnReceivedUpdateNewMemberJoin(SC_UpdateNewMemberJoin msg)
        {
            if (Environment != null)
            {
                List<TheWarPlayerInfo> newPlayers = new List<TheWarPlayerInfo>();
                foreach (var playerData in msg.NewPlayers)
                    newPlayers.Add(new TheWarPlayerInfo().FillInfo(playerData));
                Environment.UpdateNewPlayerJoin(newPlayers);
            }
        }
        private void InitEnviroment(SC_TheWarTotalInfo msg, TheWarEnvironment.InitData initInfo)
        {
            Environment.Init(msg.MapName, GameDoc.ExcelLoader, TheWarMapController.Instance.GetAllCellInfo(), initInfo, GameDoc.PlayerManager.PlayerIdInLong);
            OccTileViewAgent.InitPool();
        }
        private void DisposeEnviroment()
        {
            Environment?.Dispose();
            Environment = null;
            TheWarMissionCtrl?.Dispose();
            TheWarMissionCtrl = null;
            OccTileViewAgent.DisposePool();
        }

        [MessageHandler(MessageId.SC_KickOutFromTheWar)]
        void OnReceivedWarKickout(SC_KickOutFromTheWar msg)
        {
            DisposeEnviroment();

            EventManager.Dispatch(ETModel.EventId.TheWarKickout);
        }

        [MessageHandler(MessageId.SC_TheWarTotalInfo)]
        void OnReceivedTheWarTotalInfo(SC_TheWarTotalInfo msg)
        {
            ReportLogManager.Instance.ReportRecordEnd(FeaturesEnum.EnterTheWar);
            LoadMapByTheWarInfo(msg);
        }

        [MessageHandler(MessageId.SC_UpdateAfkRewardData)]
        void OnReceivedTheWarTotalInfo(SC_UpdateAfkRewardData msg)
        {
            if (msg.WarRewards.Count == 0) return;

            List<RewardView> rewards = new List<RewardView>();
            foreach (var rawData in msg.WarRewards)
            {
                RewardView reward = new RewardView(rawData);
                rewards.Add(reward);
            }

            CommGetView.Invoke(rewards);
        }

        [MessageHandler(MessageId.SC_UpdateBuyBackTimes)]
        void OnReceivedBuyBackTimes(SC_UpdateBuyBackTimes msg)
        {
            if (Environment == null || Environment.SelfExtraInfo == null) return;

            Environment.SelfExtraInfo.BuyBackTimes = msg.Times;
        }

        [MessageHandler(MessageId.SC_UpdateBuyStamiaTimes)]
        void OnReceivedBuyStamiaTimes(SC_UpdateBuyStamiaTimes msg)
        {
            if (Environment == null || Environment.SelfExtraInfo == null) return;

            Environment.SelfExtraInfo.BuyStamiaTimes = msg.Times;
        }

        [MessageHandler(MessageId.SC_UpdateStationTroops)]
        void OnReceivedUpdateStationTroops(SC_UpdateStationTroops msg)
        {
            foreach (var troop in msg.TroopsInfo)
            {
                var petInfo = Environment.PlayerPetPool.GetPetInfoByPetIdx(troop.PetIdx);
                petInfo.UpdateStationTroopsInfo(troop.Index, troop.CellPos);
            }

            Environment?.SelfExtraInfo?.UpdateIncoming();
        }

        [MessageHandler(MessageId.SC_UpdateTheWarState)]
        void OnReceivedUpdateTheWarState(SC_UpdateTheWarState msg)
        {
            CurrentPlan.Update(msg);
        }

        [MessageHandler(MessageId.SC_TheWarBroadCast)]
        public void scTheWarBroadCast(SC_TheWarBroadCast msg)
        {
            if (GameDoc.TheWarManager.Environment != null)
            {

                var paramList = msg.TipsParams.Select(p => p.GetValue()).ToArray();
                try
                {
                    var name = string.Empty;
                    var groupName = string.Empty;
                    string content = string.Empty;
                    switch (msg.TipsType)
                    {
                        case EnumTheWarTips.EmtwAttackMonsterGrid:
                            GetPlayerNameGroupName((string)paramList[0], out name, out groupName);
                            var pos1 = new Vector2Int((int)paramList[1], (int)paramList[2]);
                            var cell = Environment.GetLogicCell(pos1);
                            var cellName = GameDoc.StrLib[cell.TileNameLocal];
                            content = string.Format(GameDoc.StrLib[8404], groupName, name, cellName, pos1.ToString());  //经过精心准备，{0}方的{1}向远征{2}（3）发起了进攻！
                            break;
                        case EnumTheWarTips.EmtwAttackPlayerGrid:
                            var name2 = string.Empty;
                            var groupName2 = string.Empty;
                            GetPlayerNameGroupName((string)paramList[0], out name, out groupName);
                            GetPlayerNameGroupName((string)paramList[1], out name2, out groupName2);
                            var pos2 = new Vector2Int((int)paramList[2], (int)paramList[3]);
                            var cell2 = Environment.GetLogicCell(pos2);
                            var cellName2 = GameDoc.StrLib[cell2.TileNameLocal];
                            content = string.Format(GameDoc.StrLib[8403], groupName, name, groupName2, name2, cellName2, pos2.ToString());//经过精心准备，{0}方的{1}向{2}方的{3}所属远征{4}（{5}）发起了进攻！
                            break;
                        case EnumTheWarTips.EmtwOccupyPlayerGrid:
                            var name3 = string.Empty;
                            var groupName3 = string.Empty;
                            GetPlayerNameGroupName((string)paramList[0], out name, out groupName);
                            GetPlayerNameGroupName((string)paramList[1], out name3, out groupName3);
                            var pos3 = new Vector2Int((int)paramList[2], (int)paramList[3]);
                            var cell3 = Environment.GetLogicCell(pos3);
                            var cellName3 = GameDoc.StrLib[cell3.TileNameLocal];
                            content = string.Format(GameDoc.StrLib[8401], groupName, name, cellName3, pos3.ToString(), groupName3, name3); //经过激烈战斗，{0}方的{1}所属远征{2}（{3}）被{4}方的{5}攻占!
                            break;
                        case EnumTheWarTips.EmtwOccupyMonsterGrid:
                            GetPlayerNameGroupName((string)paramList[0], out name, out groupName);
                            var pos4 = new Vector2Int((int)paramList[1], (int)paramList[2]);
                            var cell4 = Environment.GetLogicCell(pos4);
                            var cellName4 = GameDoc.StrLib[cell4.TileNameLocal];
                            content = string.Format(GameDoc.StrLib[8402], cellName4, pos4.ToString(), groupName, name); //经过激烈战斗，远征的{0}（{1}）被{2}方的{3}攻占！
                            break;
                        case EnumTheWarTips.EmtwPromoteJobTile:
                            GetPlayerNameGroupName((string)paramList[0], out name, out groupName);
                            var JobLevel = (int)paramList[1];
                            var config = Environment.PlayerJobTileManul.FindJobTileConfigByLevel(JobLevel);
                            var jobName = GameDoc.StrLib[config.jobtilename];
                            content = string.Format(GameDoc.StrLib[8405], name, jobName);
                            break;
                        case EnumTheWarTips.EmtwPromoteTech:
                            GetPlayerNameGroupName((string)paramList[0], out name, out groupName);
                            var petClass = (PetClass)paramList[1];
                            var level = (int)paramList[2];
                            var PetClassName = TheWarPlayerConsole_EquipPage.GetTechClassName(petClass);
                            content = string.Format(GameDoc.StrLib[8406], name, PetClassName);
                            break;
                        default:
                            break;
                    }
                    //var broadcast = new Broadcast(1, content);
                    //broadcast.broadcastType = CommonTools.BroadcastType.EMS_TheWar;
                    //GameDocument.Instance.BroadcastManager.AddBroadCastTip(broadcast);
                    if (name != string.Empty && groupName != string.Empty)
                    {
                        GameDoc.ChatManager.InserTheWarMessage(Environment.RoomIdx, content);
                    }
                }
                catch (Exception e)
                {
                    Debug.Log(e.ToString());
                }
            }

        }

        private void GetPlayerNameGroupName(string sPlayerId, out string Name, out string groupName)
        {
            Name = string.Empty;
            groupName = string.Empty;
            long playerId = 0;
            long.TryParse(sPlayerId, out playerId);
            if (Environment != null && Environment.PlayerInfoManager != null)
            {
                var info = Environment.PlayerInfoManager.GetPlayerInfo(playerId);
                if (info != null)
                {
                    Name = info.PlayerName;
                    var groupId = info.PlayerGroupId;
                    groupName = GameDoc.StrLib[GetGroupName(groupId)];
                }
            }
        }

        public void OnUpdate()
        {
            Environment?.UpdateLogic();
        }

        public override void Reset()
        {
            DisposeEnviroment();
            m_cachedTheWarBattleReward = null;
            m_cachedPursuitRewards = null;
            selfRank = 0;
            selfkill = 0;
            rankingInfo?.Clear();
            RecordList.Clear();
            OnRecordUpdated = null;
        }

        #region ISelfFightPowerManger接口实现
        public BattleSubTypeEnum BattleType => BattleSubTypeEnum.BsteTheWar;

        public bool IsMonseterPowerFromSever => false;

        public List<Vector2Int> GetSelfBuffs(params string[] parmers)
        {
            if (Environment == null) return null;

            HashSet<int> buffs = new HashSet<int>();
            CalcTechBuff(PetClass.Shooter, ref buffs);
            CalcTechBuff(PetClass.Support, ref buffs);
            CalcTechBuff(PetClass.Tank, ref buffs);
            CalcTechBuff(PetClass.Warrior, ref buffs);

            List<Vector2Int> res = new List<Vector2Int>();
            foreach (var buffId in buffs)
                res.Add(new Vector2Int(buffId, 1));
            return res;
        }

        private void CalcTechBuff(PetClass petClassType, ref HashSet<int> buffs)
        {
            var tech = Environment.SelfExtraInfo.ItemPool.GetTechDataByProType(petClassType);
            foreach (var skill in tech.GetSkill())
            {
                if (skill.SkillLevel > 0)
                    buffs.Add(skill.BuffCfg.id);
            }
            var baseBuffs = tech.GetBaseBuff();
            foreach (var baseBuff in baseBuffs)
            {
                buffs.Add(baseBuff.BuffId);
            }
            var item = tech.GetEquipItemByPos(ETModel.Proto.TheWarItemPos.TwipBody);
            if (item != null && !item.IsVirtualItem)
            {
                foreach (var buff in item.BuffDescribtorList)
                {
                    buffs.Add(buff.BuffId);
                }
            }
            item = tech.GetEquipItemByPos(ETModel.Proto.TheWarItemPos.TwipFoot);
            if (item != null && !item.IsVirtualItem)
            {
                foreach (var buff in item.BuffDescribtorList)
                {
                    buffs.Add(buff.BuffId);
                }
            }
            item = tech.GetEquipItemByPos(ETModel.Proto.TheWarItemPos.TwipHand);
            if (item != null && !item.IsVirtualItem)
            {
                foreach (var buff in item.BuffDescribtorList)
                {
                    buffs.Add(buff.BuffId);
                }
            }
            item = tech.GetEquipItemByPos(ETModel.Proto.TheWarItemPos.TwipHead);
            if (item != null && !item.IsVirtualItem)
            {
                foreach (var buff in item.BuffDescribtorList)
                {
                    buffs.Add(buff.BuffId);
                }
            }
            #endregion
        }

        public List<Vector2Int> GetMonsterBuffs(params string[] parmers)
        {
            int.TryParse(parmers[0], out int cellX);
            int.TryParse(parmers[1], out int cellY);

            var cell = Environment.GetLogicCell(new Vector2Int { x = cellX, y = cellY });
            if (cell is LogicCell_FootHold footHold) return footHold.GetFormBuffs();
            else return null;

        }
    }
}
