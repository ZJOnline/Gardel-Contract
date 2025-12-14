using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Battle.CMD;
using FightLogic_Hotfix.Scripts.Battle.Map;
using FightLogic_Hotfix.Scripts.Battle.Trigger;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using FightLogic_Model.Scripts.Core.Math.Random;
using Google.Protobuf.Collections;
using System;
using System.Collections.Generic;
using static EventBattleComponent;

namespace FightLogic_Hotfix.Scripts.Battle
{
    public class BattleLogic
    {
        private bool _isDispose = false;
        //随机数
        private PRandom _random;

        //战斗单位管理
        public LogicObjectManager LogicObjectManager { private set; get; }
        public LogicObjectHandler LogicObjectHandler { private set; get; }

        private List<BattleComponentBase> _componentList = new List<BattleComponentBase>();
        //时间
        public BattleTimeComponent TimeComponent { private set; get; }
        //事件
        public EventBattleComponent EventComponent { private set; get; }
        //伤害计算
        public ComputeBattleComponent ComputeComponent { private set; get; }
        //镜像处理
        public MirrorBattleComponent MirrorComponent { private set; get; }
        //关键帧记录
        public FrameRecorderBattleComponent RecordComponent { private set; get; }
        //统计
        public StatisticBattleComponent StatisticComponent { private set; get; }
#if UNITY_EDITOR
        public EditorStatisticBattleComponent EditorStatisticComponent { private set; get; }
#endif
        //战斗规则管理
        public RuleBattleComponent RuleComponent { private set; get; }
        //阵营buff管理
        public BuffBattleComponent BuffComponent { private set; get; }
        //地图
        public MapBattleComponent MapComponent { private set; get; }
        //战斗结果参数监听
        public ResultParamBattleComponent ResultParamComponent { private set; get; }
        //刷怪和结果判定
        public TriggerBattleComponent TriggerComponent { private set; get; }
        //羁绊管理
        public BondBattleComponent BondComponent { private set; get; }
        //天平系统
        public BalanceBattleComponent BalanceComponent { private set; get; }
        //掉线管理
        private OfflineBattleComponent OfflineComponent { set; get; }

        //战斗数据
        private FightStartData _fightStartData;//战斗初始数据
        private CampEnum _selfCamp;//己方阵营
        private CampEnum _enemyCamp;//敌方阵营
        private Basement _selfBasementCfg;
        private Basement _enemyBasementCfg;

        private DictList<CampEnum, BattlePlayer> _playerDic;//双方角色数据
        private Dictionary<CampEnum, List<LogicPetData>> _petDataDic = new Dictionary<CampEnum, List<LogicPetData>>();//双方阵容数据
        private Dictionary<CampEnum, int> _onBattlePetMaxNumDic = new Dictionary<CampEnum, int>();

        //战斗逻辑数据
        private bool _isFinish = false;
        private bool _isStart = false;

        private long _gid = 0;
        private int _frameCount = 0;
        private int _winCamp;

        //战斗配置数据
        private FightMake _fightMakeConfig;
        private FightMapConfig _fightMapConfig;
        public readonly Fix64 DragDropPetCD;//拖拽宠物Cd


        public BattleLogic()
        {
            DragDropPetCD = LogicConfigManager.Instance.GameConfig.dragpetcd;
            AddComponents();
        }

        private void AddComponents()
        {
            TimeComponent = AddComponent<BattleTimeComponent>();
            EventComponent = AddComponent<EventBattleComponent>();
            ComputeComponent = AddComponent<ComputeBattleComponent>();
            MirrorComponent = AddComponent<MirrorBattleComponent>();
            MapComponent = AddComponent<MapBattleComponent>();
            RecordComponent = AddComponent<FrameRecorderBattleComponent>();
            StatisticComponent = AddComponent<StatisticBattleComponent>();
            RuleComponent = AddComponent<RuleBattleComponent>();
            BuffComponent = AddComponent<BuffBattleComponent>();
            ResultParamComponent = AddComponent<ResultParamBattleComponent>();
            TriggerComponent = AddComponent<TriggerBattleComponent>();
            BondComponent = AddComponent<BondBattleComponent>();
            BalanceComponent = AddComponent<BalanceBattleComponent>();
            OfflineComponent = AddComponent<OfflineBattleComponent>();

            LogicObjectManager = new LogicObjectManager(this);
            LogicObjectHandler = new LogicObjectHandler();

#if UNITY_EDITOR
            EditorStatisticComponent = AddComponent<EditorStatisticBattleComponent>();
#endif
        }

        private void RemoveComponents()
        {
            for (var i = 0; i < _componentList.Count; i++)
            {
                _componentList[i].Dispose();
            }
            ComputeComponent = null;
            MirrorComponent = null;
            MapComponent = null;
            RecordComponent = null;
            StatisticComponent = null;
            RuleComponent = null;
            BuffComponent = null;
            ResultParamComponent = null;
            TriggerComponent = null;
            BondComponent = null;
            EventComponent = null;
            TimeComponent = null;
            OfflineComponent = null;
#if UNITY_EDITOR
            EditorStatisticComponent = null;
#endif
        }


