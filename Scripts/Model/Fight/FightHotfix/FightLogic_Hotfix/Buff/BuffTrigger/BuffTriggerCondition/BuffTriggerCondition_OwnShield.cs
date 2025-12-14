using FightLogic_Hotfix.Scripts.LogicObject;

public class BuffTriggerCondition_OwnShield : BuffTriggerCondition_Base
{
    private int _targetType;
    private bool _isOwn;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _isOwn = (int)_args[2] == 1;
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return false;
        bool hasShield = target.HasShield();
        if (_isOwn)
        {
            return target.HasShield();
        }
        else
        {
            return !target.HasShield();
        }
    }
}
