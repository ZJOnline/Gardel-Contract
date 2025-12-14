using Excel;

public class BuffTriggerTime_TryAttachControlBuffBefore : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.Owner.EventCtrl.Regist<BuffConfig>(LogicEventCtrl.LogicEventId.AttachBuffPre_BeforeCheck, OnTryAttachBuffBefore);
    }

    protected override void OnDispose()
    {
        _buffBase.Owner.EventCtrl.UnRegist<BuffConfig>(LogicEventCtrl.LogicEventId.AttachBuffPre_BeforeCheck, OnTryAttachBuffBefore);
    }

    private void OnTryAttachBuffBefore(BuffConfig buffConfig)
    {
        if (buffConfig.iscontrol == 1)
        {
            Trigger();
        }
    }
}
