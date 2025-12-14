using FightLogic_Hotfix.Scripts.LogicObject;

public class BuffTriggerCondition_IsBuffReleaser : BuffTriggerCondition_Base
{
    private int _targetType;
    private bool _isBuffReleaser;

    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _isBuffReleaser = (int)_args[2] == 1;
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return false;
        if (_isBuffReleaser)
        {
            return target == _buffBase.Attacker;
        }
        else
        {
            return target != _buffBase.Attacker;
        }
    }
}
