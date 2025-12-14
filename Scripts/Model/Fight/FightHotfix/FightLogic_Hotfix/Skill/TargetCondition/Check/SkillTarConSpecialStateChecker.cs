using FightLogic_Hotfix.Scripts.LogicObject;

public class SkillTarConSpecialStateChecker : ISkillTarConChecker
{
    public bool Check(LogicLiveObject attacker, LogicLiveObject target, SkillTargetConditionBase condition)
    {
        SkillTargetCondition_SpecialState conditionState = condition as SkillTargetCondition_SpecialState;
        if (conditionState.stateList == null || conditionState.stateList.Count == 0)
            return true;
        for (var i = 0; i < conditionState.stateList.Count; i++)
        {
            if (attacker.HasSpecialState(conditionState.stateList[i]))
            {
                return true;
            }
        }
        return false;
    }
}