        public void SetData(FightStartData fightStartData)
        {
            EventComponent.Dispatch(ETModel.EventId.OnEnterBattle, fightStartData.fightMakeId);
            _fightStartData = fightStartData;
            _random = new PRandom((uint)_fightStartData.randSeed);
            InitBaseData();
            TimeComponent.SetData(_fightMakeConfig);
            RuleComponent.SetData(fightStartData.ruleType);
            MapComponent.SetMap(_fightMapConfig.id);
            ResultParamComponent.SetParams(fightStartData.fightParams);
            InitPlayerCtrl();
            TriggerComponent.InitTrigger();
            InitObjects();
            InitPetDatas();
            BondComponent.SetData();
            BuffComponent.SetData();
            BalanceComponent.SetData(fightStartData.battleSubType);
            TriggerComponent.TryTriggerMonster();
        }

        public void SetRandSeed(uint seed)
        {
            _random = new PRandom(seed);
        }

        public void Dispose()
        {
            try
            {
                if (!_isDispose)
                {
                    _isDispose = true;
                    DisposeBaseData();
                    DisposePlayerData();
                    DisposeObjects();
                    DisposePetDatas();
                    RemoveComponents();
                }
            }
            catch (Exception e)
            {
                Log.Error(e.ToString());
            }
        }


        private T AddComponent<T>() where T : BattleComponentBase, new()
        {
            T component = new T();
            _componentList.Add(component);
            component.Init(this);
            return component;
        }

        private void InitBaseData()
        {
            _selfCamp = _fightStartData.camp;
            _enemyCamp = _selfCamp == CampEnum.Blue ? CampEnum.Red : CampEnum.Blue;
            _fightMakeConfig = LogicConfigManager.Instance.FightMake_id[_fightStartData.fightMakeId];
            _fightMapConfig = LogicConfigManager.Instance.FightMapConfig_id[_fightMakeConfig.mapid];
            _selfBasementCfg = LogicConfigManager.Instance.Basement_id[_fightMapConfig.selfbasementid];
            _enemyBasementCfg = LogicConfigManager.Instance.Basement_id[_fightMapConfig.enemybasementid];
            _onBattlePetMaxNumDic[CampEnum.Blue] = GetOnBattlePetMaxNumByCamp(CampEnum.Blue);
            _onBattlePetMaxNumDic[CampEnum.Red] = GetOnBattlePetMaxNumByCamp(CampEnum.Red);
        }

        private void DisposeBaseData()
        {
            _fightMakeConfig = null;
            _onBattlePetMaxNumDic.Clear();
        }

        private void InitPlayerCtrl()
        {
            if (_fightStartData.playerInfoList != null)
            {
                _playerDic = new DictList<CampEnum, BattlePlayer>();
                for (var i = 0; i < _fightStartData.playerInfoList.Count; i++)
                {
                    var playerInfo = _fightStartData.playerInfoList[i];
                    var player = new BattlePlayer(this, playerInfo);
                    _playerDic.Add(playerInfo.camp, player);
                }
            }
        }


        private void DisposePlayerData()
        {
            for (int i = 0, count = _playerDic.Count; i < count; i++)
            {
                _playerDic.GetValueByIndex(i).Dispose();
            }
            _playerDic.Clear();
            _playerDic = null;
        }


        //双方阵容数据缓存
        private void InitPetDatas()
        {
            if (_fightStartData.battleId > 0)
            {
                _petDataDic[SelfCamp] = GetPlayer(SelfCamp).AllCardList;
                var enemeyPlayerControl = GetPlayer(EnemyCamp);
                if (enemeyPlayerControl != null)
                {
                    _petDataDic[EnemyCamp] = enemeyPlayerControl.AllCardList;

                }
                else
                {
                    _petDataDic[EnemyCamp] = new List<LogicPetData>();
                }
                _petDataDic[EnemyCamp].AddRange(TriggerComponent.AllMonsterDataList);
            }
        }

        private void DisposePetDatas()
        {
            _petDataDic.Clear();
            _petDataDic = null;
        }


        public void Update(List<IFightCMD> list)
        {
            //过滤不可操作时收到非法操作帧
            if (list != null)
            {
                for (var i = list.Count - 1; i >= 0; i--)
                {
                    if (!list[i].CheckExternalInput(this))
                    {
                        list.RemoveAt(i);
                    }
                }
            }

            if (!IsFinish)
            {
                RecordComponent?.Record(_frameCount, list);
                ProcessCMD(list, IsReady);
#if !FightLogic && UNITY_EDITOR
                if (list != null && list.Count > 0 && UnityEngine.Application.isPlaying)
                {
                    EventManager.Dispatch(EventId.PrintCheckParam);
                }
#endif
                _frameCount++;
            }

            var deltaTime = TimeComponent.OnUpdate(GameDefine.TimePerFrame);
            if (IsReady)
            {
                LogicUpdate(deltaTime);
            }
        }

