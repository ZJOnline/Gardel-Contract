using ETHotfix.Proto;
using ETModel;
using ETModel.Proto;
using Excel;
using ExcelModelBase;
using GameClass;
using HotfixExcel;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static ETHotfix.MessageBox;

namespace ETHotfix.GameManager.MistRule
{
    public class CommonRule : MistRule
    {
        public override EnumMistRuleKind RuleType => EnumMistRuleKind.EmrkCommon;

        /// <summary> 迷雾森林排行榜 </summary>
        public MistBattleRank BattleRank { get; private set; } = new MistBattleRank();
        /// <summary> 新迷雾森林排行榜 </summary>
        public MistNewRankData NewRankData { get; set; } = new MistNewRankData();
        /// <summary> 迷雾森林事件管理器 </summary>
        public MistEventManager MistEventManager { get; private set; } = new MistEventManager();
        /// <summary> 玩家积分 </summary>
        public int PlayerScore { get; private set; }

        private int _playerStamina;
        /// <summary> 玩家体力 </summary>
        public int PlayerStamina
        {
            get { return _playerStamina; }
            private set
            {
                _playerStamina = value;
                if (MistBattleEnvironment.Instance != null)
                {
                    MistBattleEnvironment.Instance.LocalPlayerStamina = value;
                }
            }
        }
        public int PlayerMaxStamina { get; private set; }
        private List<MistLevelInfo> m_levelInfo;
        /// <summary> 迷雾森林关卡信息 </summary>
        public List<MistLevelInfo> LevelInfo
        {
            get
            {
                if (m_levelInfo == null)
                {
                    m_levelInfo = new List<MistLevelInfo>();
                    foreach (MistWorldMapConfig conf in GameDoc.ExcelLoader.GetExcelData<MistWorldMapConfig>())
                    {
                        if (conf.maprule == (int)EnumMistRuleKind.EmrkCommon)
                        {
                            m_levelInfo.Add(new MistLevelInfo(conf));
                        }
                    }
                }
                return m_levelInfo;
            }
        }

        /// <summary> 每日免费进入次数最大值 </summary>
        //public int DailyFreeEntryCountMax => GameDoc.PlayerManager.VipAddition.mistfreecount;

        bool needUpdateMissionInfo = false;

        public MistWordMapInfoManager MistWordMapInfoManager { get; private set; } = new MistWordMapInfoManager();
        public int CurEnterMistMapId { get; private set; }
        public int CurSweepMistMapId { get; private set; }
        public SC_UpdateMistSweepTask SweepTaskData { get; private set; }
        private SweepTaskFinishFlag _sweepTaskFinishFlag;
        public int RemainingBuyStamiaTimes { get { return GameDocument.Instance.GameConfig.buymiststaminamaxtimes - buytimes; } }

        public IRankData SelfBossRankData { get; private set; }

        public List<IRankData> BossRankDatas { get; private set; } = new List<IRankData>();

        private int buytimes;

        public MultiKeyDictionary<MistNewbieTaskConfig> MistNewbieTaskConfig => GameDoc.ExcelLoader.GetExcelData<MistNewbieTaskConfig>();

        public MultiKeyDictionary<MistNpcTaskConfig> MistNpcTaskConfig => GameDocument.Instance.ExcelLoader.GetExcelData<MistNpcTaskConfig>();

        public Dictionary<int, MistNpcTaskData> NpcTaskDic = new Dictionary<int, MistNpcTaskData>();

        private Dictionary<int, MistScheduleData> _scheduleDic = new Dictionary<int, MistScheduleData>();

        public override void Init()
        {
            buytimes = default;
            PlayerMaxStamina = GameDocument.Instance.GameConfig.miststaminamaxnum;
            //MistEventManager.Init();
            MistWordMapInfoManager.Init();
            CurEnterMistMapId = default;
        }

        public override void Reset()
        {
            NpcTaskDic.Clear();
            BossRankDatas.Clear();
            buytimes = default;
            PlayerStamina = 0;
            PlayerScore = default;
            CurEnterMistMapId = default;
            HasAcceptedTask = false;
            NewBieTaskData = null;
            _scheduleDic.Clear();
            SweepTaskData = null;
            _sweepTaskFinishFlag = SweepTaskFinishFlag.None;
            base.Reset();
        }

