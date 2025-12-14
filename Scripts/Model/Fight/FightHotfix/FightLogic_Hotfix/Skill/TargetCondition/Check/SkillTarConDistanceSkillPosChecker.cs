using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTarConDistanceSkillPosChecker : ISkillTarConChecker
{
    public bool Check(LogicLiveObject attacker, LogicLiveObject target, SkillTargetConditionBase condition)
    {
        SkillTargetCondition_DistanceSkillPos conditionDistance = condition as SkillTargetCondition_DistanceSkillPos;
        Fix64 targetValue = FixVector3.SqrDistance(attacker.CurSkillCastPos, target.LogicPos);
        Fix64 compareDistance = (Fix64)conditionDistance.distance;
        return FightFormula.CompareByOp(targetValue, compareDistance * compareDistance, conditionDistance.compareOp);
    }
}
