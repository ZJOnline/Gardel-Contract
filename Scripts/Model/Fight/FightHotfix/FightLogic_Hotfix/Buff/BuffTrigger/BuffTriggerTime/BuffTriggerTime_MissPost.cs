public class BuffTriggerTime_MissPost : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist(LogicEventCtrl.LogicEventId.MissPost, OnMissPost);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.Regist(LogicEventCtrl.LogicEventId.MissPost, OnMissPost);
    }

    private void OnMissPost()
    {
        Trigger();
    }
}