        public void UpdateAutoOp(IFightCMD cmd)
        {
            if (IsFinish)
                return;
            if (!IsReady)
            {
                ProcessCMD(cmd, false);
            }
            else
            {
                ProcessCMD(cmd, true);
            }
        }

        private void LogicUpdate(Fix64 deltaTime)
        {
            LogicObjectManager.OnUpdate(deltaTime);
            if (!IsFinish)
            {
                TriggerComponent.OnUpdate(deltaTime);
                BuffComponent.OnUpdate(deltaTime);
                if (_playerDic != null)
                {
                    for (int i = 0, count = _playerDic.Count; i < count; i++)
                    {
                        _playerDic.GetValueByIndex(i).Update(deltaTime);
                    }
                }
            }
        }

        public void OnFinish(BattleResultEnum result, bool isTimeOut = false, bool isGm = false)
        {
            WinCampEnum winCamp = ResultToWinCamp(result);
            OnFinish(winCamp, isTimeOut, isGm);
        }

        internal void OnFinish(WinCampEnum winCampEnum, bool isTimeOut, bool isGm)
        {
            if (PlayMode == BattlePlayMode.EditSkill)
                return;
            if (!IsFinish)
            {
                IsFinish = true;
                _winCamp = (int)winCampEnum;
                CastEvent(BattleEvent.TriggerBattleResult, isTimeOut, isGm);
                EventComponent.Dispatch(ETModel.EventId.BattleResult, winCampEnum, isGm);
            }
        }

        public void ForceFinish(int winCamp)
        {
            IsFinish = true;
            _winCamp = winCamp;
            LogicLiveObject liveObject;
            for (int i = 0, count = AllLiveObjects.Count; i < count; i++)
            {
                liveObject = AllLiveObjects.GetValueByIndex(i);
                liveObject.EnableAI(false);
                liveObject.StopPath();
            }
        }


        public WinCampEnum ResultToWinCamp(BattleResultEnum result)
        {
            WinCampEnum winCamp = WinCampEnum.Null;
            switch (result)
            {
                case BattleResultEnum.Draw:
                    winCamp = WinCampEnum.Draw;
                    break;
                case BattleResultEnum.Win:
                    winCamp = (WinCampEnum)SelfCamp;
                    break;
                case BattleResultEnum.Lose:
                    winCamp = (WinCampEnum)EnemyCamp;
                    break;
                case BattleResultEnum.Surrender:
                    winCamp = WinCampEnum.Surrender;
                    break;
            }
            return winCamp;
        }

        /// <summary>
        /// -1为平局，PVE中1为玩家胜利，2为怪物胜利，3为玩家投降
        /// </summary>
        public BattleResultEnum WinCampToResult(WinCampEnum winCamp)
        {
            if (winCamp == (WinCampEnum)SelfCamp)
            {
                return BattleResultEnum.Win;
            }
            if (winCamp == (WinCampEnum)EnemyCamp)
            {
                return BattleResultEnum.Lose;
            }
            else if (winCamp == WinCampEnum.Draw)
            {
                return BattleResultEnum.Draw;
            }
            else
            {
                return BattleResultEnum.Lose;
            }
        }

        //配置配错的保底处理，如果进入的PVE战斗没有怪物，并且没有基地，直接胜利
        private void CheckPVENoMonster()
        {
            if (PlayMode != BattlePlayMode.EditSkill
                && BattleType == C_BattleTypeEnum.PVE
                && !HasBasement(CampEnum.Red)
                && LeftMonsterCount <= 0)
            {
                OnFinish(BattleResultEnum.Win, false);
            }
        }

        //玩家镜像没宠物时，直接胜利
        //private void CheckRobotNoPets()
        //{
        //    if (BattleType == C_BattleTypeEnum.PVE && PlayMode != BattlePlayMode.Playback)
        //    {
        //        var enemyCtrl = GetPlayerCtrl(EnemyCamp);
        //        if (enemyCtrl.AllCardList.Count == 0)
        //        {
        //            OnFinish(BattleResultEnum.Win, false);
        //        }
        //    }
        //}

        #region 处理命令
        internal void ProcessCMD(List<IFightCMD> list, bool isReady)
        {
            if (list == null)
                return;

            for (var i = 0; i < list.Count; i++)
            {
                ProcessCMD(list[i], isReady);
            }
        }

        internal void ProcessCMD(IFightCMD cmd, bool isReady)
        {
            if (IsFinish)
                return;

            cmd.Excuete(this, isReady);
        }
        #endregion


