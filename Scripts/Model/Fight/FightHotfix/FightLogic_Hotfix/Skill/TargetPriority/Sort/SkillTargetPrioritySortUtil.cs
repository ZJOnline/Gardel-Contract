using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;

public static class SkillTargetPrioritySortUtil
{
    private static SkillTargetPriorityWeightBase[] _weightArr = new SkillTargetPriorityWeightBase[Enum.GetValues(typeof(SKILL_TARGET_PRIORITY_TYPE)).Length];

    private static SkillTargetPriorityWeightBase GetWightBase(SKILL_TARGET_PRIORITY_TYPE priorityType)
    {
        lock (_weightArr)
        {
            int index = (int)priorityType + 1;
            SkillTargetPriorityWeightBase weightBase = _weightArr[index];
            if (weightBase == null)
            {
                switch (priorityType)
                {
                    case SKILL_TARGET_PRIORITY_TYPE.Random:
                        weightBase = new SkillTargetPriorityWeightRandom();
                        break;
                    case SKILL_TARGET_PRIORITY_TYPE.CurHp:
                        weightBase = new SkillTargetPriorityWeightCurHp();
                        break;
                    case SKILL_TARGET_PRIORITY_TYPE.Distance:
                        weightBase = new SkillTargetPriorityWeightDistance();
                        break;
                    case SKILL_TARGET_PRIORITY_TYPE.Property:
                        weightBase = new SkillTargetPriorityWeightProperty();
                        break;
                    case SKILL_TARGET_PRIORITY_TYPE.PetType:
                        weightBase = new SkillTargetPriorityWeightPetType();
                        break;
                    case SKILL_TARGET_PRIORITY_TYPE.CurHpRate:
                        weightBase = new SkillTargetPriorityWeightCurHpRate();
                        break;
                    case SKILL_TARGET_PRIORITY_TYPE.DistanceSkillPos:
                        weightBase = new SkillTargetPriorityWeightDistanceSkillPos();
                        break;
                    case SKILL_TARGET_PRIORITY_TYPE.Concentrated:
                        weightBase = new SkillTargetPriorityWeightConcentrated();
                        break;
                    case SKILL_TARGET_PRIORITY_TYPE.SpecialState:
                        weightBase = new SkillTargetPriorityWeightSpecialState();
                        break;
                    case SKILL_TARGET_PRIORITY_TYPE.Front:
                        weightBase = new SkillTargetPriorityWeightFront();
                        break;
                }
                _weightArr[index] = weightBase;
            }
            return weightBase;
        }
    }

    public static List<LogicLiveObject> Sort(LogicLiveObject attacker, List<LogicLiveObject> targetList, List<SkillTargetPriorityBase> priorityList, bool isRandom)
    {
        if (attacker == null)
            return targetList;
        if (priorityList == null || priorityList.Count == 0)
        {
            //targetList.Sort(SortByLogicObjectType);
            return targetList;
        }
        else
        {
            SkillTargetPriorityWeightBase weightBase;
            SkillTargetPriorityBase priority;
            if (isRandom)
            {
                List<LogicLiveObject> newList = new List<LogicLiveObject>();
                for (var i = 0; i < targetList.Count; i++)
                {
                    newList.Insert(attacker.BattleLogic.Random.Next(newList.Count + 1), targetList[i]);
                }
                return newList;
            }
            else
            {
                targetList.Sort((a, b) =>
                {
                    //if (a.LogicObjectType != LogicObjectType.Basement && b.LogicObjectType == LogicObjectType.Basement)
                    //{
                    //    return -1;
                    //}
                    //else if (a.LogicObjectType == LogicObjectType.Basement && b.LogicObjectType != LogicObjectType.Basement)
                    //{
                    //    return 1;
                    //}

                    for (var i = priorityList.Count - 1; i >= 0; i--)
                    {
                        priority = priorityList[i];
                        weightBase = GetWightBase(priority.priorityType);
                        Fix64 weightA = GetWeight(weightBase, attacker, a, priority);
                        Fix64 weightB = GetWeight(weightBase, attacker, b, priority);
                        if (weightA < weightB)
                        {
                            return -1;
                        }
                        else if (weightA > weightB)
                        {
                            return 1;
                        }
                    }
                    return a.Gid.CompareTo(b.Gid);
                });
            }
        }
        return targetList;
    }

    private static int SortByLogicObjectType(LogicLiveObject a, LogicLiveObject b)
    {
        if (a.LogicObjectType != LogicObjectType.Basement && b.LogicObjectType == LogicObjectType.Basement)
            return -1;
        else if (a.LogicObjectType == LogicObjectType.Basement && b.LogicObjectType != LogicObjectType.Basement)
            return 1;
        else
            return a.Gid.CompareTo(b.Gid);
    }

    /// <summary>
    /// 按从小到大排序
    /// </summary>
    /// <param name="weightBase"></param>
    /// <param name="attacker"></param>
    /// <param name="target"></param>
    /// <param name="priority"></param>
    /// <returns></returns>
    private static Fix64 GetWeight(SkillTargetPriorityWeightBase weightBase, LogicLiveObject attacker, LogicLiveObject target, SkillTargetPriorityBase priority)
    {
        return weightBase.GetWeight(attacker, target, priority);
    }
}
