/// <summary>
/// buff满层时触发
/// </summary>
public class BuffTriggerTime_BuffMaxStack : BuffTriggerTime_Base
{
    protected override void OnInit()
    {
        _buffBase.OnActiveAction += OnStackBuff;
    }

    protected override void OnDispose()
    {
        _buffBase.OnActiveAction -= OnStackBuff;
    }

    private void OnStackBuff()
    {
        if(_buffBase.IsMaxStack)
        {
            Trigger();
        }
    }
}
