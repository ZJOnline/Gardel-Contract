using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.LogicObject.LiveObjectCtrl.Skill;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using System.Collections.Generic;

public static class SkillHitNodeConditionCheckUtil
{
    private static Dictionary<SKILL_HITNODE_CONDITION_TYPE, ISkillHitConChecker> _checkerDic = new Dictionary<SKILL_HITNODE_CONDITION_TYPE, ISkillHitConChecker>();

    private static ISkillHitConChecker GetChecker(SKILL_HITNODE_CONDITION_TYPE type)
    {
        lock (_checkerDic)
        {
            if (!_checkerDic.TryGetValue(type, out ISkillHitConChecker checker))
            {
                switch (type)
                {
                    case SKILL_HITNODE_CONDITION_TYPE.IsSkillTarget:
                        checker = new SkillHitConChecker_IsSkillTarget();
                        break;
                    case SKILL_HITNODE_CONDITION_TYPE.TargetCamp:
                        checker = new SkillHitConChecker_TargetCamp();
                        break;
                    case SKILL_HITNODE_CONDITION_TYPE.CurHpCompare:
                        checker = new SkillHitConChecker_CurHpCompare();
                        break;
                    case SKILL_HITNODE_CONDITION_TYPE.PropertyCompare:
                        checker = new SkillHitConChecker_PropertyCompare();
                        break;
                    case SKILL_HITNODE_CONDITION_TYPE.OwnSpecialState:
                        checker = new SkillHitConChecker_OwnSpecialState();
                        break;
                    case SKILL_HITNODE_CONDITION_TYPE.OwnSkill:
                        checker = new SkillHitConChecker_OwnSkill();
                        break;
                    case SKILL_HITNODE_CONDITION_TYPE.OwnBuff:
                        checker = new SkillHitConChecker_OwnBuff();
                        break;
                    case SKILL_HITNODE_CONDITION_TYPE.Behind:
                        checker = new SkillHitConChecker_Behind();
                        break;
                }
                _checkerDic[type] = checker;
            }
            return checker;
        }
    }

    public static bool Check(LogicSkill logicSkill, LogicLiveObject attacker, LogicLiveObject defender, List<SkillHitNodeConditionBase> conditionList)
    {
        for (var i = 0; i < conditionList.Count; i++)
        {
            var condition = conditionList[i];
            var checker = GetChecker(condition.type);
            if (!checker.Check(logicSkill, attacker, defender, condition))
            {
                return false;
            }
        }
        return true;
    }
}
