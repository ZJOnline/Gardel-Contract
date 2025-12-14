using FightLogic_Hotfix.Scripts.LogicObject;

public class BuffTriggerCondition_BattleIndex : BuffTriggerCondition_Base
{
    private int _targetType;
    private int _battleIndex;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _battleIndex = (int)_args[2];
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        LogicPet logicPet = _buffTrigger.GetLiveObjectByType(_targetType) as LogicPet;
        if(logicPet != null && logicPet.PetData.onBattleIndex == _battleIndex)
        {
            return true;
        }
        return false;
    }
}
