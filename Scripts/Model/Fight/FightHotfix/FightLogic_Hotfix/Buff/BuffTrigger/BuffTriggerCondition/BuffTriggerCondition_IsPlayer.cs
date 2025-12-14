using FightLogic_Hotfix.Scripts.LogicObject;

public class BuffTriggerCondition_IsPlayer : BuffTriggerCondition_Base
{
    private int _targetType;
    private bool _isPlayer;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _isPlayer = _args[2] != 0;
    }
    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        LogicLiveObject liveObject = _buffTrigger.GetLiveObjectByType(_targetType);
        if (liveObject == null)
            return false;
        if (_isPlayer)
        {
            return liveObject.LogicObjectType == LogicObjectType.Player;
        }
        else
        {
            return liveObject.LogicObjectType != LogicObjectType.Player;
        }
    }
}
