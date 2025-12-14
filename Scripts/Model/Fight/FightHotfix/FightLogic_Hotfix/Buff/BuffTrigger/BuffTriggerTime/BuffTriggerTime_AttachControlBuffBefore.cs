using Excel;

public class BuffTriggerTime_AttachControlBuffBefore : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist<BuffConfig>(LogicEventCtrl.LogicEventId.AttachBuffPre_AfterCheck, OnAttachBuffBefore);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist<BuffConfig>(LogicEventCtrl.LogicEventId.AttachBuffPre_AfterCheck, OnAttachBuffBefore);
    }

    private void OnAttachBuffBefore(BuffConfig buffConfig)
    {
        if (buffConfig.iscontrol == 1)
        {
            Trigger();
        }
    }
}
