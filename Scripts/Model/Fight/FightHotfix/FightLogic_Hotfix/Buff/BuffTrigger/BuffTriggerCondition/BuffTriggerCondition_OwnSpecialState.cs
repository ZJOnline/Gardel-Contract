using FightLogic_Hotfix.Scripts.LogicObject;

public class BuffTriggerCondition_OwnSpecialState : BuffTriggerCondition_Base
{
    private int _targetType;
    private bool _isOwn;
    private int _fightSpecialState;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _isOwn = (int)_args[2] == 1;
        _fightSpecialState = (int)_args[3];
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return false;
        if (_isOwn)
        {
            return target.HasSpecialState(_fightSpecialState);
        }
        else
        {
            return !target.HasSpecialState(_fightSpecialState);
        }
    }
}
