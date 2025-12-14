using FightLogic_Hotfix.Scripts.LogicObject;

public class SkillTarConBossChecker : ISkillTarConChecker
{
    public bool Check(LogicLiveObject attacker, LogicLiveObject target, SkillTargetConditionBase condition)
    {
        SkillTargetCondition_Boss conditionBoss = condition as SkillTargetCondition_Boss;
        bool isBoss = false;
        if (target is LogicPet logicPet)
        {
            isBoss = logicPet.IsBoss;
        }
        return isBoss == conditionBoss.isBoss;
    }
}
