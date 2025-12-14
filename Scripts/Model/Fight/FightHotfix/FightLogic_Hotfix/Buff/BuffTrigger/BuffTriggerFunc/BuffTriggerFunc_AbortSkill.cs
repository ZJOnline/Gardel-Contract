using FightLogic_Hotfix.Scripts.LogicObject;

public class BuffTriggerFunc_AbortSkill : BuffTriggerFunc_Base
{
    private int _targetType;
    private int _skillId;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _skillId = (int)_args[2];
    }
    protected override void OnDispose()
    {
    }

    protected override void OnDo()
    {
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        target?.AbortSkill(_skillId);
    }
}