        #region LogicObject
        internal void InitObjects()
        {
            if (MapComponent != null)
            {
                AddBasement(CampEnum.Blue, MapComponent.Basement1Pos);
                AddBasement(CampEnum.Red, MapComponent.Basement2Pos);
            }
        }

        internal void AddBasement(CampEnum camp, FixVector3 pos)
        {
            if (!HasBasement(camp))
                return;
            var basementCfg = GetBasementCfg(camp);
            if (basementCfg != null)
            {
                LogicBasementData basementData = new LogicBasementData();
                basementData.spineCfgId = basementCfg.spineid;
                PetSpineConfig spineConfig = PetConfigUtil.GetSpineConfig(basementData.spineCfgId);
                basementData.camp = camp;
                basementData.pos = pos;
                basementData.rangeRadias = (Fix64)spineConfig.rangeradias;
                basementData.hitPos = (Fix64)spineConfig.hitpos;
                basementData.property = new Dictionary<AttributeEnum, Fix64>();
                switch (BattleType)
                {
                    case C_BattleTypeEnum.PVE:
                        basementData.curHp = (Fix64)_fightMakeConfig.basementhp;
                        basementData.property.Add(AttributeEnum.Health, basementData.curHp);
                        break;
                    case C_BattleTypeEnum.PVP:
                        basementData.curHp = (Fix64)LogicConfigManager.Instance.GameConfig.pvpbasementhp;
                        basementData.property.Add(AttributeEnum.Health, basementData.curHp);
                        break;
                }
                CreateLogicObject(basementData);
            }
            else
            {
                Log.Error("策划大大，该地图的基地配置有误:" + _fightMakeConfig.mapid);
            }
        }

        private bool HasBasement(CampEnum camp)
        {
            if (camp == _selfCamp)
            {
                return !BattleDataConverter.IsVirtualFight(BattleSubType);
            }
            else
            {
                return EnemyHasBasement;
            }
        }

        public bool HasOnBattlePet(CampEnum camp)
        {
            return GetOnBattlePetNum(camp) > 0;
        }

        public bool IsOnBattlePetLimit(CampEnum camp)
        {
            int maxNum = GetOnBattlePetMaxNum(camp);
            return maxNum > 0 && GetOnBattlePetNum(camp) >= maxNum;
        }

        public int GetOnBattlePetNum(CampEnum camp)
        {
            return LogicObjectManager.GetOnBattlePetNum(camp);
        }


        public int GetOnBattlePetMaxNum(CampEnum camp)
        {
            return _onBattlePetMaxNumDic[camp];
        }

        public List<LogicPet> GetOnBattlePetList(CampEnum camp)
        {
            return LogicObjectManager.GetOnBattlePetList(camp);
        }

        private int GetCanDropPetNum(CampEnum camp)
        {
            int maxNum = GetOnBattlePetMaxNum(camp);
            int remainCardsNum = GetPlayer(camp).RemainCardList.Count;
            if (maxNum > 0)
            {
                int onBattleNum = GetOnBattlePetNum(camp);
                int canDropNum = maxNum - onBattleNum;
                if (canDropNum > remainCardsNum)
                {
                    return remainCardsNum;
                }
                else
                {
                    return canDropNum;
                }
            }
            else
            {
                return remainCardsNum;
            }
        }

        /// <summary>
        /// 是否可上阵宠物：剩余卡牌大于0，并且最大上阵数量大于场上宠物数量
        /// </summary>
        /// <param name="camp"></param>
        /// <returns></returns>
        public bool CanDropPet(CampEnum camp)
        {
            int remainCardsNum = GetPlayer(camp).RemainCardList.Count;
            if (remainCardsNum <= 0)
                return false;
            return !IsOnBattlePetLimit(camp);
        }


        private void DisposeObjects()
        {
            LogicObjectManager.Dispose();
            LogicObjectManager = null;
            LogicObjectHandler.Dispose();
            LogicObjectHandler = null;
        }

        public LogicObjectBase CreateLogicObject(LogicDataBase data)
        {
            LogicObjectBase logicObject = LogicObjectManager.CreateLogicObject(data);
            BalanceComponent.AppendAbility(logicObject);
            EventComponent.InvokeAddObj(logicObject);
            return logicObject;
        }


        internal void AddObjectToUpdateList(LogicObjectBase logicObject)
        {
            LogicObjectManager?.AddObjectToUpdateList(logicObject);

        }
        internal void AddObjectToRecycleList(LogicObjectBase logicObject)
        {
            LogicObjectManager?.AddObjectToRecycleList(logicObject);
            EventComponent.InvokeRemoveObj(logicObject);
        }
        internal void AddObjectToRemoveList(LogicObjectBase logicObject)
        {
            LogicObjectManager?.AddObjectToRemoveList(logicObject);
            EventComponent.InvokeRemoveObj(logicObject);
        }
        #endregion

