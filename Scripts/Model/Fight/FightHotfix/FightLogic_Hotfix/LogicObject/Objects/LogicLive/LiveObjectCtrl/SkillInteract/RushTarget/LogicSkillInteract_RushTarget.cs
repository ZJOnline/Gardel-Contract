using Excel;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class LogicSkillInteract_RushTarget : LogicSkillInteract_Base
{
    private SkillEventRushTarget _eventRushTarget;
    private LogicLiveObject _target;
    private PetSkillConfig _skillConfig;
    private int _skillLvl;

    private bool _isStart;
    private Fix64 _tick;
    private FixVector3 _endPos;
    private FixVector3 _velocity;
    private Fix64 _readyDuration;
    private Fix64 _colliderSizeZ;
    private List<LogicLiveObject> _collideList;

    public LogicSkillInteract_RushTarget(LogicSkillInteractCtrl ctrl) : base(ctrl)
    {
        _collideList = new List<LogicLiveObject>();
    }


    public override void Update(Fix64 deltaTime)
    {
        if (_isStart)
        {
            if (_tick < _readyDuration)
            {
                _tick += deltaTime;
            }
            else
            {
                UpdateRush(deltaTime);
            }
        }
    }

    public void Start(SkillEventRushTarget eventRushTarget, LogicLiveObject target, int skillLvl)
    {
        if (!_isStart)
        {
            _isStart = true;
            _eventRushTarget = eventRushTarget;
            _target = target;
            _skillLvl = skillLvl;

            _endPos = new FixVector3(target.LogicPos.x, Fix64.Zero, target.LogicPos.z);
            _velocity = (_endPos - _ctrl.LogicLiveObject.LogicPos).GetNormalized() * (Fix64)eventRushTarget.rushSpeed;
            _tick = Fix64.Zero;
            _skillConfig = PetConfigUtil.GetSkillConfig(eventRushTarget.GetSkillInfo().skillId);
            _readyDuration = (Fix64)eventRushTarget.readyDuration;
            _colliderSizeZ = (Fix64)eventRushTarget.colliderSizeZ;
            if (eventRushTarget.markBuffId > 0)
                BuffProcessor.AttachBuff(target, eventRushTarget.markBuffId, _ctrl.LogicLiveObject);
            _ctrl.LogicLiveObject.AddSpecialState(FightSpecialStateEnum.ControlFree);
            _ctrl.LogicLiveObject.CastEvent(FightLogic_Hotfix.Scripts.Data.LogicObjectEvent.StartRushTarget, eventRushTarget, target);
        }
    }

    public override void Stop()
    {
        if (_isStart)
        {
            _isStart = false;
            if (_eventRushTarget.markBuffId > 0)
                _target.RemoveBuffByAttacker(_ctrl.LogicLiveObject, _eventRushTarget.markBuffId);
            _target = null;
            _eventRushTarget = null;
            _collideList.Clear();
            _ctrl.LogicLiveObject.RemoveSpecialState(FightSpecialStateEnum.ControlFree);
            _ctrl.LogicLiveObject.CastEvent(FightLogic_Hotfix.Scripts.Data.LogicObjectEvent.StopRushTarget);
        }
    }

    private void UpdateRush(Fix64 deltaTime)
    {
        FixVector3 offset = _endPos - _ctrl.LogicLiveObject.LogicPos;
        Fix64 sqrDistance = FixVector3.SqrMagnitude(offset);
        Fix64 moveStep = deltaTime * _eventRushTarget.rushSpeed;
        if (sqrDistance > moveStep * moveStep)
        {
            MoveTo(_ctrl.LogicLiveObject.LogicPos + _velocity * deltaTime);
        }
        else
        {
            MoveTo(_endPos);
            Stop();
        }
    }

    private void MoveTo(FixVector3 newPos)
    {
        _collideList.Clear();
        var attacker = _ctrl.LogicLiveObject;
        List<LogicLiveObject> targetList = attacker.BattleLogic.LogicObjectManager.GetLiveListInAll(attacker.Gid, attacker.Camp, TARGET_CAMP_TYPE.All, _skillConfig.nothitbasement);
        if (targetList != null)
        {
            LogicLiveObject liveObject;
            for (int i = 0, count = targetList.Count; i < count; i++)
            {
                liveObject = targetList[i];
                bool isInRange = GeometryUtil.IsPointInRectangle(liveObject.LogicPos, attacker.LogicPos, newPos, _colliderSizeZ);
                if (isInRange)
                {
                    _collideList.Add(liveObject);
                }
            }
        }

        attacker.SetLogicPosOnly(newPos);
        var target = SkillSeekTargetUtil.SeekSkillTarget(attacker, _collideList, _eventRushTarget.GetSkillInfo().seekTargetInfo);
        if (target != null)
        {
            OnCollistion(target);
        }
    }

    private void OnCollistion(LogicLiveObject target)
    {
        var computeComponent = _ctrl.LogicLiveObject.BattleLogic.ComputeComponent;
        var context = computeComponent.OnBeginHit(_ctrl.LogicLiveObject, _skillConfig.skillid, _skillLvl);
        computeComponent.OnHit(target, _eventRushTarget.hitNode, context);
        computeComponent.OnEndHit(context);
        Stop();
    }
}
