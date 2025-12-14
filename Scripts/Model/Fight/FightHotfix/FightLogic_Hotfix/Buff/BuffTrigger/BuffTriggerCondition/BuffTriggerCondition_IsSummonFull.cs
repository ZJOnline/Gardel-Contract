public class BuffTriggerCondition_IsSummonFull : BuffTriggerCondition_Base
{
    private int _targetType;
    private int _summonCfgId;
    private bool _isNeedMax;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _summonCfgId = (int)_args[2];
        _isNeedMax = (int)_args[3] == 1;
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        var target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return false;
        return _isNeedMax == target.IsSummonMaxNum(_summonCfgId);
    }
}