        public override void Loaded()
        {
            SelfBossRankData = new RankDataUI() { Name = GameDoc.PlayerManager.PlayerName, PlayerIdx = GameDoc.PlayerManager.PlayerId, Rank = -1, Score = 0 };
            EventManager.Regist(EventId.OnMistOpenAreaBox, OnOpenAreaBox);
            EventManager.Regist(EventId.ClickNPC, OnClickNpc);
            EventManager.Regist(EventId.TouchCave, OnTouchCave);
            EventManager.Regist(EventId.ShowBusinessManStartMsgBox, OnShowBusinessManStartMsgBox);
            EventManager.Regist(EventId.ShowBusinessManChooseView, OnShowBusinessManChooseView);
            EventManager.Regist(EventId.ShowBusinessManWinView, OnShowBusinessManWinView);
            EventManager.Regist(EventId.ClickMistMazeDoor, OnClickMazeDoor);
        }

        public override void Unloaded()
        {
            SelfBossRankData = null;
            BossRankDatas.Clear();
            NpcTaskDic.Clear();
            _scheduleDic.Clear();
            needUpdateMissionInfo = true;
            NewBieTaskData = null;
            EventManager.UnRegist(EventId.OnMistOpenAreaBox, OnOpenAreaBox);
            EventManager.UnRegist(EventId.ClickNPC, OnClickNpc);
            EventManager.UnRegist(EventId.TouchCave, OnTouchCave);
            EventManager.UnRegist(EventId.ShowBusinessManStartMsgBox, OnShowBusinessManStartMsgBox);
            EventManager.UnRegist(EventId.ShowBusinessManChooseView, OnShowBusinessManChooseView);
            EventManager.UnRegist(EventId.ShowBusinessManWinView, OnShowBusinessManWinView);
            EventManager.UnRegist(EventId.ClickMistMazeDoor, OnClickMazeDoor);
        }

        public void SetVipData(MistForestRoomInfo roomInfo)
        {
            MistShowDataList = roomInfo.ShowData.ToList();
            MistVipSkill = roomInfo.VipSkillData.ToList();
        }

        public MistNpcTaskConfig FindNpcTaskConfigById(int taskId)
        {
            return MistNpcTaskConfig["id"][taskId];
        }


        private void OnClickNpc(object iNpcUnitId, object iTaskCfgId)
        {
            long npcUnitId = (long)iNpcUnitId;
            int taskCfgId = (int)iTaskCfgId;
            GameDocument.Instance.UIManager.ShowUI<MistNpcTaskView>().AcceptNpcTask(npcUnitId, taskCfgId);
        }

        private void OnOpenAreaBox(object boxUnitObj)
        {
            SelfChooseBoxUnit boxUnit = (SelfChooseBoxUnit)boxUnitObj;
            GameDocument.Instance.UIManager.ShowUI<MistBoxesSelectView>().SetData(boxUnit.UnitId, boxUnit.ConfigId, boxUnit.DeadTimeStamp, boxUnit.ClaimedOptionalBoxRewardIndexList);
        }

        private void OnTouchCave(object unitId)
        {
            long caveUnitId = (long)unitId;
            var env = MistBattleEnvironment.Instance;
            int carryId = GameDocument.Instance.GameConfig.mistclosedareacarryid;
            if (LootPack.GetItemCount(carryId) > 0)
            {
                var lootCarryCfg = GameDocument.Instance.ExcelLoader.GetExcelData<MistLootPackCarryConfig>()["id"][carryId];
                string tip = string.Format(GameDoc.StrLib[6269], ResUtil.GetResNameWithColor(lootCarryCfg.rewardtype, lootCarryCfg.rewardid));
                MessageBox.Invoke(GameDoc.StrLib[333], GameDoc.StrLib[0], MessageBoxStyleFlag.BTN_OK | MessageBoxStyleFlag.BTN_CANCEL,
                    (flag) =>
                    {
                        if (flag == MessageBoxStyleFlag.BTN_OK)
                        {
                            env.EventInvoker.RequestToClosedArea(caveUnitId);
                        }
                        else
                        {
                            env.EventInvoker.SendTouchTarget(env.LocalPlayer.UnitId, caveUnitId);
                        }
                    });
            }
            else
            {
                env.EventInvoker.SendTouchTarget(env.LocalPlayer.UnitId, caveUnitId);
            }
        }

        private void OnClickMazeDoor(object unitId, object rewardId)
        {
            long mazeDoorUnitId = (long)unitId;
            int needRewardId = (int)rewardId;
            var lootCarryCfg = GameDocument.Instance.ExcelLoader.GetExcelData<MistLootPackCarryConfig>()["id"][needRewardId];
            if (LootPack.GetItemCount(needRewardId) > 0)
            {
                MistBattleEnvironment.Instance.EventInvoker.OpenMazeDoor(mazeDoorUnitId, needRewardId);
            }
            else
            {
                TipsView.ShowTipsView(970, ResUtil.GetResNameWithColor(lootCarryCfg.rewardtype, lootCarryCfg.rewardid));
            }
        }

