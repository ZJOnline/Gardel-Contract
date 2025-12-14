using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;

public class SkillHitConChecker_TargetCamp : ISkillHitConChecker
{
    public bool Check(LogicSkill logicSkill, LogicLiveObject attacker, LogicLiveObject target, SkillHitNodeConditionBase condition)
    {
        SkillHitNodeCondition_TargetCamp conditionCamp = condition as SkillHitNodeCondition_TargetCamp;
        bool isTargetCamp = LogicObjectUtil.IsTargetCamp(conditionCamp.camp, attacker.Gid, attacker.Camp, target.Gid, target.Camp);
        return isTargetCamp;
    }
}