        #region 时间
        public void SetTimeScale(LogicLiveObject exclude, Fix64 timeScale, Fix64 duration)
        {
            TimeComponent.SetTimeScale(exclude, timeScale, duration);
        }
        //剩余战斗准备时间
        public Fix64 BattleReadyLeftTime => TimeComponent.BattleReadyLeftTime;
        //剩余战斗时间
        public Fix64 BattleLeftTime => TimeComponent.BattleLeftTime;
        //已战斗的时间 
        public Fix64 BattleTime => TimeComponent.BattleTime;
        #endregion

        #region 事件
        internal void InitCommonEvent(Action<int, object[]> eventDispatch)
        {
            EventComponent.InitCommonEvent(eventDispatch);
        }

        internal void CastEvent(BattleEvent evt, params object[] param)
        {
            EventComponent?.CastEvent(evt, param);
        }

        internal void InitViewEvent(BattleEventObj addEvent, BattleEventObj removeEvent, BattleEventMisc miscEvent)
        {
            EventComponent.InitViewEvent(addEvent, removeEvent, miscEvent);
        }

        internal void DisposeViewEvent()
        {
            EventComponent?.DisposeViewEvent();
        }
        #endregion


        #region 关键帧记录
        public RepeatedField<SC_FrameData> KeyFrames => RecordComponent.GetKeyFrames();
        #endregion

        #region 统计
        public Dictionary<string, C_StatisticData> StatisticDatas => StatisticComponent.StatisticDatas;
        public C_StatisticData GetStatisticData(string petIndex)
        {
            return StatisticComponent.GetData(petIndex);
        }
        #endregion

        #region 战斗规则
        public BattleRuleEnum BattleRuleType => RuleComponent.RuleType;
        public Fix64 ActivityBossTotalDmg => RuleComponent.ActivityBossTotalDmg;
        #endregion

        #region 阵营buff
        public void AttachExtendBuffs(LogicObjectBase logicObject, bool isPreBorn)
        {
            BuffComponent?.AttachBuff(logicObject, isPreBorn);
        }
        //阵营buff
        public Dictionary<CampEnum, Dictionary<int, int>> DisplayBuffDic => BuffComponent.DisplayBuffDic;
        public HashSet<string> BuffFightUIEffectSet => BuffComponent.BuffFightUIEffectSet;
        public void UpdateDisplayBuff(CampEnum camp, int buffId, int buffCount)
        {
            BuffComponent.UpdateDisplayBuff(camp, buffId, buffCount);
        }
        #endregion


        #region 地图
        public FightMapInfo MapInfo => MapComponent.MapInfo;
        internal PathContext PathContext => MapComponent.PathContext;
        #endregion

        #region 结算参数
        public RepeatedField<FightParamDict> ResultParam => ResultParamComponent.GetParamDict();
        //星级评价
        public Dictionary<int, bool> GetStarDic()
        {
            return ResultParamComponent.GetStarDic();
        }

        public int GetStarNum()
        {
            return ResultParamComponent.GetStarNum();
        }
        #endregion

        #region 怪物数据
        public bool HasBoss => TriggerComponent.HasBoss;
        public LogicPetData BossData => TriggerComponent.BossData;
        public Fix64 BossCurHp => TriggerComponent.BossCurHp;
        public Fix64 BossMaxHp => TriggerComponent.BossMaxHp;
        public bool HasMonsterLeft
        {
            get
            {
                bool hasMonsterLeft = TriggerComponent.HasMonsterLeft;
                if (BattleType == C_BattleTypeEnum.PVE)
                {
                    hasMonsterLeft |= HasRemainCard(EnemyCamp);
                }
                return hasMonsterLeft;
            }
        }
        public int LeftMonsterCount
        {
            get
            {
                int leftMonsterCount = TriggerComponent.LeftMonsterCount;
                if (BattleType == C_BattleTypeEnum.PVE)
                {
                    leftMonsterCount += GetRemainCardsNum(EnemyCamp);
                }
                return leftMonsterCount;
            }
        }
        #endregion


        #region 获取LogicObject接口
        public DictList<long, LogicObjectBase> AllObjects => LogicObjectManager.GetAllObjects();

        public DictList<long, LogicLiveObject> AllLiveObjects => LogicObjectManager.GetAllLiveObjects();

        public LogicLiveObject GetFrontEnemyPet(CampEnum selfCamp)
        {
            CampEnum enemyCamp = selfCamp == CampEnum.Blue ? CampEnum.Red : CampEnum.Blue;
            return LogicObjectManager.GetFrontPet(enemyCamp);
        }
        #endregion


        #region 玩家数据
        public BattlePlayer GetPlayer(CampEnum camp)
        {
            if (_playerDic != null && _playerDic.ContainsKey(camp))
            {
                return _playerDic[camp];
            }
            return null;
        }

