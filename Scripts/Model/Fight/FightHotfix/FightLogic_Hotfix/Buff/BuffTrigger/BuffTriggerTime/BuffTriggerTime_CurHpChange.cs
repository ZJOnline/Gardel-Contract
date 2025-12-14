public class BuffTriggerTime_CurHpChange : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist(LogicEventCtrl.LogicEventId.ChangeCurHp, OnChangeCurHp);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist(LogicEventCtrl.LogicEventId.ChangeCurHp, OnChangeCurHp);
    }

    private void OnChangeCurHp()
    {
        Trigger();
    }
}
