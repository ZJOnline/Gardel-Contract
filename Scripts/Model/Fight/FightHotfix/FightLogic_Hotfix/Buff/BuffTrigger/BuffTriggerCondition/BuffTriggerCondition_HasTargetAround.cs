using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffTriggerCondition_HasTargetAround : BuffTriggerCondition_Base
{
    private bool _isHas;
    private Fix64 _checkRange;
    private int _targetType1;
    private int _targetType2;

    protected override void OnInit()
    {
        _isHas = (int)_args[1] == 1;
        _checkRange = (Fix64)_args[2];
        _targetType1 = (int)_args[3];
        _targetType2 = (int)_args[4];
    }

    protected override void OnDispose()
    {
    }

    public override bool OnCheck()
    {
        var target1 = _buffTrigger.GetLiveObjectByType(_targetType1);
        if (target1 == null)
            return false;
        var list = _buffBase.Owner.BattleLogic.LogicObjectManager.GetLiveListInCircle(target1.LogicPos, _checkRange, target1.Gid, target1.Camp, TARGET_CAMP_TYPE.All, true);
        bool hasTargetAround = _buffTrigger.HasLiveObjectByType(_targetType2, list);
        return _isHas == hasTargetAround;
    }
}
