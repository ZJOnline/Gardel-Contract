public class BuffTriggerTime_RebornFromFakeDie : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist(LogicEventCtrl.LogicEventId.RebornFromFakeDie, Trigger);
    }
    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist(LogicEventCtrl.LogicEventId.RebornFromFakeDie, Trigger);
    }
}
