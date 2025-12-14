using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;

public interface ISkillHitConChecker
{
    bool Check(LogicSkill logicSkill, LogicLiveObject attacker, LogicLiveObject target, SkillHitNodeConditionBase condition);
}
