public class BuffTriggerCondition_Times : BuffTriggerCondition_Base
{
    private int _totalTimes;
    protected override void OnInit()
    {
        _totalTimes = (int)_args[1];
    }

    protected override void OnDispose()
    {
    }
    public override bool OnCheck()
    {
        return _buffTrigger.CurDoFuncTimes < _totalTimes;
    }

}
