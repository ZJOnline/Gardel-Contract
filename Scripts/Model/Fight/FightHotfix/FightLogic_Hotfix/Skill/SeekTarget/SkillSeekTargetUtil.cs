using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;

public static class SkillSeekTargetUtil
{
    internal static LogicLiveObject SeekSkillTarget(LogicLiveObject attacker, List<LogicLiveObject> defenderList, SkillSeekTargetInfo seekInfo)
    {
        List<LogicLiveObject> list = SeekSkillTargets(attacker, defenderList, seekInfo);
        if (list == null || list.Count <= 0)
        {
            return null;
        }
        return list[0];
    }

    internal static List<LogicLiveObject> SeekSkillTargets(LogicLiveObject attacker, List<LogicLiveObject> defenderList, SkillSeekTargetInfo seekInfo, int count)
    {
        List<LogicLiveObject> list = SeekSkillTargets(attacker, defenderList, seekInfo);
        if (count <= 0 || list == null || list.Count <= count)
        {
            return list;
        }
        else
        {
            return list.GetRange(0, count);
        }
    }

    internal static List<LogicLiveObject> SeekSkillTargets(LogicLiveObject attacker, List<LogicLiveObject> defenderList, SkillSeekTargetInfo seekInfo)
    {
        if (defenderList == null || defenderList.Count <= 0)
        {
            return null;
        }
        List<LogicLiveObject> filtList = SkillTargetConditionCheckUtil.Filt(attacker, defenderList, seekInfo.targetConditions);
        if (filtList == null || filtList.Count == 0)
        {
            return null;
        }
        else if (filtList.Count == 1)
        {
            return filtList;
        }
        else
        {
            return SkillTargetPrioritySortUtil.Sort(attacker, filtList, seekInfo.targetPriorities, seekInfo.IsRandomPriority());
        }
    }
}
