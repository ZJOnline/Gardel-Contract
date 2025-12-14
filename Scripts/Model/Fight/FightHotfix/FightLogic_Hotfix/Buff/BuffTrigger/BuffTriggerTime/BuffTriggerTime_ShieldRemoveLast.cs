public class BuffTriggerTime_ShieldRemoveLast : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist(LogicEventCtrl.LogicEventId.ShieldRemoveLast, OnRemoveLastShield);
    }
    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.Regist(LogicEventCtrl.LogicEventId.ShieldRemoveLast, OnRemoveLastShield);
    }

    private void OnRemoveLastShield()
    {
        Trigger();
    }
}
