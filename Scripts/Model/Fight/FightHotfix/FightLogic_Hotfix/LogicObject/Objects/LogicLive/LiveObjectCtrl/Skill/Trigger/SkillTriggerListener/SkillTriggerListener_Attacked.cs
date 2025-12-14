using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using static LogicEventCtrl;

public class SkillTriggerListener_Attacked : SkillTriggerListenerBase
{
    private LogicLiveObject _attacker;
    protected override void OnInit()
    {
        _trigger.Owner.EventCtrl.RegistReturnEvent(ReturnEventId.BeSkillDamagedPre, OnAttacked);
    }

    protected override void OnDispose()
    {
        _trigger.Owner.EventCtrl.UnRegistReturnEvent(ReturnEventId.BeSkillDamagedPre, OnAttacked);
        _attacker = null;
    }

    public override LogicLiveObject GetSkillEffectTarget()
    {
        return _attacker;
    }

    private Fix64 OnAttacked(LogicLiveObject attacker, Fix64 damage)
    {
        _attacker = attacker;
        OnTrigger();
        return damage;
    }
}