        public override async ETTask UpdateRequest()
        {
            await base.UpdateRequest();
            //await UpdateMistActivityInfo();
            InitMistSweepTask();
        }

        public override void ReceiveRoomInfoPostHandler()
        {
            ETModel.Proto.MessageSendHelper.CsUpdatemistlootpackinfo(new CS_UpdateMistLootPackInfo { Rule = RuleType });
        }

        /// <summary>
        /// 获得迷雾森林积分首达奖励奖项
        /// </summary>
        /// <returns></returns>
        public List<DailyMissionInfo> GetMilestoneScroeReward()
        {
            if (needUpdateMissionInfo)
            {
                needUpdateMissionInfo = false;
                ETHotfix.Proto.MessageSendHelper.SendById(ETHotfix.Proto.MessageId.CS_RefreashMistSeasonMissionPro);
            }
            return GameDoc.MissionManager.MistSeasonMissionInfos;
        }


        /// <summary>
        /// 获取玩家当前迷雾森林进入层数
        /// </summary>
        /// <returns></returns>
        public int GetMistEnterLevel()
        {
            if (GameDoc.MistBattleManager.MistEnv != null) return GameDoc.MistBattleManager.MistEnv.MapLevel;

            var playerLv = GameDocument.Instance.PlayerManager.PlayerLv;
            foreach (MistCommonConfig conf in GameDocument.Instance.ExcelLoader.GetExcelData<MistCommonConfig>())
            {
                var min = conf.entrancelevelsection[0];
                var max = conf.entrancelevelsection[1];
                if (playerLv >= min && playerLv < max)
                {
                    return conf.mistlevel;
                }
            }

            return 1;
        }

        public List<List<int>> GetBossRankReward()
        {
            var level = GameDoc.MistBattleManager.MistEnv != null ? GameDoc.MistBattleManager.MistEnv.MapLevel : 0;
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistCommonConfig>()["mistlevel"][level];
            if (config != null)
            {
                return config.bossactivityrankreward;
            }
            return new List<List<int>>();
        }
        /// <summary> 从背包里面获取能点金的道具 </summary>
        public List<MistLootPack.LootItem> GetPointGoldItems()
        {
            List<MistLootPack.LootItem> lootItems = new List<MistLootPack.LootItem>();
            var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistCommonConfig>()["mistlevel"][CurEnterMistMapId];
            if (config != null)
            {
                var allItem = LootPack.GetAllItems();
                foreach (var item in config.alchemylist)
                {
                    var info = allItem.FirstOrDefault(s => s.CarryId == item);
                    if (info != null)
                    {
                        lootItems.Add(info);
                    }
                    else
                    {
                        var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][item];
                        if (conf != null)
                        {
                            lootItems.Add(new MistLootPack.LootItem(item, conf.rewardtype, conf.rewardid, 0));
                        }
                    }
                }
            }
            return lootItems;
        }


        /// <summary> 更新活动信息</summary>
        /// <returns></returns>
        async ETTask UpdateMistActivityInfo()
        {
            MistEventManager.FinishedMissionCache.Clear();
            var response = await ETHotfix.Proto.MessageSendHelper.CsClaimmisttimelimitmission(new ETHotfix.Proto.CS_ClaimMistTimeLimitMission());
            if (response.RetCode.RetCode_ == Proto.RetCodeEnum.RceSuccess)
            {
                MistEventManager.UpdateEvent(response.AlreadyFinishedAndClaimed, response.CurMission);
            }
        }

