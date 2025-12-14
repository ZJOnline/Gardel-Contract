public class BuffTriggerTime_ShieldAddFirst : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist(LogicEventCtrl.LogicEventId.ShieldAddFirst, OnAddFirstShield);
    }
    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist(LogicEventCtrl.LogicEventId.ShieldAddFirst, OnAddFirstShield);
    }

    private void OnAddFirstShield()
    {
        Trigger();
    }
}
