using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;

public class SkillHitConChecker_IsSkillTarget : ISkillHitConChecker
{
    public bool Check(LogicSkill logicSkill, LogicLiveObject attacker, LogicLiveObject target, SkillHitNodeConditionBase condition)
    {
        return logicSkill.CurTarget == target;
    }
}
