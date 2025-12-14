public class BuffTriggerTime_ShieldRemovePost : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist(LogicEventCtrl.LogicEventId.ShieldRemovePost, OnRemoveShieldPost);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist(LogicEventCtrl.LogicEventId.ShieldRemovePost, OnRemoveShieldPost);
    }

    private void OnRemoveShieldPost()
    {
        Trigger();
    }
}
