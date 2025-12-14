public class BuffTriggerTime_BuffRemoveBefore : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.OnRemoveBefore += OnRemoveBuffBefore;
    }

    protected override void OnDispose()
    {
        _buffBase.OnRemoveBefore -= OnRemoveBuffBefore;
    }

    private void OnRemoveBuffBefore()
    {
        Trigger();
    }
}