        public C_BattlePlayerInfo GetSelfPlayerInfo()
        {
            BattlePlayer player = GetPlayer(SelfCamp);
            if (player != null)
            {
                return player.PlayerInfo;
            }
            return null;
        }
        public C_BattlePlayerInfo GetEnemyPlayerInfo()
        {
            BattlePlayer player = GetPlayer(EnemyCamp);
            if (player != null)
            {
                return player.PlayerInfo;
            }
            return null;
        }


        public LogicPetData GetRemainCard(CampEnum camp, string petIndex)
        {
            var playerCtrl = GetPlayer(camp);
            if (playerCtrl != null)
            {
                return playerCtrl.GetRemainCard(petIndex);
            }
            return null;
        }

        internal LogicPetData GetRemainCardByClass(CampEnum camp, PetClass selectClass)
        {
            List<LogicPetData> list = GetRemainCards(camp);
            for (int i = 0, count = list.Count; i < count; i++)
            {
                LogicPetData data = list[i];
                PetBaseProperties petConfig = PetConfigUtil.GetPetConfig(data.petCfgId);
                PetClass petClass = (PetClass)petConfig.petclass;
                if (petClass == selectClass)
                {
                    return data;
                }
            }
            return null;
        }

        internal List<LogicPetData> GetRemainCards(CampEnum camp)
        {
            var playerCtrl = GetPlayer(camp);
            return playerCtrl != null ? playerCtrl.RemainCardList : null;
        }

        internal int GetRemainCardsNum(CampEnum camp)
        {
            var remainCards = GetRemainCards(camp);
            return remainCards == null ? 0 : remainCards.Count;
        }

        internal bool HasRemainCard(CampEnum camp)
        {
            return GetRemainCardsNum(camp) > 0;
        }

        internal List<LogicPetData> GetAllCards(CampEnum camp)
        {
            var playerCtrl = GetPlayer(camp);
            return playerCtrl != null ? playerCtrl.AllCardList : null;
        }

        internal void RemoveCard(CampEnum camp, LogicPetData cardData)
        {
            GetPlayer(camp).RemoveCard(cardData);
        }

        internal Fix64 GetDropPetCDTick(CampEnum camp)
        {
            return GetPlayer(camp).DropPetCDTick;
        }

        public bool IsDropPetCDing(CampEnum camp)
        {
            return GetDropPetCDTick(camp) > Fix64.Zero;
        }

        public Fix64 SelfDropPetCDTick => GetDropPetCDTick(SelfCamp);

        public Fix64 GetBattleLineX1(CampEnum camp)
        {
            return GetPlayer(camp).BattleLineX1;
        }

        public Fix64 GetBattleLineX2(CampEnum camp)
        {
            return GetPlayer(camp).BattleLineX2;
        }

        internal bool HasFriendPets(CampEnum camp)
        {
            var player = GetPlayer(camp);
            return player != null ? player.HasFriendPets : false;
        }

        internal bool IsUsedFriendPets(CampEnum camp)
        {
            var playerCtrl = GetPlayer(camp);
            return playerCtrl != null ? playerCtrl.IsUsedFriendPets : false;
        }

        public bool IsAutoFight()
        {
            var ctrl = GetPlayer(SelfCamp);
            return ctrl == null ? false : ctrl.IsAuto;
        }

        public bool CanManual(CampEnum camp)
        {
            var ctrl = GetPlayer(camp);
            return ctrl == null ? false : ctrl.CanManual;
        }

        public void SetOffline(CampEnum camp, bool isOffline)
        {
            OfflineComponent.SetOfflineStateChange(camp, isOffline);
            GetPlayer(camp)?.SetOffline(isOffline);
        }
        #endregion

        #region 阵营额外数据
        private int GetOnBattlePetMaxNumByCamp(CampEnum camp)
        {
            if (_fightStartData.campExtendInfo == null)
                return 0;
            if (_fightStartData.campExtendInfo.TryGetValue(camp, out C_CampExtendInfo value))
                return value.OnBattlePetMaxNum;
            return 0;
        }
        /// <summary>
        /// 获取阵营属性加成
        /// </summary>
        /// <param name="camp"></param>
        /// <returns></returns>
        public Dictionary<int, Fix64> GetExtendPropertyByCamp(CampEnum camp)
        {
            if (_fightStartData.campExtendInfo == null)
                return null;
            if (_fightStartData.campExtendInfo.TryGetValue(camp, out C_CampExtendInfo value))
                return value.extendProp;
            return null;
        }
        #endregion


        #region 对外数据接口
        /// <summary>
        /// 获取怪物初始血量比例
        /// </summary>
        /// <returns></returns>
        public Fix64 GetMonsterInitHpRate(string petIndex)
        {
            var remainMonsters = _fightStartData.remainMonsters;
            if (remainMonsters != null && remainMonsters.ContainsKey(petIndex))
            {
                return remainMonsters[petIndex].remainHpRate;
            }
            else
            {
                return Fix64.One;
            }
        }

