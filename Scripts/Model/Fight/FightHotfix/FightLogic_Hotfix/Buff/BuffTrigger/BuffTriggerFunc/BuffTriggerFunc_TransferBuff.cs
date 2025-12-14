using FightLogic_Hotfix.Scripts.LogicObject;

public class BuffTriggerFunc_TransferBuff : BuffTriggerFunc_Base
{
    private int _targetType;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
    }
    protected override void OnDispose()
    {
    }

    protected override void OnDo()
    {
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return;
        BuffProcessor.AttachBuff(target, _buffBase.BuffConfigId, _buffBase.Attacker, _buffBase.RealStackCount);
    }

}
