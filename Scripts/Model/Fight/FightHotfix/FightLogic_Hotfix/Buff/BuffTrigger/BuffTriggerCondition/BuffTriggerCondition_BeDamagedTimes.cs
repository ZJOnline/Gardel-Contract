using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerCondition_BeDamagedTimes : BuffTriggerCondition_Base
{
    private int _curTimes;
    private int _needTimes;
    protected override void OnInit()
    {
        _needTimes = (int)_args[1];
        _buffBase.Owner.EventCtrl.RegistReturnEvent(LogicEventCtrl.ReturnEventId.BeSkillDamagedPre, OnAttacked);
    }
    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegistReturnEvent(LogicEventCtrl.ReturnEventId.BeSkillDamagedPre, OnAttacked);
    }

    public override void Reset()
    {
        base.Reset();
        _curTimes = 0;
    }

    public override bool OnCheck()
    {
        return _curTimes >= _needTimes;
    }

    private Fix64 OnAttacked(LogicLiveObject attacker, Fix64 damage)
    {
        _curTimes++;
        return damage;
    }
}
