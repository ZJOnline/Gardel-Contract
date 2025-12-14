using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;

public class SkillHitConChecker_OwnSkill : ISkillHitConChecker
{
    public bool Check(LogicSkill logicSkill, LogicLiveObject attacker, LogicLiveObject target, SkillHitNodeConditionBase condition)
    {
        SkillHitNodeCondition_OwnSkill conditionOwnSkill = condition as SkillHitNodeCondition_OwnSkill;
        LogicLiveObject liveObject = conditionOwnSkill.side == SkillSideEnum.Defender ? target : attacker;
        return liveObject.HasSkill(conditionOwnSkill.skillId);
    }

}
