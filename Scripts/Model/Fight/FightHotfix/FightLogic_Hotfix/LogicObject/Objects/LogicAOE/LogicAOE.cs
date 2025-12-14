using Excel;
using FightLogic_Hotfix.Scripts.Battle;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.LogicObject
{
    public class LogicAOE : LogicSkillObject
    {
        private LogicAOEData _logicAOEData;
        private PetSkillConfig _petSkillConfig;
        private bool _executing;
        private Fix64 _tick;
        private int _count;
        private int _hitTimes;
        private Fix64 _hitInterval;
        private Fix64 _hitDelay;
        private Queue<List<LogicLiveObject>> _delayHitQueue = new Queue<List<LogicLiveObject>>();
        private List<Fix64> _delayHitTick = new List<Fix64>();

        public LogicAOE(LogicObjectType objectType) : base(objectType)
        {
        }

        public override void OnDispose()
        {
            _executing = false;
            _logicAOEData = null;
            _petSkillConfig = null;
            _tick = Fix64.Zero;
            _count = 0;
            _delayHitQueue.Clear();
            _delayHitTick.Clear();
            base.OnDispose();
        }

        internal override void OnSetData(BattleLogic battleLogic, LogicDataBase logicData)
        {
            base.OnSetData(battleLogic, logicData);
            _logicAOEData = logicData as LogicAOEData;
            _petSkillConfig = LogicConfigManager.Instance.PetSkillConfig_skillid[_logicAOEData.skillId];
            _executing = true;
            _hitTimes = Math.Max(1, _logicAOEData.aoeInfo.hitInfo.hitTimes);
            _hitInterval = (Fix64)_logicAOEData.aoeInfo.hitInfo.hitInterval;
            _hitDelay = (Fix64)_logicAOEData.aoeInfo.hitInfo.hitDelay;
            if (_logicAOEData.aoeInfo.effectInfo.aoeEffectType == SKILL_AOE_EFFECT_TYPE.Range)
            {
                _tick = _hitDelay;
            }
            else
            {
                _tick = Fix64.Zero;
            }
            InitPos();
        }

        private void InitPos()
        {
            if (_logicAOEData.fixedLocation == null)
            {
                var rangeSubType = _logicAOEData.aoeInfo.rangeInfo.rangeSubType;
                switch (rangeSubType)
                {
                    case SKILL_RANGE_SUB_TYPE.SelfAround:
                        if (Caster != null)
                        {
                            LogicPos = Caster.LogicPos;
                        }
                        break;
                    case SKILL_RANGE_SUB_TYPE.TargetAround:
                        var target = Caster.GetSkillTarget(_logicAOEData.skillId);
                        if (target != null)
                        {
                            LogicPos = target.LogicPos;
                        }
                        break;
                    case SKILL_RANGE_SUB_TYPE.SelfFront:
                        var zPos = Caster.LogicPosZ;
                        var xOffset = (Fix64)_logicAOEData.aoeInfo.rangeInfo.xLength / 2;
                        xOffset *= Caster.Forward == FaceDir.Right ? 1 : -1;
                        var xPos = Caster.LogicPosX + xOffset;
                        LogicPos = new FixVector3(xPos, Fix64.Zero, zPos);
                        break;
                }
                if (Caster != null)
                {
                    var sign = Caster.Forward == FaceDir.Right ? 1 : -1;
                    LogicPos += new FixVector3((Fix64)_logicAOEData.aoeInfo.rangeInfo.centerOffsetX * sign, Fix64.Zero, Fix64.Zero);
                }
            }
            else
            {
                LogicPos = _logicAOEData.fixedLocation.Value;
            }
        }

        protected override void OnUpdate(Fix64 deltaTime)
        {
            base.OnUpdate(deltaTime);
            if (!_executing || BattleLogic.IsFinish)
            {
                return;
            }
            UpdatePos();
            if (_logicAOEData.aoeInfo.effectInfo.aoeEffectType == SKILL_AOE_EFFECT_TYPE.Range)
            {
                UpdateRangeEffectAOE(deltaTime);
            }
            else
            {
                UpdateEveryoneEffectAOE(deltaTime);
            }
        }

        private void UpdatePos()
        {
            if (_logicAOEData.aoeInfo.rangeInfo.isFollow)
            {
                InitPos();
            }
        }

        private void UpdateRangeEffectAOE(Fix64 deltaTime)
        {
            _tick -= deltaTime;
            if (_tick <= Fix64.Zero)
            {
                _tick += _hitInterval;
                _count += 1;
                DoAOE();
                if (_count >= _hitTimes)
                {
                    OnDispose();
                }
            }
        }

        private void UpdateEveryoneEffectAOE(Fix64 deltaTime)
        {
            _tick -= deltaTime;
            if (_tick <= Fix64.Zero && _count < _hitTimes)
            {
                _tick += _hitInterval;
                _count += 1;
                FocusEveryone();
            }
            if (_delayHitTick.Count > 0)
            {
                for (var i = _delayHitTick.Count - 1; i >= 0; i--)
                {
                    _delayHitTick[i] -= deltaTime;
                    if (_delayHitTick[i] <= Fix64.Zero)
                    {
                        _delayHitTick.RemoveAt(i);
                        DelayHitEveryone();
                    }
                }
            }
            else
            {
                if (_count >= _logicAOEData.aoeInfo.hitInfo.hitTimes)
                {
                    OnDispose();
                }
            }
        }

        private void FocusEveryone()
        {
            List<LogicLiveObject> targetList = SelectTargets();
            _delayHitQueue.Enqueue(targetList);
            _delayHitTick.Add(_hitDelay);
            if (targetList != null && targetList.Count > 0)
            {
                AOEInfo aoeInfo = _logicAOEData.aoeInfo;
                for (var i = 0; i < targetList.Count; i++)
                {
                    var target = targetList[i];
                    var faceDir = target.LogicPosX >= Caster.LogicPosX ? FaceDir.Right : FaceDir.Left;
                    target.CastEvent(LogicObjectEvent.SetDepthLayer, 0);
                    target.CastEvent(LogicObjectEvent.HittedEffect,
                        Caster.Gid,
                        aoeInfo.effectInfo.skillEffectInfo,
                        aoeInfo.effectInfo.effectPoint, false, faceDir);
                }
            }
        }

        private void DelayHitEveryone()
        {
            List<LogicLiveObject> targetList = _delayHitQueue.Dequeue();
            Hit(targetList);
        }

        private void DoAOE()
        {
            List<LogicLiveObject> targetList = SelectTargets();
            Hit(targetList);
        }

        private void Hit(List<LogicLiveObject> targetList)
        {
            if (targetList != null && targetList.Count > 0)
            {
                var context = BattleLogic.ComputeComponent.OnBeginHit(Caster, _logicAOEData.skillId, _logicAOEData.skillLv);
                BattleLogic.ComputeComponent.OnHit(targetList, _logicAOEData.aoeInfo.hitInfo.hitNode, context);
                BattleLogic.ComputeComponent.OnEndHit(context);
            }
        }

        private List<LogicLiveObject> SelectTargets()
        {
            AOEInfo aoeInfo = _logicAOEData.aoeInfo;
            List<LogicLiveObject> targetList = null;
            switch (_logicAOEData.aoeInfo.rangeInfo.rangeType)
            {
                case SKILL_RANGE_TYPE.Single:
                    var target = Caster.GetSkillTarget(_logicAOEData.skillId);
                    if (target != null)
                        targetList = new List<LogicLiveObject>() { target };
                    break;
                case SKILL_RANGE_TYPE.FullScreen:
                    targetList = BattleLogic.LogicObjectManager.GetLiveListInAll(Caster.Gid, Caster.Camp, TARGET_CAMP_TYPE.All, _petSkillConfig.nothitbasement);
                    break;
                case SKILL_RANGE_TYPE.Range:
                    switch (aoeInfo.rangeInfo.shape)
                    {
                        case SKILL_AOE_RANGE_SHAPE.Circle:
                            targetList = BattleLogic.LogicObjectManager.GetLiveListInCircle(
                                LogicPos,
                                (Fix64)aoeInfo.rangeInfo.radias,
                                Caster.Gid,
                                Caster.Camp,
                                TARGET_CAMP_TYPE.All,
                                _petSkillConfig.nothitbasement);
                            break;
                        case SKILL_AOE_RANGE_SHAPE.Rectangle:
                            targetList = BattleLogic.LogicObjectManager.GetLiveListInRectangle(LogicPos, (Fix64)aoeInfo.rangeInfo.xLength, (Fix64)aoeInfo.rangeInfo.zLength, Caster.Gid, Caster.Camp, TARGET_CAMP_TYPE.All, _petSkillConfig.nothitbasement);
                            break;
                    }
                    break;

            }
            targetList = SkillSeekTargetUtil.SeekSkillTargets(Caster, targetList, aoeInfo.hitInfo.seekTargetInfo, aoeInfo.hitInfo.maxHitNum);
            return targetList;
        }

        public LogicAOEData LogicAOEData => _logicAOEData;

        public override LogicLiveObject Caster => _logicAOEData.caster;
    }
}
