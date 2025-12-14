using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.Data.LogicData;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.Skill
{
    public class SkillProgress
    {

        /// <summary>
        /// 技能
        /// </summary>
        private LogicSkill _skill;
        /// <summary>
        /// 节点对应的SkillEvent
        /// </summary>
        private SkillEventBase _skillEvent;
        /// <summary>
        /// SkillEvent执行时间戳
        /// </summary>
        private Fix64 _time;
        /// <summary>
        /// 子节点列表
        /// </summary>
        private List<SkillProgress> _spList = new List<SkillProgress>();

        /// <summary>
        /// 是否执行过
        /// </summary>
        private bool _executed;
        /// <summary>
        /// 是否完成
        /// </summary>
        private bool _finished;
        /// <summary>
        /// 计时器
        /// </summary>
        private Fix64 _tick;
        /// <summary>
        /// 能否执行子节点
        /// </summary>
        private bool _canExecuteChildren;
        /// <summary>
        /// 随机节点时，选中执行的子节点
        /// </summary>
        private SkillProgress _selectChild;

        /// <summary>
        /// 技能结束时，需要被取消的命中自己效果
        /// </summary>
        private List<SkillEventHitSelf> _cancelSkillEventHitSelfList = new List<SkillEventHitSelf>();


        public void Dispose(bool release)
        {
            _executed = false;
            _finished = false;
            _canExecuteChildren = true;
            _selectChild = null;
            _tick = Fix64.Zero;
            CancelHitSelf();
            for (int i = 0; i < _spList.Count; ++i)
            {
                _spList[i].Dispose(release);
            }
            if (release)
            {
                _skill = null;
                _time = Fix64.Zero;
                _skillEvent = null;
                _spList.Clear();
                SkillProgressPool.Instance.Reclaim(this);
            }
        }

        public void InitSkillEvent(LogicSkill skill, SkillEventBase skillEvent, Fix64 intervalTime)
        {
            _skill = skill;
            _skillEvent = skillEvent;
            _time = intervalTime + (Fix64)_skillEvent.time;
            _canExecuteChildren = true;
            for (int i = 0; i < skillEvent.children.Count; ++i)
            {
                SkillEventBase childEvent = skillEvent.children[i];
                for (int j = 0; j < childEvent.times; ++j)
                {
                    SkillProgress sp = SkillProgressPool.Instance.GetSkillProgress();
                    sp.InitSkillEvent(skill, childEvent, j * (Fix64)childEvent.interval);
                    _spList.Add(sp);
                }
            }
        }

        public bool OnUpdate(Fix64 deltaTime)
        {
            if (_finished)
            {
                return true;
            }

            _tick += deltaTime;
            if (!_executed && _tick >= _time)
            {
                _executed = true;
                Execute();
            }

            if (_executed && _canExecuteChildren)
            {
                _finished = ExecuteChildren(deltaTime);
                return _finished;
            }
            return false;
        }

        private bool ExecuteChildren(Fix64 deltaTime)
        {
            switch (_skillEvent.eventType)
            {
                case SKILL_EVENT_TYPE.Random:
                    return ExcuteChildren_Random(deltaTime);
                default:
                    return ExcuteChildren_Default(deltaTime);
            }
        }

        private bool ExcuteChildren_Random(Fix64 deltaTime)
        {
            bool finish = true;
            if (_selectChild == null)
            {
                SkillEventRandom randomNode = _skillEvent as SkillEventRandom;
                int randomIndex = _skill.Caster.BattleLogic.Random.WeightRandom(randomNode.weightList);
                _selectChild = _spList[randomIndex];
            }
            if (_selectChild != null)
            {
                finish = _selectChild.OnUpdate(deltaTime) && finish;
            }
            return finish;
        }

        private bool ExcuteChildren_Default(Fix64 deltaTime)
        {
            bool finish = true;
            for (int i = 0, count = _spList.Count; i < count; ++i)
            {
                SkillProgress sp = _spList[i];
                finish = sp.OnUpdate(deltaTime) && finish;
            }
            return finish;
        }


        private void Execute()
        {
            switch (_skillEvent.eventType)
            {
                case SKILL_EVENT_TYPE.State:
                    DoLogicState();
                    break;
                case SKILL_EVENT_TYPE.End:
                    DoLogicEnd();
                    break;
                case SKILL_EVENT_TYPE.Action:
                    DoAction();
                    break;
                case SKILL_EVENT_TYPE.FX:
                    DoEffect();
                    break;
                case SKILL_EVENT_TYPE.AOE:
                    DoAOE();
                    break;
                case SKILL_EVENT_TYPE.Bullet:
                    DoBullet();
                    break;
                case SKILL_EVENT_TYPE.HitSelf:
                    DoHitSelf();
                    break;
                case SKILL_EVENT_TYPE.Visible:
                    DoVisible();
                    break;
                case SKILL_EVENT_TYPE.ChangePos:
                    DoChangePos();
                    break;
                case SKILL_EVENT_TYPE.FixRush:
                    DoFixRush();
                    break;
                case SKILL_EVENT_TYPE.CameraShake:
                    DoCameraShake();
                    break;
                case SKILL_EVENT_TYPE.Throw:
                    DoThrow();
                    break;
                case SKILL_EVENT_TYPE.Move:
                    DoMove();
                    break;
                case SKILL_EVENT_TYPE.MagicCircle:
                    DoMagicCircle();
                    break;
                case SKILL_EVENT_TYPE.Chain:
                    DoChain();
                    break;
                case SKILL_EVENT_TYPE.Summon:
                    DoSummon();
                    break;
                case SKILL_EVENT_TYPE.Audio:
                    DoAudio();
                    break;
                case SKILL_EVENT_TYPE.Flutter:
                    DoFlutter();
                    break;
                case SKILL_EVENT_TYPE.RushTarget:
                    DoRushTarget();
                    break;
                case SKILL_EVENT_TYPE.ToAndFroTarget:
                    DoToAndFroTarget();
                    break;
            }
        }

        private void DoLogicState()
        {
            SkillEventState stateEvent = _skillEvent as SkillEventState;
            _skill.SetStateType(stateEvent.stateType);
        }

        private void DoLogicEnd()
        {
            _skill.SetStateType(SKILL_STATE_TYPE.End);
        }

        private void DoAction()
        {
            SkillEventAction actionEvent = _skillEvent as SkillEventAction;
            AnimationLoopEnum loopEnum = actionEvent.isLoop ? AnimationLoopEnum.Loop : AnimationLoopEnum.No;
            AnimationAddIdleEnum addIdleEnum = actionEvent.isEndPause ? AnimationAddIdleEnum.No : AnimationAddIdleEnum.AddIdle;
            _skill.Caster.CastEvent(LogicObjectEvent.Animation, actionEvent.animationName, loopEnum, addIdleEnum, (float)_skill.TimeScale);
        }

        private void DoEffect()
        {
            SkillEventFx skillEventFx = _skillEvent as SkillEventFx;
            _skill.Caster.CastEvent(LogicObjectEvent.SkillEffect, skillEventFx, (float)_skill.TimeScale);
        }

        private void DoAOE()
        {
            SkillEventAOE skillEventAOE = _skillEvent as SkillEventAOE;
            LogicAOEData logicAOEData = new LogicAOEData();
            logicAOEData.skillId = _skill.SkillId;
            logicAOEData.skillLv = _skill.SkillLv;
            var caster = _skill.Caster;
            logicAOEData.caster = caster;
            logicAOEData.casterCamp = caster.Camp;
            logicAOEData.aoeInfo = skillEventAOE.aoeInfo;
            logicAOEData.fixedLocation = _skill.SkillPos;

            _skill.Caster.BattleLogic.CreateLogicObject(logicAOEData);
        }

        private void DoBullet()
        {
            SkillEventBullet skillEventBullet = _skillEvent as SkillEventBullet;

            if (skillEventBullet.maxCount <= 1)
            {
                LogicBulletData logicBulletData = new LogicBulletData();
                logicBulletData.skillId = _skill.SkillId;
                logicBulletData.skillLv = _skill.SkillLv;
                logicBulletData.skillInfo = _skill.SkillInfo;
                logicBulletData.caster = _skill.Caster;
                logicBulletData.bulletInfo = skillEventBullet.bulletInfo;
                logicBulletData.target = _skill.CurTarget;
                _skill.Caster.BattleLogic.CreateLogicObject(logicBulletData);
            }
            else
            {
                List<LogicLiveObject> targets = _skill.Caster.BattleLogic.LogicObjectManager.SeekSkillTargets(_skill.Caster, _skill.SkillInfo, true, skillEventBullet.maxCount);
                if (targets != null)
                {
                    for (var i = 0; i < targets.Count; i++)
                    {
                        LogicBulletData logicBulletData = new LogicBulletData();
                        logicBulletData.skillId = _skill.SkillId;
                        logicBulletData.skillLv = _skill.SkillLv;
                        logicBulletData.skillInfo = _skill.SkillInfo;
                        logicBulletData.caster = _skill.Caster;
                        logicBulletData.bulletInfo = skillEventBullet.bulletInfo;
                        logicBulletData.target = targets[i];

                        _skill.Caster.BattleLogic.CreateLogicObject(logicBulletData);
                    }
                }
            }
        }

        private void DoHitSelf()
        {
            SkillEventHitSelf skillEventHitSelf = _skillEvent as SkillEventHitSelf;
            var context = _skill.Caster.BattleLogic.ComputeComponent.OnBeginHit(_skill.Caster, _skill.SkillId, _skill.SkillLv);
            _skill.Caster.BattleLogic.ComputeComponent.OnHit(_skill.Caster, skillEventHitSelf.hitNode, context);
            _skill.Caster.BattleLogic.ComputeComponent.OnEndHit(context);
            if (skillEventHitSelf.isEndCancel)
            {
                _cancelSkillEventHitSelfList.Add(skillEventHitSelf);
            }
        }

        private void CancelHitSelf()
        {
            for (var i = 0; i < _cancelSkillEventHitSelfList.Count; i++)
            {
                List<SkillEffectInfo> skillEffectInfoList = new List<SkillEffectInfo>();
                SkillHitNodeProcessorUtil.Process(_skill.Caster, _skill.Caster, _cancelSkillEventHitSelfList[i].hitNode, _skill, skillEffectInfoList);
                for (int j = 0, abilityCount = skillEffectInfoList.Count; j < abilityCount; j++)
                {
                    SkillEffectInfo skillEffectInfo = skillEffectInfoList[j];
                    skillEffectInfo.skillEffect.Undo(_skill.Caster, _skill.Caster, 1);
                }

            }
            _cancelSkillEventHitSelfList.Clear();
        }

        private void DoVisible()
        {
            SkillEventVisible skillEventVisible = _skillEvent as SkillEventVisible;
            _skill.Caster.SetVisible(skillEventVisible.isVisible);
        }

        #region 瞬移
        private void DoChangePos()
        {
            SkillEventChangePos skillEventChangePos = _skillEvent as SkillEventChangePos;
            if (skillEventChangePos.isMark)
            {
                _skill.MarkPos();
            }
            switch (skillEventChangePos.type)
            {
                case SkillEventChangePosType.BehindTarget:
                    DoChangePos_BehindTarget(skillEventChangePos.param);
                    break;
                case SkillEventChangePosType.MarkPos:
                    DoChangePos_MarkPos();
                    break;
                case SkillEventChangePosType.TargetConcentrated:
                    DoChangePos_TargetConcentrated(skillEventChangePos.param);
                    break;
                case SkillEventChangePosType.SelfConcentrated:
                    DoChangePos_SelfConcentrated(skillEventChangePos.param);
                    break;
            }
        }

        private void DoChangePos_BehindTarget(SkillEventChangePosParam_Base paramBase)
        {
            var target = _skill.CurTarget;
            if (target != null)
            {
                SkillEventChangePosParam_BehindTarget param = paramBase as SkillEventChangePosParam_BehindTarget;
                int sign = target.Forward == FaceDir.Left ? 1 : -1;
                var newLogicPos = _skill.Caster.GetNearPosWithTarget(target, (Fix64)param.offset, sign);
                _skill.Caster.SetLogicPosCheckBound(newLogicPos, true, PosBoundType.All);
                _skill.Caster.FaceTo(target.Forward);
            }
        }

        private void DoChangePos_MarkPos()
        {
            _skill.ReturnToMarkPos();
        }

        private void DoChangePos_TargetConcentrated(SkillEventChangePosParam_Base paramBase)
        {
            SkillEventChangePosParam_TargetConcentrated param = paramBase as SkillEventChangePosParam_TargetConcentrated;
            int stepCount = 3;
            Fix64 range = (Fix64)param.range;
            int dir = _skill.Caster.Forward == FaceDir.Right ? -1 : 1;
            Fix64 step = range / stepCount;
            int maxCount = 0;
            FixVector3 targetPos = _skill.CurTarget.LogicPos;
            FixVector3 selectPos = targetPos;
            Fix64 x;
            Fix64 z;
            FixVector3 curPos;
            List<LogicLiveObject> list;
            for (int i = 1; i <= 2; i++)
            {
                for (int j = 0; j <= 2; j++)
                {
                    x = targetPos.x + i * step * dir;
                    z = targetPos.y + j * step;
                    curPos = new FixVector3(x, Fix64.Zero, z);
                    list = _skill.Caster.BattleLogic.LogicObjectManager.GetLiveListInCircle(curPos, range, _skill.Caster.Gid, _skill.Caster.Camp, param.camp, _skill.SkillConfig.nothitbasement);
                    if (list.Count > maxCount)
                    {
                        maxCount = list.Count;
                        selectPos = curPos;
                    }

                    if (j > 0)
                    {
                        x = targetPos.x + i * step * dir;
                        z = targetPos.y - j * step;
                        curPos = new FixVector3(x, Fix64.Zero, z);
                        list = _skill.Caster.BattleLogic.LogicObjectManager.GetLiveListInCircle(curPos, range, _skill.Caster.Gid, _skill.Caster.Camp, param.camp, _skill.SkillConfig.nothitbasement);
                        if (list.Count > maxCount)
                        {
                            maxCount = list.Count;
                            selectPos = curPos;
                        }
                    }


                    x = targetPos.x - i * step * dir;
                    z = targetPos.y + j * step;
                    curPos = new FixVector3(x, Fix64.Zero, z);
                    list = _skill.Caster.BattleLogic.LogicObjectManager.GetLiveListInCircle(curPos, range, _skill.Caster.Gid, _skill.Caster.Camp, param.camp, _skill.SkillConfig.nothitbasement);
                    if (list.Count > maxCount)
                    {
                        maxCount = list.Count;
                        selectPos = curPos;
                    }

                    if (j > 0)
                    {
                        x = targetPos.x - i * step * dir;
                        z = targetPos.y - j * step;
                        curPos = new FixVector3(x, Fix64.Zero, z);
                        list = _skill.Caster.BattleLogic.LogicObjectManager.GetLiveListInCircle(curPos, range, _skill.Caster.Gid, _skill.Caster.Camp, param.camp, _skill.SkillConfig.nothitbasement);
                        if (list.Count > maxCount)
                        {
                            maxCount = list.Count;
                            selectPos = curPos;
                        }
                    }
                }
            }
            _skill.Caster.SetLogicPosCheckBound(selectPos, true, PosBoundType.All);
        }


        private void DoChangePos_SelfConcentrated(SkillEventChangePosParam_Base paramBase)
        {
            SkillEventChangePosParam_SelfConcentrated param = paramBase as SkillEventChangePosParam_SelfConcentrated;
            var centerPos = _skill.Caster.LogicPos;
            var range = (Fix64)_skill.SkillInfo.skillRange;
            Fix64 randomOffset = (Fix64)param.random;
            FixVector3 selectPos = FixVector3.Zero;
            List<LogicLiveObject> list = _skill.Caster.BattleLogic.LogicObjectManager.GetLiveListInCircle(
                centerPos,
                range,
                _skill.Caster.Gid,
                _skill.Caster.Camp,
                param.camp,
                _skill.SkillConfig.nothitbasement);
            if (list.Count == 0)
            {
                Log.Debug("DoChangePos_SelfConcentrated1: No Target");
                return;
            }
            else if (list.Count == 1)
            {
                var logicPosX = list[0].LogicPosX + _skill.Caster.BattleLogic.Random.Range(-randomOffset, randomOffset);
                var logicPosZ = list[0].LogicPosZ + _skill.Caster.BattleLogic.Random.Range(-randomOffset, randomOffset);
                selectPos = new FixVector3(logicPosX, Fix64.Zero, logicPosZ);
            }
            else
            {
                Fix64 checkRange = (Fix64)param.range;
                List<LogicLiveObject> allList = _skill.Caster.BattleLogic.LogicObjectManager.GetLiveListInAll(_skill.Caster.Gid, _skill.Caster.Camp, param.camp, _skill.SkillConfig.nothitbasement);
                List<FixVector3> selectList = new List<FixVector3>();
                int maxNum = 0;
                for (var i = 0; i < list.Count; i++)
                {
                    var logicPosX = list[i].LogicPosX + _skill.Caster.BattleLogic.Random.Range(-randomOffset, randomOffset);
                    var logicPosZ = list[i].LogicPosZ + _skill.Caster.BattleLogic.Random.Range(-randomOffset, randomOffset);
                    FixVector3 select = new FixVector3(logicPosX, Fix64.Zero, logicPosZ);
                    int count = 0;
                    for (var j = 0; j < allList.Count; j++)
                    {
                        if (FixVector3.SqrDistance(select, allList[j].LogicPos) < checkRange * checkRange)
                        {
                            count++;
                        }
                    }
                    if (count >= maxNum)
                    {
                        if (count > maxNum)
                        {
                            maxNum = count;
                            selectList.Clear();
                        }
                        selectList.Add(select);
                    }
                    else if (count == maxNum)
                    {
                        selectList.Add(select);
                    }
                }

                if (selectList.Count == 0)
                {
                    Log.Debug("DoChangePos_SelfConcentrated2: No Target");
                    return;
                }
                else if (selectList.Count == 1)
                {
                    selectPos = selectList[0];
                }
                else
                {
                    int randomIndex = _skill.Caster.BattleLogic.Random.Range(0, selectList.Count - 1);
                    selectPos = selectList[randomIndex];
                }
            }
            _skill.Caster.SetLogicPosCheckBound(selectPos, true, PosBoundType.All);
        }
        #endregion


        private void DoFixRush()
        {
            SkillEventFixRush eventFixRush = _skillEvent as SkillEventFixRush;
            _skill.Caster.Rush(_skill, eventFixRush);
        }

        private void DoCameraShake()
        {
            SkillEventCameraShake eventCameraShake = _skillEvent as SkillEventCameraShake;
            _skill.Caster.BattleLogic.CastEvent(BattleEvent.CameraShake,
                eventCameraShake.duration,
                eventCameraShake.shakeInterval,
                eventCameraShake.strengthX,
                eventCameraShake.strengthY,
                eventCameraShake.rotateStrenth,
                eventCameraShake.startDumpTime);
        }

        private void DoThrow()
        {
            SkillEventThrow eventThrow = _skillEvent as SkillEventThrow;
            LogicLiveObject caster = _skill.Caster;
            //范围中心点
            FixVector3 centerPos = FixVector3.Zero;
            bool isValide = true; ;
            var rangeSubType = eventThrow.rangeInfo.rangeSubType;
            switch (rangeSubType)
            {
                case SKILL_RANGE_SUB_TYPE.SelfAround:
                    centerPos = caster.LogicPos;
                    break;
                case SKILL_RANGE_SUB_TYPE.TargetAround:
                    if (_skill.CurTarget != null)
                    {
                        centerPos = _skill.CurTarget.LogicPos;
                    }
                    else
                    {
                        isValide = false;
                    }
                    break;
                case SKILL_RANGE_SUB_TYPE.SelfFront:
                    var zPos = caster.LogicPosZ;
                    var xOffset = (Fix64)eventThrow.rangeInfo.xLength / 2;
                    xOffset *= caster.Forward == FaceDir.Right ? 1 : -1;
                    var xPos = caster.LogicPosX + xOffset;
                    centerPos = new FixVector3(xPos, Fix64.Zero, zPos);
                    break;
            }

            if (!isValide)
            {
                return;
            }

            //筛选目标
            List<LogicLiveObject> targetList = null;
            switch (eventThrow.rangeInfo.rangeType)
            {
                case SKILL_RANGE_TYPE.Single:
                    if (_skill.CurTarget != null)
                        targetList = new List<LogicLiveObject>() { _skill.CurTarget };
                    break;
                case SKILL_RANGE_TYPE.FullScreen:
                    targetList = _skill.Caster.BattleLogic.LogicObjectManager.GetLiveListInAll(caster.Gid, caster.Camp, TARGET_CAMP_TYPE.All, _skill.SkillConfig.nothitbasement);
                    break;
                case SKILL_RANGE_TYPE.Range:
                    switch (eventThrow.rangeInfo.shape)
                    {
                        case SKILL_AOE_RANGE_SHAPE.Circle:
                            targetList = _skill.Caster.BattleLogic.LogicObjectManager.GetLiveListInCircle(
                                centerPos,
                                (Fix64)eventThrow.rangeInfo.radias,
                                caster.Gid,
                                caster.Camp,
                                TARGET_CAMP_TYPE.All,
                                _skill.SkillConfig.nothitbasement);
                            break;
                        case SKILL_AOE_RANGE_SHAPE.Rectangle:
                            targetList = _skill.Caster.BattleLogic.LogicObjectManager.GetLiveListInRectangle(
                                centerPos,
                                (Fix64)eventThrow.rangeInfo.xLength,
                                (Fix64)eventThrow.rangeInfo.zLength,
                                caster.Gid,
                                caster.Camp,
                                TARGET_CAMP_TYPE.All,
                                _skill.SkillConfig.nothitbasement);
                            break;
                    }
                    break;

            }
            targetList = SkillSeekTargetUtil.SeekSkillTargets(caster, targetList, eventThrow.seekInfo, eventThrow.maxThrowNum);

            if (targetList == null || targetList.Count == 0)
                return;

            int casterDir = caster.Forward == FaceDir.Right ? 1 : -1;
            for (var i = 0; i < targetList.Count; i++)
            {
                if (eventThrow.isSetTargetPos)
                {
                    targetList[i].LogicPos = caster.LogicPos + new FixVector3((Fix64)eventThrow.offsetX * casterDir, Fix64.Zero, Fix64.Zero);
                }
                targetList[i].BeThrown(_skill.Caster, eventThrow.throwInfo, _skill.SkillId, _skill.SkillLv);
            }
        }


        private void DoMove()
        {
            SkillEventMove eventMove = _skillEvent as SkillEventMove;
            _skill.Caster.SkillMove(eventMove.moveInfo);
        }

        private void DoMagicCircle()
        {
            SkillEventMagicCircle eventMagicCircle = _skillEvent as SkillEventMagicCircle;
            LogicMagicCircleData circleData = new LogicMagicCircleData();
            circleData.skillId = _skill.SkillId;
            circleData.skillLv = _skill.SkillLv;
            var caster = _skill.Caster;
            circleData.caster = caster;
            circleData.circleInfo = eventMagicCircle.circleInfo;
            circleData.fixedLocation = _skill.SkillPos;
            _skill.Caster.BattleLogic.CreateLogicObject(circleData);
        }

        private void DoChain()
        {
            SkillEventChain eventChain = _skillEvent as SkillEventChain;
            LogicChainData chainData = new LogicChainData();
            chainData.skillId = _skill.SkillId;
            chainData.skillLv = _skill.SkillLv;
            chainData.caster = _skill.Caster;
            chainData.target = _skill.Caster.GetSkillTarget(_skill.SkillId);
            chainData.chainInfo = eventChain.chainInfo;

            _skill.Caster.BattleLogic.CreateLogicObject(chainData);
        }

        private void DoSummon()
        {
            SkillEventSummon eventSummon = _skillEvent as SkillEventSummon;
            if (_skill.SkillPos.HasValue)
            {
                _skill.Caster.Summon(eventSummon.summonCfgId, null, _skill.SkillPos);
            }
            else
            {
                _skill.Caster.Summon(eventSummon.summonCfgId, null, FixVector3.Zero);
            }
        }

        private void DoAudio()
        {
            SkillEventAudio eventAudio = _skillEvent as SkillEventAudio;
            _skill.Caster.BattleLogic.CastEvent(BattleEvent.PlayAudio, eventAudio.audioId);
        }

        private void DoFlutter()
        {
            SkillEventFlutter eventFlutter = _skillEvent as SkillEventFlutter;
            if (eventFlutter.isMarkPos)
            {
                _skill.MarkPos();
            }
            _skill.Caster.Flutter(eventFlutter, _skill.SkillLv);
        }

        private void DoRushTarget()
        {
            SkillEventRushTarget eventRushTarget = _skillEvent as SkillEventRushTarget;
            LogicLiveObject target = _skill.CurTarget;
            if(target != null)
            {
                _skill.Caster.RushTarget(eventRushTarget, target, _skill.SkillLv);
            }
        }

        private void DoToAndFroTarget()
        {
            SkillEventToAndFroTarget eventToAndFroTarget = _skillEvent as SkillEventToAndFroTarget;
            _skill.Caster.ToAndFroTarget(eventToAndFroTarget);
        }
    }
}
