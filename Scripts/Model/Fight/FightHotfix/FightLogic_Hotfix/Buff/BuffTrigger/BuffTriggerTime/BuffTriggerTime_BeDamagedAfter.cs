using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerTime_BeDamagedAfter : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist<LogicLiveObject, Fix64>(LogicEventCtrl.LogicEventId.BeDamagedPost
            , OnBeDamagedAfter);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist<LogicLiveObject, Fix64>(LogicEventCtrl.LogicEventId.BeDamagedPost, OnBeDamagedAfter);
    }

    private void OnBeDamagedAfter(LogicLiveObject attacker, Fix64 damage)
    {
        _context.attacker = attacker;
        Trigger();
    }
}
