public class BuffTriggerTime_ShieldAddPre : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist(LogicEventCtrl.LogicEventId.ShieldAddPre, OnAddShieldPre);
    }
    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist(LogicEventCtrl.LogicEventId.ShieldAddPre, OnAddShieldPre);
    }

    private void OnAddShieldPre()
    {
        Trigger();
    }
}
