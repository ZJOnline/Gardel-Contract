using FightLogic_Hotfix.Scripts.LogicObject;

public interface ISkillTarConChecker
{
    bool Check(LogicLiveObject attacker, LogicLiveObject target, SkillTargetConditionBase condition);
}
