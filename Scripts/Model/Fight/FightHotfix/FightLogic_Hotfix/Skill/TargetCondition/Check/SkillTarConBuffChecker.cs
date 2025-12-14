using FightLogic_Hotfix.Scripts.LogicObject;

public class SkillTarConBuffChecker : ISkillTarConChecker
{
    public bool Check(LogicLiveObject attacker, LogicLiveObject target, SkillTargetConditionBase condition)
    {
        SkillTargetCondition_Buff conditionBuff = condition as SkillTargetCondition_Buff;
        if (conditionBuff.buffList == null || conditionBuff.buffList.Count == 0)
            return true;
        for (var i = 0; i < conditionBuff.buffList.Count; i++)
        {
            if (target.HasBuff(conditionBuff.buffList[i]))
            {
                return true;
            }
        }
        return false;
    }
}
