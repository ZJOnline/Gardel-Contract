using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class SkillTarConDistanceChecker : ISkillTarConChecker
{
    public bool Check(LogicLiveObject attacker, LogicLiveObject target, SkillTargetConditionBase condition)
    {
        SkillTargetCondition_Distance conditionDistance = condition as SkillTargetCondition_Distance;
        Fix64 targetValue = FixVector3.SqrDistance(attacker.LogicPos, target.LogicPos);
        Fix64 compareDistance = (Fix64)conditionDistance.distance;
        return FightFormula.CompareByOp(targetValue, compareDistance * compareDistance, conditionDistance.compareOp);
    }
}