        public async void ClaimMistTargetMissionReward(int iMissionId)
        {
            var response = await ETHotfix.Proto.MessageSendHelper.CsClaimmisttargetmissionreward(new CS_ClaimMistTargetMissionReward() { MissionId = iMissionId });
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                var mapInfo = GetEnterMapMistInfo();
                if (mapInfo != null)
                {
                    var mission = mapInfo.MapTargetMissions.FirstOrDefault(s => s.MisisonId == iMissionId);
                    if (mission != null)
                        mission.Updata(MissionStatusEnum.MseFinishedAndClaim, mission.MaxStep);
                    EventManager.Dispatch(HotfixEventId.MistMapTargetMissionChanged);
                }
            }
        }


        public async ETTask<bool> AcceptNpcTask(long npcUnitid)
        {
            var response = await ETModel.Proto.MessageSendHelper.CsAcceptnpctask(new CS_AcceptNpcTask() { NpcId = npcUnitid });
            if (response.RetCode == MistRetCode.MrcSuccess)
            {
                return true;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
            return false;
        }


        public async ETTask<bool> ClaimNpcTaskReward(int taskId)
        {
            var response = await ETModel.Proto.MessageSendHelper.CsClaimnpctaskreward(new CS_ClaimNpcTaskReward() { TaskId = taskId });
            if (response.RetCode == MistRetCode.MrcSuccess)
            {
                MistNpcTaskData data;
                NpcTaskDic.TryGetValue(taskId, out data);
                if (data != null)
                {
                    data.TaskState = EnumNpcTaskState.EntsFinishAndClaimed;
                }
                return true;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
            return false;
        }


        /// <summary> 开始点金 </summary>
        public async ETTask<bool> Startalchemy(int CarryId)
        {
            var response = await ETModel.Proto.MessageSendHelper.CsStartalchemy(new CS_StartAlchemy() { ExchangeRewardId = CarryId });
            if (response.RetCode == MistRetCode.MrcSuccess)
            {
                var item = GameDoc.MistBattleManager.MistAlchemyDatas.FirstOrDefault(s => s.ExchangeRewardId == CarryId);
                if (item != null)
                {
                    item.RewardIdList.Clear();
                    item.RewardIdList.AddRange(response.RewardId);
                }
                else
                {
                    GameDoc.MistBattleManager.MistAlchemyDatas.Add(new MistAlchemyData() { ExchangeRewardId = CarryId, RewardIdList = response.RewardId });
                }
                return true;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
            return false;
        }

        /// <summary> 点金完成</summary>
        public async ETTask<bool> Choosealchemyreward(int iRewardId, int CarryId, bool isShow = true)
        {
            var response = await ETModel.Proto.MessageSendHelper.CsChoosealchemyreward(new CS_ChooseAlchemyReward() { AlchemyRewardId = iRewardId, ChooseRewardId = CarryId });
            if (response.RetCode == MistRetCode.MrcSuccess)
            {
                var item = GameDoc.MistBattleManager.MistAlchemyDatas.FirstOrDefault(s => s.ExchangeRewardId == iRewardId);
                GameDoc.MistBattleManager.MistAlchemyDatas.Remove(item);
                var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][CarryId];
                if (conf != null && isShow)
                {
                    var rewardView = new RewardView(conf.rewardtype, conf.rewardid, 0);
                    var list = new List<RewardView>();
                    list.Add(rewardView);
                    CommGetView.Invoke(list);
                }
                return true;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
            return false;
        }


        public async void Buymiststamina()
        {
            var response = await ETModel.Proto.MessageSendHelper.CsBuymiststamina(new CS_BuyMistStamina() { });
            if (response.RetCode == MistRetCode.MrcSuccess)
            {
                buytimes = response.DailyBuyTimes;
                EventManager.Dispatch(HotfixEventId.BuyTicketTimesChange, RemainingBuyStamiaTimes);
                TipsView.ShowTipsView(GameDoc.StrLib[898]);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }

        public MapInfo GetSweepMistInfo()
        {
            return MistWordMapInfoManager.GetMapInfo(CurSweepMistMapId);
        }
        public MapInfo GetEnterMapMistInfo()
        {
            return MistWordMapInfoManager.GetMapInfo(CurEnterMistMapId);
        }


        public async void SweepMistReward()
        {
            var response = await ETModel.Proto.MessageSendHelper.CsSweepmistreward(new CS_SweepMistReward());
            if (response.RetCode == MistRetCode.MrcSuccess)
            {
                EventManager.Dispatch(HotfixEventId.MistMapInfoSweepChanged);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }


        [MessageHandler(ETModel.Proto.MessageId.SC_UpdateMistBaseInfo)]
        void OnReceiveUpdateMistBaseInfo(SC_UpdateMistBaseInfo msg)
        {
            BattleRank.SeasonEndTime = CommonTools.BaseTime.AddMilliseconds(msg.SeasonEndTime);
            BattleRank.SeasonStartTime = CommonTools.BaseTime.AddMilliseconds(msg.SeasonStartTime);

            NewRankData.SeasonEndTime = CommonTools.BaseTime.AddMilliseconds(msg.SeasonEndTime);
            NewRankData.SeasonStartTime = CommonTools.BaseTime.AddMilliseconds(msg.SeasonStartTime);
            buytimes = msg.DailyBuyStaminaTimes;
            UpdateStamina(msg.Stamina);
        }

        private void UpdateStamina(int stamina)
        {
            PlayerStamina = stamina;
            EventManager.Dispatch(HotfixEventId.MistLocalPlayerStaminaChanged);
        }

        [MessageHandler(ETModel.Proto.MessageId.SC_UpdateMistStamina)]
        void onReceiveUpdateMistStamina(SC_UpdateMistStamina msg)
        {
            UpdateStamina(msg.Stamina);
        }

        [MessageHandler(ETHotfix.Proto.MessageId.SC_UpdateMistTargetMission)]
        void OnReceiveUpdateMistTargetMission(SC_UpdateMistTargetMission msg)
        {
            var mapinfo = MistWordMapInfoManager.GetEnterMapInfo();
            if (mapinfo != null)
            {
                mapinfo.TargetUpate(msg.TargetMission);
            }
            EventManager.Dispatch(HotfixEventId.MistMapTargetMissionChanged);
        }


        [MessageHandler(ETModel.Proto.MessageId.SC_UpdateMistActivityBossState)]
        void scMistActivityBossSettleData(SC_UpdateMistActivityBossState msg)
        {
            EventManager.Dispatch(HotfixEventId.MistBossState, msg.BossType, msg.BossState);
            //boss开始的时候清楚上一次的伤害排行榜
            if (msg.BossState == 1)
            {
                BossRankDatas.Clear();
                EventManager.Dispatch(HotfixEventId.MistBossRankChanged);
            }
        }

        [MessageHandler(ETModel.Proto.MessageId.SC_UpdateMistBossDmgRankData)]
        async void scUpdateMistBossDmgRankData(SC_UpdateMistBossDmgRankData msg)
        {
            await Awaiters.Until(() => SelfBossRankData != null);
            BossRankDatas.Clear();
            foreach (var item in msg.RankData)
            {
                if (item.PlayerIdx == GameDoc.PlayerManager.PlayerId)
                {
                    SelfBossRankData.Rank = item.Rank + 1;
                    SelfBossRankData.Score = item.Damage;
                }
                BossRankDatas.Add(new RankDataUI() { Name = item.PlayerName, PlayerIdx = item.PlayerIdx, Rank = item.Rank + 1, Score = item.Damage, NewTitle = item.NewTitleId });
            }
            EventManager.Dispatch(HotfixEventId.MistBossRankChanged);
        }

        [MessageHandler(ETModel.Proto.MessageId.SC_UpdateNpcTask)]
        void scUpdateNpcTask(SC_UpdateNpcTask msg)
        {
            foreach (var item in msg.NpcTask)
            {
                if (!NpcTaskDic.ContainsKey(item.TaskId))
                {
                    NpcTaskDic.Add(item.TaskId, item);
                }
                else
                {
                    NpcTaskDic[item.TaskId] = item;
                }
            }
            EventManager.Dispatch(HotfixEventId.MistNpcTaskChanged);
        }

        [MessageHandler(ETModel.Proto.MessageId.SC_LavaBadgeCombine)]
        async void TocLavaBadgeCombine(SC_LavaBadgeCombine toc)
        {
            EventManager.Dispatch(EventId.OnMistLavaBadgeCombine, toc.RewardCfgId);
            if (Manager.Initer == null)
            {
                await Awaiters.Until(() => Manager.Initer != null);
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[6436], MessageBox.MessageBoxStyleFlag.BTN_OK);
            }
        }


        #region 迷雾森林事件
        [MessageHandler(ETModel.Proto.MessageId.SC_UpdateScheduleInfo)]
        void TocUpdateScheduleInfo(SC_UpdateScheduleInfo toc)
        {
            foreach (var data in toc.ScheduleData)
            {
                if (_scheduleDic.TryGetValue(data.CfgId, out MistScheduleData oldData))
                {
                    if (Manager.Initer != null)
                    {
                        if (oldData.IsOpen && !data.IsOpen)
                        {
                            if (data.CfgId == (int)MistScheduleTypeEnum.MsteFateDoor)
                                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[6436], MessageBox.MessageBoxStyleFlag.BTN_OK);
                        }
                    }
                    _scheduleDic[data.CfgId] = data;
                }
                else
                {
                    _scheduleDic.Add(data.CfgId, data);
                }
            }
        }

        public MistScheduleData GetScheduleData(int scheduleCfgId)
        {
            if (_scheduleDic.TryGetValue(scheduleCfgId, out MistScheduleData data))
            {
                return data;
            }
            return null;
        }

        public Dictionary<int, MistScheduleData> ScheduleDic => _scheduleDic;
        #endregion


        #region 扫荡任务
        public enum SweepTaskFinishFlag
        {
            None,
            Finish,
            FinishLast,
        }

        void InitMistSweepTask()
        {
            ETHotfix.Proto.MessageSendHelper.SendById(ETHotfix.Proto.MessageId.CS_UpdateMistSweepTask);
        }

        [MessageHandler(ETHotfix.Proto.MessageId.SC_UpdateMistSweepTask)]
        void TocUpdateMistSweepTask(SC_UpdateMistSweepTask msg)
        {
            var oldData = SweepTaskData;
            SweepTaskData = msg;
            CurEnterMistMapId = msg.CurEnterMistMapId;
            CurSweepMistMapId = msg.CurEnterMistMapId;
            //CurSweepMistMapId = msg.CurIndex >= msg.TotalSize - 1 ? msg.CurEnterMistMapId : msg.CurEnterMistMapId - 1;
            CheckShowOpenFlag();
            CheckSweepMistFinish(oldData, SweepTaskData);
            EventManager.Dispatch(HotfixEventId.UpdateMistSweepTask);
        }

        public void CheckShowOpenFlag()
        {
            if (CurEnterMistMapId > 1 && GameDoc.UIManager.IsUIViewShowing<MistForestBattleUI>() == false)
            {
                int OldId = PlayerPrefsUtils.GetInt(PlayerPrefsUtils.MistForestOpenFlag);
                if (OldId != CurEnterMistMapId)
                {
                    GameDoc.UIManager.ShowWindowWithSequence<FunctionOpenView>((obj) =>
                    {
                        var infoCfg = GameDocument.Instance.HotfixExcelLoader.GetExcelData<Hotfix_MistWordMapInfoConfig>()["mapid"][CurEnterMistMapId];
                        (obj as FunctionOpenView).SetData(GameDoc.StrLib[infoCfg.name], infoCfg.unlockicon, FunctionOpenView.TitleEffectEnum.Mist);

                    });
                    PlayerPrefsUtils.SetInt(PlayerPrefsUtils.MistForestOpenFlag, CurEnterMistMapId);
                }
            }
        }

        private void CheckSweepMistFinish(SC_UpdateMistSweepTask oldData, SC_UpdateMistSweepTask newData)
        {
            if (oldData != null && oldData.CurSweepMission != null)
            {
                if (newData.CurSweepMission != null)
                {
                    if (oldData.CurSweepMission.CfgId != newData.CurSweepMission.CfgId)
                    {
                        _sweepTaskFinishFlag = SweepTaskFinishFlag.Finish;
                    }
                    else if (newData.RewardMissionState == MissionStatusEnum.MseFinished)
                    {
                        _sweepTaskFinishFlag = SweepTaskFinishFlag.FinishLast;
                    }
                }
                else
                {
                    _sweepTaskFinishFlag = SweepTaskFinishFlag.FinishLast;
                }
                TryShowSweepTaskFinishView();
            }
        }

        public void TryShowSweepTaskFinishView()
        {
            if (_sweepTaskFinishFlag != SweepTaskFinishFlag.None && GameDocument.Instance.UIManager.IsUIViewShowing<MistForestBattleUI>())
            {
                GameDocument.Instance.UIManager.ShowUI<MistLineTaskFinishView>().SetData(_sweepTaskFinishFlag);
                _sweepTaskFinishFlag = SweepTaskFinishFlag.None;
            }
        }
        #endregion


        #region 新手任务
        public bool HasAcceptedTask { get; private set; }
        public TargetMission NewBieTaskData { get; private set; }
        public void AcceptMistNewbieTask()
        {
            ETHotfix.Proto.MessageSendHelper.SendById(ETHotfix.Proto.MessageId.CS_AcceptMistNewbieTask);
        }
        [MessageHandler(ETHotfix.Proto.MessageId.SC_UpdateMistNewbieTask)]
        private void SC_UpdateMistNewbieTask(SC_UpdateMistNewbieTask sC_Update)
        {
            //新手任务只能在第一层做 
            if (GameDoc.MistBattleManager.MapId == 1)
            {
                bool oldState = HasAcceptedTask;
                int oldTaskId = NewBieTaskData == null ? 0 : NewBieTaskData.CfgId;
                HasAcceptedTask = sC_Update.HasAcceptedTask;
                NewBieTaskData = sC_Update.TaskData;
                int newTaskid = NewBieTaskData == null ? 0 : NewBieTaskData.CfgId;
                EventManager.Dispatch(EventId.OnMistNewBieTaskStateChanged);
                EventManager.Dispatch(HotfixEventId.MistMapNewbieTaskChanged);
                if (NewBieTaskData.Status == MissionStatusEnum.MseFinished)
                {
                    GameDoc.UIManager.ShowUI<MistNBTaskView>();
                }
                if (oldTaskId != 0 && oldTaskId != newTaskid)
                {
                    EventManager.Dispatch(HotfixEventId.FinishAnyMistNBTask);
                }
                if (oldState != HasAcceptedTask && HasAcceptedTask)
                {
                    EventManager.Dispatch(HotfixEventId.AcceptMistNBTask);
                }
            }
        }

        public async ETTask<bool> ClaimmistNewbieTaskReward()
        {
            var response = await ETHotfix.Proto.MessageSendHelper.CsClaimmistnewbietaskreward(new CS_ClaimMistNewbieTaskReward());
            if (response.RetCode.RetCode_ == RetCodeEnum.RceSuccess)
            {
                NewBieTaskData = null;
                EventManager.Dispatch(HotfixEventId.MistMapNewbieTaskChanged);
                return true;
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode.RetCode_);
                return false;
            }
        }

        public void RequestFinishCurMistDialog()
        {
            if (NewBieTaskData != null)
            {
                TosFinishMistDialog(NewBieTaskData.CfgId);
            }
        }

        private void TosFinishMistDialog(int taskId)
        {
            ETHotfix.Proto.MessageSendHelper.Send(new CS_FinishMistDialog() { TaskId = taskId });
        }

        public bool CanAcceptOrCommitNewbieTask()
        {
            return NewBieTaskData != null && (!HasAcceptedTask || NewBieTaskData.Status == MissionStatusEnum.MseFinished);
        }

        public bool CanShowNbNpcDynamicBtn()
        {
            if (NewBieTaskData != null)
            {
                var cfg = GetMistNewbieTaskConfigById(NewBieTaskData.CfgId);
                if (cfg != null && cfg.isshowdynamicbtn)
                    return true;
            }
            return CanAcceptOrCommitNewbieTask();
        }
        public MistNewbieTaskConfig GetMistNewbieTaskConfigById(int id)
        {
            var config = MistNewbieTaskConfig["id"][id];
            return config;
        }
        #endregion

        #region 贪欲商人
        private void OnShowBusinessManStartMsgBox(object unitId)
        {
            long targetId = (long)unitId;
            GameDoc.UIManager.ShowUI<MistBusinessEntranceMessageBox>().SetInfo(targetId);
        }

        private void OnShowBusinessManChooseView(object unitId, object digitData)
        {
            long targetId = (long)unitId;
            int digit = (int)digitData;
            GameDoc.UIManager.ShowUI<MistChooseBusinessWindow>().InitView(targetId, digit);
        }

        private void OnShowBusinessManWinView(object unitId)
        {
            long targetId = (long)unitId;
            GameDoc.UIManager.ShowUI<MistBusinessMessageBox>().SetInfo(targetId, true);
        }

        public List<RewardView> GetBusinessManRewardList(int cfgId, int finshedTimes)
        {
            if (finshedTimes == 0)
            {
                Debug.LogError("finshedTimes 不能为0");
                return null;
            }
            var it = GameDoc.ExcelLoader.GetExcelData<Excel.MistBusinessManReward>()["id"][cfgId];
            List<RewardView> rewardViews = new List<RewardView>();
            List<int> list = it.finishreward[finshedTimes - 1];
            var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][list[0]];
            var number = list[1];
            var rewardview = new RewardView(conf.rewardtype, conf.rewardid, number);
            rewardViews.Add(rewardview);
            return rewardViews;
        }
        public List<RewardView> GetBusinessManLoseRewardList(int cfgId)
        {
            var it = GameDoc.ExcelLoader.GetExcelData<Excel.MistBusinessManReward>()["id"][cfgId];
            List<RewardView> rewardViews = new List<RewardView>();
            foreach (var item in it.failedreward)
            {
                var id = item[0];
                var number = item[1];
                var conf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][id];
                var rewardview = new RewardView(conf.rewardtype, conf.rewardid, number);
                rewardViews.Add(rewardview);
            }
            return rewardViews;
        }

        //最后一次猜测成功，读取配置显示奖励
        private void ShowMistBusinessGetAwardView(long targetId, SC_BusinessManResult msg)
        {
            var businessMan = (MistBattleEnvironment.Instance.GetUnitById(targetId) as BusinessManUnit);
            if (businessMan != null)
            {
                int maxTime = businessMan.MaxTimes;
                int finshedTimes = maxTime - msg.RemainTimes;
                string tip = string.Format(GameDoc.StrLib[6277], finshedTimes);
                var rewardViews = GetBusinessManRewardList(businessMan.ConfigId, finshedTimes);
                var view = CommGetView.Invoke(rewardViews);
                view.ShowTipContent(tip);
            }
        }
        public void ShowMistBusinessFaildGetAwardView(long targetId, SC_BusinessManResult msg)
        {
            var businessMan = (MistBattleEnvironment.Instance.GetUnitById(targetId) as BusinessManUnit);
            if (businessMan != null)
            {
                GameDocument.Instance.UIManager.ShowUI<MistBusinessMessageBox>().SetInfo(targetId, msg.Result, GetBusinessManLoseRewardList(businessMan.ConfigId));
            }
        }
        [MessageHandler(ETModel.Proto.MessageId.SC_BusinessManResult)]
        void scBusinessManResult(SC_BusinessManResult msg)
        {
            long targetId = msg.TargetId;
            GameDoc.UIManager.GetUIViewModel<MistChooseBusinessWindow>()?.SetResult(msg, () =>
            {
                //最后一次猜测成功，读取配置显示奖励
                if (msg.RemainTimes == 0 && msg.Result == true)
                {
                    ShowMistBusinessGetAwardView(targetId, msg);
                }
                //未猜完或者猜测失败
                else
                {
                    ShowMistBusinessFaildGetAwardView(targetId, msg);
                }
            });
        }

        [MessageHandler(ETModel.Proto.MessageId.SC_BusinessManReward)]
        void scBusinessManReward(SC_BusinessManReward msg)
        {
            string tip = string.Format(GameDoc.StrLib[6277], msg.GuessTimes);
            var businessMan = (MistBattleEnvironment.Instance.GetUnitById(msg.TargetId) as BusinessManUnit);
            if (businessMan != null)
            {
                var rewardViews = GetBusinessManRewardList(businessMan.ConfigId, msg.GuessTimes);
                var view = CommGetView.Invoke(rewardViews);
                view.ShowTipContent(tip);
            }
        }
        #endregion
        #region 擂台赛特权
        public List<MistShowData> MistShowDataList = new List<MistShowData>();
        public List<MistVipSkillData> MistVipSkill = new List<MistVipSkillData>();
        public MistVipSkillData GetSkillByType(MistSkillType skillType)
        {
            foreach (ETModel.Proto.MistVipSkillData item in MistVipSkill)
            {
                var cfg = GameDocument.Instance.ExcelLoader.GetExcelData<MistPlayerSkillCfg>()["id"][item.SkillId];
                if (cfg.type == (int)skillType)
                {
                    return item;
                }
            }
            return null;
        }
        public void UseMistVipSkill(int skillId, string skillParam)
        {
            ETModel.Proto.MessageSendHelper.Send(new CS_UseMistVipSkill() { SkillId = skillId, SkillParam = skillParam });
        }
        [MessageHandler(ETModel.Proto.MessageId.SC_UseMistVipSkill)]
        public void OnUseMistVipSkill(SC_UseMistVipSkill response)
        {
            if (response.RetCode == MistRetCode.MrcSuccess)
            {
                var item = MistVipSkill.FirstOrDefault((s) => s.SkillId == response.SkillId);
                bool isUseSkill = false;
                if (item != null)
                {
                    item.ExpireTimestamp = response.ExpireTimestamp;
                    if (item.SkillStack > response.SkillStack)
                    {
                        isUseSkill = true;
                    }
                    item.SkillStack = response.SkillStack;
                }
                EventManager.Dispatch(HotfixEventId.UseMistSkill, response.SkillId, isUseSkill);
            }
            else
            {
                TipsView.ShowTipsView(response.RetCode);
            }
        }
        [MessageHandler(ETModel.Proto.MessageId.SC_UpdateMistShowData)]
        public void OnUpdateMistShowData(SC_UpdateMistShowData msg)
        {
            switch (msg.UpdateType)
            {
                case 0:
                    MistShowDataList = msg.ShowData.ToList();
                    break;
                case 1:
                    MistShowDataList.AddRange(msg.ShowData.ToList());
                    break;
                case 2:
                    foreach (var item in msg.ShowData)
                    {
                        var it = MistShowDataList.FirstOrDefault((s) => s.TargetId == item.TargetId);
                        MistShowDataList.Remove(it);
                    }
                    break;
            }
            EventManager.Dispatch(HotfixEventId.MistUpdateMiniMapData);

        }
        #endregion

    }

    public interface IRankData
    {
        string PlayerIdx { get; set; }
        int Rank { get; set; }
        string Name { get; set; }
        long Score { get; set; }
        int NewTitle { get; set; }
    }
    public interface IRankRewardData
    {
        List<List<int>> RewardList { get; set; }
        int RankStart { get; set; }
        int RankEnd { get; set; }
    }

}
