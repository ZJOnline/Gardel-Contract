using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;

public static class BuffTriggerTargetPriority
{
    enum TargetPriorityType
    {
        Random = 1,
        Weak = 2,
    }

    public static List<LogicLiveObject> SortByPriority(BuffTrigger buffTrigger, List<LogicLiveObject> list, List<int> priorityList)
    {
        for (var i = 0; i < priorityList.Count; i++)
        {
            list = SortByPriority(buffTrigger, list, priorityList[i]);
        }
        return list;
    }

    private static List<LogicLiveObject> SortByPriority(BuffTrigger buffTrigger, List<LogicLiveObject> list, int priorityType)
    {
        if (list.Count > 1)
        {
            switch ((TargetPriorityType)priorityType)
            {
                case TargetPriorityType.Random:
                    list = SortRandom(buffTrigger, list);
                    break;
                case TargetPriorityType.Weak:
                    list.Sort(SortWeak);
                    break;
            }
        }
        return list;
    }

    private static List<LogicLiveObject> SortRandom(BuffTrigger buffTrigger, List<LogicLiveObject> list)
    {
        List<LogicLiveObject> newList = new List<LogicLiveObject>();
        for (var i = 0; i < list.Count; i++)
        {
            newList.Insert(buffTrigger.Buff.Owner.BattleLogic.Random.Next(newList.Count + 1), list[i]);
        }
        return newList;
    }

    private static int SortWeak(LogicLiveObject a, LogicLiveObject b)
    {
        var hpRateA = a.CurHpRate;
        var hpRateB = b.CurHpRate;
        if (hpRateA < hpRateB)
        {
            return -1;
        }
        else if (hpRateA > hpRateB)
        {
            return 1;
        }
        return a.Gid.CompareTo(b.Gid);
    }
}
