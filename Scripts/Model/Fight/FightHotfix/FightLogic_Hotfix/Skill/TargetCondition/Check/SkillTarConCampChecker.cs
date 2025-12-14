using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;

public class SkillTarConCampChecker : ISkillTarConChecker
{
    public bool Check(LogicLiveObject attacker, LogicLiveObject target, SkillTargetConditionBase condition)
    {
        SkillTargetCondition_Camp conditionCamp = condition as SkillTargetCondition_Camp;
        TARGET_CAMP_TYPE targetCampType;
        if(attacker.HasSpecialState(FightSpecialStateEnum.Enchantment))
        {
            targetCampType = LogicObjectUtil.GetReverseTargetCamp(conditionCamp.camp);
        }
        else
        {
            targetCampType = conditionCamp.camp;
        }
        bool isTargetCamp = LogicObjectUtil.IsTargetCamp(targetCampType, attacker.Gid, attacker.Camp, target.Gid, target.Camp);
        return isTargetCamp;
    }
}
