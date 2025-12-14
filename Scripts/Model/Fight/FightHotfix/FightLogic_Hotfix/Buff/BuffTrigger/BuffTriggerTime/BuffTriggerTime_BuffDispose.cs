public class BuffTriggerTime_BuffDispose : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.OnDisposeAction += OnBuffDispose;
    }

    protected override void OnDispose()
    {
        _buffBase.OnDisposeAction -= OnBuffDispose;
    }

    private void OnBuffDispose()
    {
        Trigger();
    }
}
