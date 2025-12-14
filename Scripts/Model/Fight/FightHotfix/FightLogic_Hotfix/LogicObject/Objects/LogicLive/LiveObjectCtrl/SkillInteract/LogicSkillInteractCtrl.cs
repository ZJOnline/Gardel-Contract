using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LogicCtrl;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LogicSkillInteractCtrl : LiveObjectCtrlBase
{
    private LogicSkillInteract_Thrown _thrownAction;//被抛
    private LogicSkillInteract_KnockBack _knockBackAction;//被击退
    private LogicSkillInteract_Move _moveAction;//移动
    private LogicSkillInteract_BeSealed _sealedAction;//被封印
    private LogicSkillInteract_Attracted _attractedAction;//被吸引
    private LogicSkillInteract_Flutter _flutterAction;//虎扑
    private LogicSkillInteract_RushTarget _rushTargetAction;//向目标冲锋
    private LogicSkillInteract_ToAndFroTarget _toAndFroTargetAction;//在目标间来回移动

    private LogicSkillInteract_Base _curAction;
    public LogicSkillInteractCtrl(LogicLiveObject logicObject) : base(logicObject)
    {
    }


    protected override void OnDispose()
    {
        _thrownAction?.Dispose();
        _knockBackAction?.Dispose();
        _moveAction?.Dispose();
        _sealedAction?.Dispose();
        _attractedAction?.Dispose();
        _flutterAction?.Dispose();
        _rushTargetAction?.Dispose();
        _toAndFroTargetAction?.Dispose();
    }


    protected override void OnUpdate(Fix64 deltaTime)
    {
        _thrownAction?.Update(deltaTime);
        _knockBackAction?.Update(deltaTime);
        _moveAction?.Update(deltaTime);
        _sealedAction?.Update(deltaTime);
        _attractedAction?.Update(deltaTime);
        _flutterAction?.Update(deltaTime);
        _rushTargetAction?.Update(deltaTime);
        _toAndFroTargetAction?.Update(deltaTime);
    }


    internal void BeThrown(LogicLiveObject attacker, SkillThrowInfo throwInfo, int skillId, int skillLvl)
    {
        if (_thrownAction == null)
        {
            _thrownAction = new LogicSkillInteract_Thrown(this);
        }
        _thrownAction.Start(attacker, throwInfo, skillId, skillLvl);
    }

    internal void KnockBack(LogicLiveObject attacker, SkillKnockBackInfo knockBackInfo)
    {
        if (LogicLiveObject.IsControlFree)
        {
            return;
        }

        if (_knockBackAction == null)
        {
            _knockBackAction = new LogicSkillInteract_KnockBack(this);
        }
        _knockBackAction.Start(attacker, knockBackInfo);
    }

    internal void SkillMove(SkillMoveInfo moveInfo)
    {
        if (_moveAction == null)
        {
            _moveAction = new LogicSkillInteract_Move(this);
        }
        _moveAction.Start(moveInfo);
    }

    internal void BeSealed(SkillSealedInfo sealedInfo)
    {
        if (_sealedAction == null)
        {
            _sealedAction = new LogicSkillInteract_BeSealed(this);
        }
        _sealedAction.Start(sealedInfo);
    }

    internal void BeAttracted(SkillAttractedInfo attractedInfo)
    {
        if (_attractedAction == null)
        {
            _attractedAction = new LogicSkillInteract_Attracted(this);
        }
        _attractedAction.Start(attractedInfo);
    }

    internal void StopAttracted(LogicLiveObject attacker)
    {
        _attractedAction?.StopByAttacker(attacker);
    }

    internal void Flutter(SkillEventFlutter eventFlutter, int skillLvl)
    {
        if (_flutterAction == null)
        {
            _flutterAction = new LogicSkillInteract_Flutter(this);
        }
        _flutterAction.Start(eventFlutter, skillLvl);
    }

    internal void RushTarget(SkillEventRushTarget eventRushTarget, LogicLiveObject target, int skillLvl)
    {
        if(_rushTargetAction == null)
        {
            _rushTargetAction = new LogicSkillInteract_RushTarget(this);
        }
        _rushTargetAction.Start(eventRushTarget, target, skillLvl);
    }

    internal void ToAndFroTarget(SkillEventToAndFroTarget eventToAndFroTarget)
    {
        if(_toAndFroTargetAction == null)
        {
            _toAndFroTargetAction = new LogicSkillInteract_ToAndFroTarget(this);
        }
        _toAndFroTargetAction.Start(eventToAndFroTarget);
    }
}
