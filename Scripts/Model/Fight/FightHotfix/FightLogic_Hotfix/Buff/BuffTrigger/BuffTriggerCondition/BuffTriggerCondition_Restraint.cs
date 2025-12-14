using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill;

public class BuffTriggerCondition_Restraint : BuffTriggerCondition_Base
{
    private int _targetType1;
    private int _targetType2;
    protected override void OnInit()
    {
        _targetType1 = (int)_args[1];
        _targetType2 = (int)_args[2];
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        LogicLiveObject target1 = _buffTrigger.GetLiveObjectByType(_targetType1);
        if (target1 == null)
            return false;
        LogicLiveObject target2 = _buffTrigger.GetLiveObjectByType(_targetType2);
        if (target2 == null)
            return false;
        return PetConfigUtil.IsRestraint(target1.Race, target2.Race);
    }
}
