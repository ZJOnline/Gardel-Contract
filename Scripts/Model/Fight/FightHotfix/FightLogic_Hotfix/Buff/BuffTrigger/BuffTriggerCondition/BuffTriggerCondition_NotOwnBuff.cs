using FightLogic_Hotfix.Scripts.LogicObject;

public class BuffTriggerCondition_NotOwnBuff : BuffTriggerCondition_Base
{
    private int _targetType;
    private int _buffId;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _buffId = (int)_args[2];
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return false;
        return !target.HasBuff(_buffId);
    }
}
