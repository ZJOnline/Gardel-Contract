using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LogicSkillInteract_Thrown : LogicSkillInteract_Base
{
    private int _skillId;
    private int _skillLvl;
    private LogicLiveObject _attacker;
    private SkillThrowInfo _throwInfo;
    private ThrowSpeedInfo _speedInfo;

    private bool _isStart;
    private FixVector3 _endPos;
    private Fix64 _timeTick;
    private bool _isDone;

    public LogicSkillInteract_Thrown(LogicSkillInteractCtrl ctrl) : base(ctrl)
    {
    }

    protected override void OnDispose()
    {
        _isDone = false;
        _isStart = false;
        _attacker = null;
        _throwInfo = null;
        _speedInfo = null;
    }


    public override void Update(Fix64 deltaTime)
    {
        if (_isStart)
        {
            _timeTick -= deltaTime;
            if (_timeTick <= Fix64.Zero)
            {
                Stop();
            }
        }
    }

    public void Start(LogicLiveObject attacker, SkillThrowInfo throwInfo, int skillId, int skillLvl)
    {
        _isStart = true;
        _skillId = skillId;
        _skillLvl = skillLvl;
        _attacker = attacker;
        _throwInfo = throwInfo;
        _speedInfo = throwInfo.speedInfo;
        int attackerDir = attacker.Forward == FaceDir.Right ? 1 : -1;

        Fix64 upTime;
        Fix64 yUpInitV = (Fix64)_speedInfo.yUpInitV;
        Fix64 yUpAcc = (Fix64)_speedInfo.yUpAcc;
        Fix64 yUpMaxTime = (Fix64)_speedInfo.yUpMaxTime;
        Fix64 ydownInitV = (Fix64)_speedInfo.yDownInitV;
        Fix64 ydownAcc = (Fix64)_speedInfo.yDownAcc;
        if (yUpAcc >= Fix64.Zero)
        {
            upTime = yUpMaxTime;
        }
        else
        {
            if (yUpMaxTime > 0)
            {
                upTime = Fix64.Min(yUpMaxTime, yUpInitV / -yUpAcc);
            }
            else
            {
                upTime = yUpInitV / -yUpAcc;
            }
        }
        Fix64 yDistance = yUpInitV * upTime + yUpAcc * upTime * upTime / 2;
        Fix64 suspendTime = (Fix64)_speedInfo.suspendDuration;
        Fix64 downTime;
        if (ydownAcc == Fix64.Zero)
        {
            downTime = yDistance / ydownInitV;
        }
        else
        {
            downTime = (-2 * ydownInitV + Fix64.Sqrt(4 * ydownInitV * ydownInitV + 8 * ydownAcc * yDistance)) / (2 * ydownAcc); //t=[-2V±√(4V^2+8aS)]/2a
        }
        
        Fix64 totalTime = upTime + suspendTime + downTime;

        _timeTick = totalTime;

        if (!Owner.IsControlFree)
        {
            _isDone = true;
            Fix64 xDistance = _speedInfo.xInitV * totalTime + _speedInfo.xAcc * totalTime * totalTime * attackerDir / 2;
            _endPos = Owner.LogicPos + new FixVector3(xDistance, Fix64.Zero, Fix64.Zero);
            Owner.CastEvent(LogicObjectEvent.BeThrown, attacker, throwInfo, skillId, skillLvl);
            Owner.AddSpecialState(FightSpecialStateEnum.ControlFree);
            Owner.AddSpecialState(FightSpecialStateEnum.Palsy);
        }
    }

    public override void Stop()
    {
        if(_isStart)
        {
            _isStart = false;
            if (_isDone)
            {
                _isDone = false;
                Owner.RemoveSpecialState(FightSpecialStateEnum.ControlFree);
                Owner.RemoveSpecialState(FightSpecialStateEnum.Palsy);
                Owner.LogicPos = _endPos;
            }
            var context = Owner.BattleLogic.ComputeComponent.OnBeginHit(_attacker, _skillId, _skillLvl);
            Owner.BattleLogic.ComputeComponent.OnHit(Owner, _throwInfo.hitNode, context);
            Owner.BattleLogic.ComputeComponent.OnEndHit(context);
        }
    }
}
