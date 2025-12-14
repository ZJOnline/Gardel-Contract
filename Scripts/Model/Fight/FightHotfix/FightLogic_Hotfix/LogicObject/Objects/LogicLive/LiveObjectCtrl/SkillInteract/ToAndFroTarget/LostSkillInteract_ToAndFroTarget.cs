using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;

public class LogicSkillInteract_ToAndFroTarget : LogicSkillInteract_Base
{
    private Fix64 _speed;
    private Fix64 _duration;
    private SkillSeekTargetInfo _seekTargetInfo;

    private Fix64 _tick;
    private Fix64 _selectTargetCountDown;
    private LogicLiveObject _target;
    private bool _isStart;

    private readonly Fix64 SelectTargetCd = Fix64.One;

    public LogicSkillInteract_ToAndFroTarget(LogicSkillInteractCtrl ctrl) : base(ctrl)
    {
    }

    public override void Update(Fix64 deltaTime)
    {
        if (_isStart)
        {
            UpdateMoveToTarget(deltaTime);
            UpdateTick(deltaTime);
            UpdateSelectTargetCountDown(deltaTime);
        }
    }

    private void UpdateTick(Fix64 deltaTime)
    {
        _tick += deltaTime;
        if (_tick >= _duration)
        {
            Stop();
        }
    }

    private void UpdateMoveToTarget(Fix64 deltaTime)
    {
        if (_target != null)
        {
            if (_target.IsDead)
            {
                SelectTarget();
            }
            else
            {
                Fix64 moveStep = deltaTime * _speed;
                bool isReachTarget = _ctrl.LogicLiveObject.MoveStep(_target.LogicPos, moveStep, true, true, PosBoundType.All);
                if (isReachTarget)
                {
                    SelectTarget();
                }
            }
        }
    }

    private void UpdateSelectTargetCountDown(Fix64 deltaTime)
    {
        if (_selectTargetCountDown > Fix64.Zero)
        {
            _selectTargetCountDown -= deltaTime;
            if (_selectTargetCountDown <= Fix64.Zero)
            {
                SelectTarget();
            }
        }
    }

    public override void Stop()
    {
        if (_isStart)
        {
            _isStart = false;
            _ctrl.LogicLiveObject.RemoveSpecialState(FightSpecialStateEnum.ControlFree);
        }
    }

    public void Start(SkillEventToAndFroTarget eventToAndFroTarget)
    {
        if (!_isStart)
        {
            _isStart = true;
            _ctrl.LogicLiveObject.AddSpecialState(FightSpecialStateEnum.ControlFree);
        }

        _tick = Fix64.Zero;
        _speed = (Fix64)eventToAndFroTarget.speed;
        _duration = (Fix64)eventToAndFroTarget.duration;
        _seekTargetInfo = eventToAndFroTarget.seekTargetInfo;
        SelectTarget();
    }

    private void SelectTarget()
    {
        var owner = _ctrl.LogicLiveObject;
        List<LogicLiveObject> targetList = owner.BattleLogic.LogicObjectManager.GetLiveListInAll(owner.Gid, owner.Camp, TARGET_CAMP_TYPE.All, true);
        targetList.Remove(_target);
        List<LogicLiveObject> selectList = SkillSeekTargetUtil.SeekSkillTargets(owner, targetList, _seekTargetInfo);
        if (selectList == null || selectList.Count == 0)
        {
            _target = null;
            _selectTargetCountDown = SelectTargetCd;
        }
        else
        {
            _target = selectList[0];
        }
    }
}
