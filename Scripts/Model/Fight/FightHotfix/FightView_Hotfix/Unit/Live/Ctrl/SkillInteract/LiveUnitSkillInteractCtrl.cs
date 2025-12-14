using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class LiveUnitSkillInteractCtrl : LiveUnitCtrlBase
{
    private LiveUnitSkillInteract_Thrown _thrownAction;
    private LiveUnitSkillInteract_KnockBack _knockBackAction;
    private LiveUnitSkillInteract_Move _moveAction;
    private LiveUnitSkillInteract_Attracted _attractedAction;
    private LiveUnitSkillInteract_Flutter _flutterAction;
    private LiveUnitSkillInteract_RushTarget _rushTargetAction;
    public LiveUnitSkillInteractCtrl(UnitBase unit) : base(unit)
    {
    }

    public override void OnReset()
    {
    }

    public override void OnDispose()
    {
        _thrownAction?.OnDispose();
        _knockBackAction?.OnDispose();
        _moveAction?.OnDispose();
        _attractedAction?.OnDispose();
        _flutterAction?.OnDispose();
        _rushTargetAction?.OnDispose();
    }

    public override void OnUpdate(float deltaTime)
    {
        _thrownAction?.OnUpdate(deltaTime);
        _knockBackAction?.OnUpdate(deltaTime);
        _moveAction?.OnUpdate(deltaTime);
        _attractedAction?.OnUpdate(deltaTime);
        _flutterAction?.OnUpdate(deltaTime);
        _rushTargetAction?.OnUpdate(deltaTime);
    }

    public void BeThrown(LogicLiveObject attacker, SkillThrowInfo throwInfo, int skillId, int skillLvl)
    {
        if (_thrownAction == null)
        {
            _thrownAction = new LiveUnitSkillInteract_Thrown(this);
        }
        _thrownAction.Start(attacker, throwInfo, skillId, skillLvl);
    }

    public void KnockBack(LogicLiveObject attacker, SkillKnockBackInfo knockBackInfo)
    {
        if(_knockBackAction == null)
        {
            _knockBackAction = new LiveUnitSkillInteract_KnockBack(this);
        }
        _knockBackAction.Start(attacker, knockBackInfo);
    }

    public void SkillMove(SkillMoveInfo moveInfo)
    {
        if (_moveAction == null)
        {
            _moveAction = new LiveUnitSkillInteract_Move(this);
        }
        _moveAction.Start(moveInfo);
    }

    public void Attracted(SkillAttractedInfo attractedInfo)
    {
        if(_attractedAction == null)
        {
            _attractedAction = new LiveUnitSkillInteract_Attracted(this);
        }
        _attractedAction.Start(attractedInfo);
    }

    public void StartFlutter(SkillEventFlutter eventFlutter, FixVector3 velocity)
    {
        if (_flutterAction == null)
        {
            _flutterAction = new LiveUnitSkillInteract_Flutter(this);
        }
        _flutterAction.Start(eventFlutter, velocity);
    }

    public void StartRushTarget(SkillEventRushTarget eventRushTarget, LogicLiveObject target)
    {
        if(_rushTargetAction == null)
        {
            _rushTargetAction = new LiveUnitSkillInteract_RushTarget(this);
        }
        _rushTargetAction.Start(eventRushTarget, target);
    }

    public void StopRushTarget()
    {
        _rushTargetAction?.Stop();
    }
}
