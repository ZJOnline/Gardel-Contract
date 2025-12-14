using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.Battle.Trigger.SubTrigger
{
    public abstract class MonsterTriggerBase
    {
        protected BattleLogic _battleLogic;

        protected bool _hasBoss;
        protected LogicPetData _bossData;
        protected long _bossGid;

        //所有怪物数据列表
        protected List<LogicPetData> _allMonsterDataList;
        //未出战的怪物数据列表
        protected List<LogicPetData> _onReadyMonsterDataList;
        //已出站的怪物数据列表
        protected List<LogicPetData> _onBattleMonsterDataList;



        protected abstract void InitSubTrigger();
        protected abstract void InitData();
        public abstract void TryTrigger();
        public abstract void OnUpdate(Fix64 deltaTime);
        protected abstract void OnDispose();
        /// <summary>
        /// 是否还有未上阵的怪物
        /// </summary>
        /// <returns></returns>
        public abstract bool HasReadyMonster();
        protected abstract int LeftReadyMonsterCount { get; }


        public void Init(BattleLogic battleLogic)
        {
            _allMonsterDataList = new List<LogicPetData>();
            _onReadyMonsterDataList = new List<LogicPetData>();
            _onBattleMonsterDataList = new List<LogicPetData>();
            _hasBoss = false;
            _bossData = null;
            _bossGid = 0;

            _battleLogic = battleLogic;
            InitSubTrigger();
            InitData();
        }


        public void Dispose()
        {
            OnDispose();
            _battleLogic = null;
        }

        protected void OnAddMonster(LogicPetData logicPetData, FixVector3 pos)
        {
            logicPetData.pos = pos;
            var logicObject = _battleLogic.CreateLogicObject(logicPetData);

            if (logicPetData.camp == _battleLogic.EnemyCamp)
            {
                _onReadyMonsterDataList.Remove(logicPetData);
                _onBattleMonsterDataList.Add(logicPetData);
                if (logicPetData.isBoss)
                {
                    _bossGid = logicObject.Gid;
                }
            }
        }


        /// <summary>
        /// 战场上是否有怪物
        /// </summary>
        /// <returns></returns>
        public bool HasBattleMosnter()
        {
            LogicLiveObject liveObject;
            for (int i = 0, count = _battleLogic.AllLiveObjects.Count; i < count; i++)
            {
                liveObject = _battleLogic.AllLiveObjects.GetValueByIndex(i);
                if (IsBattleMonster(liveObject))
                {
                    return true;
                }
            }
            return false;
        }

        private int LeftBattleMonsterCount
        {
            get
            {
                int count = 0;
                LogicLiveObject liveObject;
                for (int i = 0, objectCount = _battleLogic.AllLiveObjects.Count; i < objectCount; i++)
                {
                    liveObject = _battleLogic.AllLiveObjects.GetValueByIndex(i);
                    if (IsBattleMonster(liveObject))
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        private bool IsBattleMonster(LogicLiveObject liveObject)
        {
            if (liveObject == null)
                return false;
            if (liveObject.Camp == _battleLogic.EnemyCamp
                && liveObject.LogicObjectType == LogicObjectType.Pet
                && !liveObject.IsDead)
            {
                return true;
            }
            return false;
        }

        //是否还有怪物
        public bool HasMonsterLeft()
        {
            return HasReadyMonster() || HasBattleMosnter();
        }

        public int LeftMonsterCount => LeftBattleMonsterCount + LeftReadyMonsterCount;

        public List<LogicPetData> AllMonsterDataList => _allMonsterDataList;
        public List<LogicPetData> ReadyMonsterDataList => _onReadyMonsterDataList;
        public List<LogicPetData> BattleMonsterDataList => _onBattleMonsterDataList;
        public bool HasBoss => _hasBoss;
        public LogicPetData BossData => _bossData;
        public Fix64 BossMaxHp
        {
            get 
            {
                if (_hasBoss)
                {
                    if (_bossGid > 0)
                    {
                        var boss = _battleLogic.LogicObjectManager.GetLiveObject(_bossGid);
                        if (boss == default)
                        {
                            return Fix64.Zero;
                        }
                        else
                        {
                            return boss.MaxHp;
                        }
                    }
                    else
                    {
                        return _bossData.property[AttributeEnum.Health];
                    }
                }
                else
                {
                    return Fix64.One;
                }
            }
        }

        public Fix64 BossCurHp
        {
            get
            {
                if (_hasBoss)
                {
                    if (_bossGid > 0)
                    {
                        var boss = _battleLogic.LogicObjectManager.GetLiveObject(_bossGid);
                        if (boss == default)
                        {
                            return Fix64.Zero;
                        }
                        else
                        {
                            return boss.CurHp;
                        }
                    }
                    else
                    {
                        return _bossData.curHp;
                    }
                }
                else
                {
                    return Fix64.Zero;
                }
            }
        }

        public BattleLogic BattleLogic => _battleLogic;
    }
}