        internal long NextId { get { return ++_gid; } }
        public bool IsDispose => _isDispose;
        public bool IsFinish
        {
            get { return _isFinish; }
            set
            {
                _isFinish = value;
            }
        }

        public bool IsStart
        {
            get { return _isStart; }
            set
            {
                if (_isStart != value)
                {
                    _isStart = value;
                    if (_isStart)
                    {
                        EventComponent.Dispatch(ETModel.EventId.FightStart);
                        CheckPVENoMonster();
                    }
                }
            }
        }

        public bool IsReady => TimeComponent.IsReady;

        public BattlePlayMode PlayMode => _fightStartData.playMode;
        public int FrameCount => _frameCount;
        public int WinCamp => _winCamp;
        public FightStartData FightStartData => _fightStartData;
        public FightMake FightMakeConfig => _fightMakeConfig;
        public FightMapConfig MapConfig => _fightMapConfig;
        public Basement GetBasementCfg(CampEnum camp)
        {
            return camp == SelfCamp ? _selfBasementCfg : _enemyBasementCfg;
        }
        public C_BattleTypeEnum BattleType => _fightStartData.battleType;
        public int BattleSubType => _fightStartData.battleSubType;
        public bool IsClientBattle => _fightStartData.isClientBattle;
        public long BattleId => _fightStartData.battleId;
        internal PRandom Random => _random;
        public CampEnum SelfCamp => _selfCamp;
        public CampEnum EnemyCamp => _enemyCamp;
        public CampEnum GetEnemyCamp(CampEnum camp)
        {
            return camp == CampEnum.Blue ? CampEnum.Red : CampEnum.Blue;
        }

        public int SelfCanDropPetNum => GetCanDropPetNum(SelfCamp);
        public int SelfOnBattlePetNum => GetOnBattlePetNum(SelfCamp);
        public int SelfRemainCardCount => SelfRemainCardList.Count;
        public List<LogicPetData> SelfRemainCardList => GetRemainCards(SelfCamp);
        public List<LogicPetData> SelfAllCardList => GetAllCards(SelfCamp);

        public List<LogicPetData> EnemyRemainCardList => GetRemainCards(EnemyCamp);

        public bool SelfHasFriendPets => HasFriendPets(SelfCamp);

        public bool SelfIsUsedFriendPets => IsUsedFriendPets(SelfCamp);

        public List<PetSkillData> SelfPlayerSkillList => GetPlayer(SelfCamp).SkillList;
        public C_PlayerBaseInfo SelfPlayerBaseInfo => GetPlayer(SelfCamp).PlayerBaseInfo;
        /// <summary>
        /// 敌方基础信息
        /// </summary>
        private C_PlayerBaseInfo _enemyPlayerBaseInfo;
        public C_PlayerBaseInfo EnemyPlayerBaseInfo
        {
            get
            {
                if (_enemyPlayerBaseInfo == null)
                {
                    var playerCtrl = GetPlayer(EnemyCamp);
                    if (playerCtrl != null)
                    {
                        _enemyPlayerBaseInfo = playerCtrl.PlayerBaseInfo;
                    }
                    else
                    {
                        C_PlayerBaseInfo baseInfo = new C_PlayerBaseInfo();
                        baseInfo.playerId = "-1";
                        if (EnemyHasBasement)
                        {
                            Basement basementConfig = GetBasementCfg(EnemyCamp);
                            baseInfo.playerName = string.Empty;
                            baseInfo.playerNameId = basementConfig.name;
                            baseInfo.level = BossData.petLevel;//基地等级跟随怪物等级
                            baseInfo.avatar = basementConfig.headid;
                        }
                        else
                        {
                            LogicPetData petData = BossData;
                            int petId = petData.petCfgId;
                            baseInfo.playerName = string.Empty;
                            baseInfo.playerNameId = petData.name;
                            baseInfo.level = petData.petLevel;
                            baseInfo.avatar = petId;
                        }
                        _enemyPlayerBaseInfo = baseInfo;
                    }
                }
                return _enemyPlayerBaseInfo;
            }
        }
        public LogicBasement SelfBasement => GetBasement(_selfCamp);
        public LogicBasement EnemyBasement => GetBasement(_enemyCamp);
        public LogicBasement GetBasement(CampEnum camp)
        {
            return LogicObjectManager.GetLogicBasement(camp);
        }

        public LogicBasement GetEnemyBasement(CampEnum camp)
        {
            CampEnum enemyCamp = GetEnemyCamp(camp);
            return GetBasement(enemyCamp);
        }
        public bool EnemyHasBasement { get; internal set; }

