using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject.Objects.LogicLive;
using FightLogic_Hotfix.Scripts.LogicObject.Utils.TargetFilter;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.LogicObject
{
    public class LogicObjectManager
    {
        private Dictionary<LogicObjectType, Stack<LogicObjectBase>> _pool = new Dictionary<LogicObjectType, Stack<LogicObjectBase>>();
        private DictList<long, LogicObjectBase> _updateDicList = new DictList<long, LogicObjectBase>();
        private List<LogicObjectBase> _removeList = new List<LogicObjectBase>();
        private List<long> _updateHelperList = new List<long>();
        private Dictionary<CampEnum, List<LogicPet>> _onBattlePetDic = new Dictionary<CampEnum, List<LogicPet>>();

        private DictList<long, LogicLiveObject> _updateLiveDicList = new DictList<long, LogicLiveObject>();
        private Dictionary<CampEnum, LogicBasement> _basementDic = new Dictionary<CampEnum, LogicBasement>();
        private Dictionary<CampEnum, Dictionary<int, int>> _summonNumDic = new Dictionary<CampEnum, Dictionary<int, int>>(); //召唤物数量字典（用于限制召唤物数量）
        private Dictionary<CampEnum, int> _onBattleIndexDic = new Dictionary<CampEnum, int>();//上场索引

        private BattleLogic _battleLogic;

        internal LogicObjectManager(BattleLogic battleLogic)
        {
            _battleLogic = battleLogic;
            _onBattleIndexDic.Add(CampEnum.Blue, 0);
            _onBattleIndexDic.Add(CampEnum.Red, 0);
            _onBattlePetDic.Add(CampEnum.Blue, new List<LogicPet>());
            _onBattlePetDic.Add(CampEnum.Red, new List<LogicPet>());
            _battleLogic.EventComponent.Regist(ETModel.EventId.PetCreate, OnPetCreate);
            _battleLogic.EventComponent.Regist(ETModel.EventId.PetDead, OnPetDead);
        }

        internal void Dispose()
        {
            _battleLogic.EventComponent.UnRegist(ETModel.EventId.PetCreate, OnPetCreate);
            _battleLogic.EventComponent.UnRegist(ETModel.EventId.PetDead, OnPetDead);
            RemoveAllObjects();
            _pool.Clear();
            _pool = null;
            _updateDicList.Clear();
            _updateDicList = null;
            _removeList.Clear();
            _removeList = null;
            _updateHelperList.Clear();
            _updateHelperList = null;
            _onBattlePetDic.Clear();
            _onBattlePetDic = null;
            _updateLiveDicList.Clear();
            _updateLiveDicList = null;
            _basementDic.Clear();
            _basementDic = null;
            _summonNumDic.Clear();
            _summonNumDic = null;
            _onBattleIndexDic.Clear();
            _onBattleIndexDic = null;
            _battleLogic = null;
        }

        internal LogicObjectBase CreateLogicObject(LogicDataBase data)
        {
            LogicObjectType objectType = data.type;
            LogicObjectBase logicObject = FetchFromPool(objectType) ?? LogicObjectUtil.InstanceObject(objectType);
            SetBattleIndex(data);
            logicObject.OnSetData(_battleLogic, data);
            return logicObject;
        }

        internal void RemoveAllObjects()
        {
            for (int i = 0, count = _updateDicList.Count; i < count; i++)
            {
                _updateHelperList.Add(_updateDicList.GetValueByIndex(i).Gid);
            }
            long gid;
            for (int i = 0, count = _updateHelperList.Count; i < count; i++)
            {
                gid = _updateHelperList[i];
                if (_updateDicList.ContainsKey(gid))
                {
                    LogicObjectBase logicObject = _updateDicList.GetValueByKey(gid);
                    if (logicObject != null)
                    {
                        logicObject.OnDispose();
                    }
                }
            }
            _updateHelperList.Clear();

            for (var i = _removeList.Count - 1; i >= 0; i--)
            {
                _removeList[i].OnDispose();
            }
            _removeList.Clear();
        }

        internal void AddObjectToUpdateList(LogicObjectBase logicObject)
        {
            if (!_updateDicList.ContainsKey(logicObject.Gid))
            {
                _updateDicList.Add(logicObject.Gid, logicObject);
                if (logicObject is LogicLiveObject liveObject)
                {
                    AddLiveObject(liveObject);
                }
            }
        }

        internal void AddObjectToRecycleList(LogicObjectBase logicObject)
        {
            if (_updateDicList.ContainsKey(logicObject.Gid))
            {
                _updateDicList.Remove(logicObject.Gid);
                if (logicObject is LogicLiveObject liveObject)
                {
                    RemoveLiveObject(liveObject);
                }
            }
            BackToPool(logicObject);
        }

        internal void AddObjectToRemoveList(LogicObjectBase logicObject)
        {
            if (_updateDicList.ContainsKey(logicObject.Gid))
            {
                _updateDicList.Remove(logicObject.Gid);
                if (logicObject is LogicLiveObject liveObject)
                {
                    RemoveLiveObject(liveObject);
                }
                _removeList.Add(logicObject);
            }
        }

        internal void OnUpdate(Fix64 deltaTime)
        {
            for (int i = 0, count = _updateDicList.Count; i < count; i++)
            {
                _updateHelperList.Add(_updateDicList.GetValueByIndex(i).Gid);
            }
            long gid;
            for (int i = 0, count = _updateHelperList.Count; i < count; i++)
            {
                gid = _updateHelperList[i];
                if (_updateDicList.TryGetValue(gid, out LogicObjectBase logicObject))
                {
                    logicObject.Update(deltaTime);
                }
            }
            _updateHelperList.Clear();
        }

        private LogicObjectBase FetchFromPool(LogicObjectType objectType)
        {
            Stack<LogicObjectBase> stack;
            if (!_pool.TryGetValue(objectType, out stack))
            {
                stack = new Stack<LogicObjectBase>();
                _pool.Add(objectType, stack);
            }
            if (stack.Count > 0)
            {
                return stack.Pop();
            }
            else
            {
                return null;
            }
        }

        private void BackToPool(LogicObjectBase logicObject)
        {
            LogicObjectType objectType = logicObject.LogicObjectType;
            if (!_pool.TryGetValue(objectType, out Stack<LogicObjectBase> stack))
            {
                stack = new Stack<LogicObjectBase>();
                _pool.Add(objectType, stack);
            }
            if (!stack.Contains(logicObject))
            {
                stack.Push(logicObject);
            }
        }

        private void AddLiveObject(LogicLiveObject liveObject)
        {
            switch (liveObject.LogicObjectType)
            {
                case LogicObjectType.Basement:
                    _basementDic[liveObject.Camp] = liveObject as LogicBasement;
                    _updateLiveDicList.Add(liveObject.Gid, liveObject as LogicLiveObject);
                    break;
                case LogicObjectType.Pet:
                    _updateLiveDicList.Add(liveObject.Gid, liveObject as LogicLiveObject);
                    _battleLogic.EventComponent.Dispatch(ETModel.EventId.CreateFightObject, liveObject);
                    break;
                case LogicObjectType.Summon:
                    var logicSummon = liveObject as LogicSummon;
                    _updateLiveDicList.Add(liveObject.Gid, logicSummon);
                    _battleLogic.EventComponent.Dispatch(ETModel.EventId.CreateFightObject, liveObject);
                    if (!_summonNumDic.TryGetValue(logicSummon.Camp, out Dictionary<int, int> numDic))
                    {
                        numDic = new Dictionary<int, int>();
                        _summonNumDic[logicSummon.Camp] = numDic;
                    }
                    if (numDic.ContainsKey(logicSummon.SummonConfig.id))
                    {
                        numDic[logicSummon.SummonConfig.id] += 1;
                    }
                    else
                    {
                        numDic[logicSummon.SummonConfig.id] = 1;
                    }
                    break;
            }
        }

        private void RemoveLiveObject(LogicLiveObject liveObject)
        {
            switch (liveObject.LogicObjectType)
            {
                case LogicObjectType.Basement:
                    _basementDic.Remove(liveObject.Camp);
                    _updateLiveDicList.Remove(liveObject.Gid);
                    break;
                case LogicObjectType.Pet:
                    _updateLiveDicList.Remove(liveObject.Gid);
                    break;
                case LogicObjectType.Summon:
                    var logicSummon = liveObject as LogicSummon;
                    _updateLiveDicList.Remove(liveObject.Gid);
                    if (_summonNumDic.TryGetValue(logicSummon.Camp, out Dictionary<int, int> numDic))
                    {
                        int summonCfgId = logicSummon.SummonConfig.id;
                        if (numDic.ContainsKey(summonCfgId))
                        {
                            numDic[summonCfgId] -= 1;
                            if (numDic[summonCfgId] == 0)
                            {
                                numDic.Remove(summonCfgId);
                            }
                        }
                    }
                    break;
            }
        }

        private void OnPetCreate(object data)
        {
            LogicPet logicPet = data as LogicPet;
            _onBattlePetDic[logicPet.Camp].Add(logicPet);
        }

        private void OnPetDead(object data)
        {
            LogicPet logicPet = data as LogicPet;
            _onBattlePetDic[logicPet.Camp].Remove(logicPet);
        }


        private void SetBattleIndex(LogicDataBase data)
        {
            if (data is LogicPetData petData)
            {
                var battleIndex = _onBattleIndexDic[petData.camp] + 1;
                petData.onBattleIndex = _onBattleIndexDic[petData.camp] = battleIndex;
            }
        }

        internal LogicObjectBase GetUpdateObject(long gid)
        {
            return _updateDicList.GetValueByKey(gid);
        }

        internal DictList<long, LogicObjectBase> GetAllObjects()
        {
            return _updateDicList;
        }

        internal DictList<long, LogicLiveObject> GetAllLiveObjects()
        {
            return _updateLiveDicList;
        }

        internal LogicBasement GetLogicBasement(CampEnum camp)
        {
            if (_basementDic.ContainsKey(camp))
            {
                return _basementDic[camp];
            }
            return null;
        }

        internal LogicLiveObject GetLiveObject(long gid)
        {
            return _updateLiveDicList.GetValueByKey(gid);
        }

        public LogicPet GetPet(string petIndex)
        {
            for (int i = 0, count = _updateLiveDicList.Count; i < count; i++)
            {
                var liveObject = _updateLiveDicList.GetValueByIndex(i);
                if (liveObject is LogicPet logicPet)
                {
                    if (logicPet.PetIndex == petIndex)
                    {
                        return logicPet;
                    }
                }
            }
            return null;
        }

        internal int GetSummonNum(CampEnum camp, int summonCfgId)
        {
            if (_summonNumDic.TryGetValue(camp, out Dictionary<int, int> numDic))
            {
                if (numDic.TryGetValue(summonCfgId, out int num))
                {
                    return num;
                }
            }
            return 0;
        }

        public int GetOnBattlePetNum(CampEnum camp)
        {
            return _onBattlePetDic[camp].Count;
        }

        public List<LogicPet> GetOnBattlePetList(CampEnum camp)
        {
            return _onBattlePetDic[camp];
        }

        /// <summary>
        /// 获取该阵营最前方的宠物
        /// </summary>
        /// <param name="camp"></param>
        /// <returns></returns>
        public LogicLiveObject GetFrontPet(CampEnum camp)
        {
            LogicLiveObject frontPet = null;
            LogicLiveObject liveObject;
            for (int i = 0, count = _updateLiveDicList.Count; i < count; i++)
            {
                liveObject = _updateLiveDicList.GetValueByIndex(i);
                if (liveObject.Camp == camp && liveObject.LogicObjectType == LogicObjectType.Pet)
                {
                    if (frontPet == null || _battleLogic.MirrorComponent.IsGreaterByCamp(camp, liveObject.LogicPosX, frontPet.LogicPosX))
                    {
                        frontPet = liveObject;
                    }
                }
            }
            return frontPet;
        }

        private InAllTargetFilter _allTargetFilter = new InAllTargetFilter();
        private InCircleTargetFilter _circleFilter = new InCircleTargetFilter();
        private InRectangleTargetFilter _rectangleFilter = new InRectangleTargetFilter();

        internal List<LogicLiveObject> GetLiveListInAll(long selfGid, CampEnum selfCamp, TARGET_CAMP_TYPE campMask, bool ignorBasement)
        {
            return _allTargetFilter.Filt(_updateLiveDicList, selfGid, selfCamp, campMask, ignorBasement);
        }
        internal List<LogicLiveObject> GetLiveListInCircle(FixVector3 center, Fix64 radias, long selfGid, CampEnum selfCamp, TARGET_CAMP_TYPE campMask, bool ignorBasement)
        {
            return _circleFilter.Filt(_updateLiveDicList, selfGid, selfCamp, campMask, ignorBasement, center, radias);
        }

        internal List<LogicLiveObject> GetLiveListInRectangle(FixVector3 center, Fix64 xLength, Fix64 zLength, long selfGid, CampEnum selfCamp, TARGET_CAMP_TYPE campMask, bool ignorBasement)
        {
            Fix64 halfX = xLength / 2;
            Fix64 halfZ = zLength / 2;
            Fix64 xMin = center.x - halfX;
            Fix64 xMax = center.x + halfX;
            Fix64 zMin = center.z - halfZ;
            Fix64 zMax = center.z + halfZ;
            return _rectangleFilter.Filt(_updateLiveDicList, selfGid, selfCamp, campMask, ignorBasement, xMin, xMax, zMin, zMax);
        }

        /// <summary>
        /// 搜寻技能施放目标
        /// </summary>
        /// <param name="attacker"></param>
        /// <param name="skillInfo"></param>
        /// <returns></returns>
        internal LogicLiveObject SeekSkillTarget(LogicLiveObject attacker, SkillInfo skillInfo, bool isInSkillRange)
        {
            LogicLiveObject target = null;
            List<LogicLiveObject> list = GetTargetsInSkillRange(attacker, skillInfo, isInSkillRange);
            target = SkillSeekTargetUtil.SeekSkillTarget(attacker, list, skillInfo.seekTargetInfo);
            return target;
        }

        internal List<LogicLiveObject> SeekSkillTargets(LogicLiveObject attacker, SkillInfo skillInfo, bool isInSkillRange, int count)
        {
            List<LogicLiveObject> list = GetTargetsInSkillRange(attacker, skillInfo, isInSkillRange);
            return SkillSeekTargetUtil.SeekSkillTargets(attacker, list, skillInfo.seekTargetInfo, count);
        }

        internal List<LogicLiveObject> SeekSkillTargets(SkillInfo skillInfo, FixVector3 logicPos, CampEnum camp, TARGET_CAMP_TYPE targetCamp)
        {
            List<LogicLiveObject> list = null;
            PetSkillConfig skillConfig = LogicConfigManager.Instance.PetSkillConfig_skillid[skillInfo.skillId];
            bool isIgnorBasement = skillConfig.nothitbasement;
            long gid = 0;
            Fix64 realSkillRange = skillInfo.GetRealSkillRange();
            if (realSkillRange <= Fix64.Zero)
            {
                list = GetLiveListInAll(gid, camp, targetCamp, isIgnorBasement);
            }
            else
            {
                if (skillInfo.skillRangeType == SKILL_SEEK_RANGE_TYPE.AroundCircle)
                {
                    list = GetLiveListInCircle(logicPos, realSkillRange, gid, camp, targetCamp, isIgnorBasement);
                }
                else
                {
                    list = GetLiveListInRectangle(logicPos, realSkillRange, (Fix64)skillInfo.skillRangeZ, gid, camp, targetCamp, isIgnorBasement);
                }
            }
            return list;
        }

        private List<LogicLiveObject> GetTargetsInSkillRange(LogicLiveObject attacker, SkillInfo skillInfo, bool isInSkillRange)
        {
            List<LogicLiveObject> list = null;
            PetSkillConfig skillConfig = LogicConfigManager.Instance.PetSkillConfig_skillid[skillInfo.skillId];
            bool isIgnorBasement = skillConfig.nothitbasement;
            Fix64 realSkillRange = skillInfo.GetRealSkillRange();
            if (realSkillRange <= Fix64.Zero || !isInSkillRange)
            {
                list = GetLiveListInAll(attacker.Gid, attacker.Camp, TARGET_CAMP_TYPE.All, isIgnorBasement);
            }
            else
            {
                if (skillInfo.skillRangeType == SKILL_SEEK_RANGE_TYPE.AroundCircle)
                {
                    list = GetLiveListInCircle(attacker.LogicPos, realSkillRange, attacker.Gid, attacker.Camp, TARGET_CAMP_TYPE.All, isIgnorBasement);
                }
                else
                {
                    list = GetLiveListInRectangle(attacker.LogicPos, realSkillRange, (Fix64)skillInfo.skillRangeZ, attacker.Gid, attacker.Camp, TARGET_CAMP_TYPE.All, isIgnorBasement);
                }
            }
            return list;
        }

# if UNITY_EDITOR
        public List<LogicObjectBase> RemoveList => _removeList;
#endif
    }
}
