using FightLogic_Hotfix.Scripts.LogicObject;

public class BuffTriggerTime_BeCritDamagedAfter : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist<LogicLiveObject>(LogicEventCtrl.LogicEventId.BeCritDamagedPost, OnBeCritDamagedAfter);
    }
    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist<LogicLiveObject>(LogicEventCtrl.LogicEventId.BeCritDamagedPost, OnBeCritDamagedAfter);
    }

    private void OnBeCritDamagedAfter(LogicLiveObject attacker)
    {
        _context.attacker = attacker;
        Trigger();
    }
}
