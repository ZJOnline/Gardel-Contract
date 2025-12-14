public class BuffTriggerFunc_RemoveCurBuff : BuffTriggerFunc_Base
{
    protected override void OnInit()
    {
    }

    protected override void OnDispose()
    {
    }

    protected override void OnDo()
    {
        _buffBase.Finish = true;
    }
}
