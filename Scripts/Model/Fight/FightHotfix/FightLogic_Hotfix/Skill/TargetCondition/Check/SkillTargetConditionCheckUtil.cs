using ETModel;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using System;
using System.Collections.Generic;

public static class SkillTargetConditionCheckUtil
{
    private static ISkillTarConChecker[] _checkerArr = new ISkillTarConChecker[Enum.GetValues(typeof(SKILL_TARGET_CONDITION_TYPE)).Length];
    private static ISkillTarConChecker GetChecker(SKILL_TARGET_CONDITION_TYPE type)
    {
        lock (_checkerArr)
        {
            int index = (int)type;
            ISkillTarConChecker checker = _checkerArr[index];
            if(checker == null)
            {
                switch (type)
                {
                    case SKILL_TARGET_CONDITION_TYPE.Camp:
                        checker = new SkillTarConCampChecker();
                        break;
                    case SKILL_TARGET_CONDITION_TYPE.CurHp:
                        checker = new SkillTarConCurHpChecker();
                        break;
                    case SKILL_TARGET_CONDITION_TYPE.Property:
                        checker = new SkillTarConPropertyChecker();
                        break;
                    case SKILL_TARGET_CONDITION_TYPE.SpecialState:
                        checker = new SkillTarConSpecialStateChecker();
                        break;
                    case SKILL_TARGET_CONDITION_TYPE.Buff:
                        checker = new SkillTarConBuffChecker();
                        break;
                    case SKILL_TARGET_CONDITION_TYPE.HasBuffByBenefitType:
                        checker = new SkillTarConHasBuffByBenefitTypeChecker();
                        break;
                    case SKILL_TARGET_CONDITION_TYPE.HasBuffByControlType:
                        checker = new SkillTarConHasBuffByControlTypeChecker();
                        break;
                    case SKILL_TARGET_CONDITION_TYPE.Boss:
                        checker = new SkillTarConBossChecker();
                        break;
                    case SKILL_TARGET_CONDITION_TYPE.Distance:
                        checker = new SkillTarConDistanceChecker();
                        break;
                    case SKILL_TARGET_CONDITION_TYPE.DistanceSkillPos:
                        checker = new SkillTarConDistanceSkillPosChecker();
                        break;
                    default:
                        Log.Error("配置了无法识别的技能目标条件类型：" + type);
                        break;
                }

                _checkerArr[index] = checker;
            }
            return checker;
        }

    }

    public static bool Check(LogicLiveObject attacker, LogicLiveObject defender, List<SkillTargetConditionBase> conditionList)
    {
        if (!CheckDuel(attacker, defender))
            return false;
        for (var i = 0; i < conditionList.Count; i++)
        {
            var condition = conditionList[i];
            var checker = GetChecker(condition.type);
            if (!checker.Check(attacker, defender, condition))
            {
                return false;
            }
        }
        return true;
    }

    public static List<LogicLiveObject> Filt(LogicLiveObject attacker, List<LogicLiveObject> defenderList, List<SkillTargetConditionBase> conditionList)
    {
        List<LogicLiveObject> filtList = new List<LogicLiveObject>();
        LogicLiveObject defender;
        for (int i = 0, count = defenderList.Count; i < count; i++)
        {
            defender = defenderList[i];
            if (Check(attacker, defender, conditionList))
            {
                filtList.Add(defender);
            }
        }
        return filtList;
    }

    /// <summary>
    /// 检测对决，对决时，只能互相作为攻击目标
    /// </summary>
    /// <param name="attacker"></param>
    /// <param name="defender"></param>
    /// <returns></returns>
    private static bool CheckDuel(LogicLiveObject attacker, LogicLiveObject defender)
    {
        if (attacker.DuelTarget != null && attacker.DuelTarget != defender)
        {
            return false;
        }
        if (defender.DuelTarget != null && defender.DuelTarget != attacker)
        {
            return false;
        }
        return true;
    }
}