        public Fix64 SelfBattleLineX2 => GetPlayer(SelfCamp) == null ? Fix64.Zero : GetPlayer(SelfCamp).BattleLineX2;
        public Fix64 SelfBattleLineX1 => GetPlayer(SelfCamp) == null ? Fix64.Zero : GetPlayer(SelfCamp).BattleLineX1;
        public Fix64 SelfBattleLineX2Max => GetPlayer(SelfCamp).BattleLineX2Max;

        public bool IsSelfPlayerSkillCanUse(int skillId)
        {
            var battlePlayerCtrl = GetPlayer(SelfCamp);
            return battlePlayerCtrl.IsSkillCanUse(skillId);
        }




        /// <summary>
        /// 剩余阵容
        /// </summary>
        public RepeatedField<C_BattleRemainPet> RemainPet
        {
            get
            {
                RepeatedField<C_BattleRemainPet> remainPetList = new RepeatedField<C_BattleRemainPet>();
                Dictionary<string, LogicPet> livePetDic = new Dictionary<string, LogicPet>();
                LogicObjectBase logicObject;
                for (int i = 0, count = AllLiveObjects.Count; i < count; i++)
                {
                    logicObject = AllLiveObjects.GetValueByIndex(i);
                    if (logicObject.LogicObjectType == LogicObjectType.Pet)
                    {
                        LogicPet logicPet = logicObject as LogicPet;
                        livePetDic.Add(logicPet.PetIndex, logicPet);
                    }
                }

                //玩家或镜像战斗后宠物阵容
                for (int j = 0, count = _playerDic.Count; j < count; j++)
                {
                    var camp = _playerDic.GetKeyByIndex(j);
                    var playerCtrl = _playerDic.GetValueByIndex(j);
                    var remainCardList = playerCtrl.RemainCardList;
                    for (var i = 0; i < remainCardList.Count; i++)
                    {
                        LogicPetData logicPetData = remainCardList[i];
                        C_BattleRemainPet battleRemainPet = new C_BattleRemainPet();
                        battleRemainPet.petId = logicPetData.petIndex;
                        battleRemainPet.camp = camp;
                        battleRemainPet.remainHpRate = logicPetData.curHp / logicPetData.property[AttributeEnum.Health];
                        remainPetList.Add(battleRemainPet);
                    }
                    var usedCardList = playerCtrl.UsedCardList;
                    for (var i = 0; i < usedCardList.Count; i++)
                    {
                        LogicPetData logicPetData = usedCardList[i];
                        string petIndex = logicPetData.petIndex;
                        C_BattleRemainPet battleRemainPet = new C_BattleRemainPet();
                        battleRemainPet.petId = logicPetData.petIndex;
                        battleRemainPet.camp = camp;
                        if (livePetDic.TryGetValue(petIndex, out LogicPet logicPet))
                        {
                            battleRemainPet.remainHpRate = logicPet.CurHpRate;
                        }
                        else
                        {
                            battleRemainPet.remainHpRate = Fix64.Zero;
                        }
                        remainPetList.Add(battleRemainPet);
                    }
                }

                //怪物战斗后阵容
                var readyMonsterDataList = TriggerComponent.ReadyMonsterDataList;
                for (var i = 0; i < readyMonsterDataList.Count; i++)
                {
                    LogicPetData logicPetData = readyMonsterDataList[i];
                    C_BattleRemainPet battleRemainPet = new C_BattleRemainPet();
                    battleRemainPet.petId = logicPetData.petIndex;
                    battleRemainPet.camp = CampEnum.Red;
                    battleRemainPet.remainHpRate = logicPetData.curHp / logicPetData.property[AttributeEnum.Health];
                    remainPetList.Add(battleRemainPet);
                }
                var battleMonsterDataList = TriggerComponent.BattleMonsterDataList;
                for (var i = 0; i < battleMonsterDataList.Count; i++)
                {
                    LogicPetData logicPetData = battleMonsterDataList[i];
                    string petIndex = logicPetData.petIndex;
                    C_BattleRemainPet battleRemainPet = new C_BattleRemainPet();
                    battleRemainPet.petId = logicPetData.petIndex;
                    battleRemainPet.camp = CampEnum.Red;
                    if (livePetDic.TryGetValue(petIndex, out LogicPet logicPet))
                    {
                        battleRemainPet.remainHpRate = logicPet.CurHpRate;
                    }
                    else
                    {
                        battleRemainPet.remainHpRate = Fix64.Zero;
                    }
                    remainPetList.Add(battleRemainPet);
                }
                //Log.Msg(remainPetList);
                return remainPetList;
            }
        }

        /// <summary>
        /// 获取某个阵营所有阵容数据
        /// </summary>
        /// <param name="camp"></param>
        /// <returns></returns>
        public List<LogicPetData> GetPetDataList(CampEnum camp)
        {
            return _petDataDic[camp];
        }

        public Dictionary<CampEnum, List<LogicPetData>> AllPetDataDic => _petDataDic;

        #endregion

    }
}
