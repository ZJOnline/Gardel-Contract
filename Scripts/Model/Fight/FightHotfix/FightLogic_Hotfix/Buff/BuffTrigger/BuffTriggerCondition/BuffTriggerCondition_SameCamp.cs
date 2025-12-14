using FightLogic_Hotfix.Scripts.LogicObject;

public class BuffTriggerCondition_SameCamp : BuffTriggerCondition_Base
{
    private int _targetTypeA;
    private int _targetTypeB;
    private bool _isSameCamp;
    protected override void OnInit()
    {
        _targetTypeA = (int)_args[1];
        _targetTypeB = (int)_args[2];
        _isSameCamp = _args[3] != 0;
    }
    protected override void OnDispose()
    {
    }
    public override bool OnCheck()
    {
        LogicLiveObject liveObjectA = _buffTrigger.GetLiveObjectByType(_targetTypeA);
        if (liveObjectA == null)
            return false;
        LogicLiveObject liveObjectB = _buffTrigger.GetLiveObjectByType(_targetTypeB);
        if (liveObjectB == null)
            return false;
        if(_isSameCamp)
        {
            return liveObjectA.Camp == liveObjectB.Camp;
        }
        else
        {
            return liveObjectA.Camp != liveObjectB.Camp;
        }
    }
}
