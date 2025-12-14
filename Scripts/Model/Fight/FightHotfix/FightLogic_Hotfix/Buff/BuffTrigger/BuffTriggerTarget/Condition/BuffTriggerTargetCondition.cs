using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;

public static class BuffTriggerTargetCondition
{
    public static List<LogicLiveObject> FiltByCondition(BuffTrigger buffTrigger, List<LogicLiveObject> list, List<List<int>> conditoinList)
    {
        if (conditoinList.Count > 0)
        {
            List<BuffTriggerTargetCondition_Base> targetConditionList = BuffTriggerManager.Instance.ObtainTargetConditionList(conditoinList, buffTrigger);
            LogicLiveObject target;
            for (var i = list.Count - 1; i >= 0; i--)
            {
                target = list[i];
                if (target.LogicObjectType == LogicObjectType.Basement || !CheckByConditions(list[i], targetConditionList))
                {
                    list.RemoveAt(i);
                    continue;
                }
            }
            BuffTriggerManager.Instance.FreeTargetConditionList(targetConditionList);
        }
        return list;
    }

    private static bool CheckByConditions(LogicLiveObject liveObject, List<BuffTriggerTargetCondition_Base> targetConditionList)
    {
        for (var i = 0; i < targetConditionList.Count; i++)
        {
            if (!targetConditionList[i].Check(liveObject))
            {
                return false;
            }
        }
        return true;
    }
}

public abstract class BuffTriggerTargetCondition_Base
{
    private int _type;
    protected List<int> _args;
    protected BuffTrigger _buffTrigger;

    public void Init(List<int> args, BuffTrigger buffTrigger)
    {
        _type = args[0];
        _args = args;
        _buffTrigger = buffTrigger;
        OnInit();
    }

    public void Dispose()
    {
        _args = null;
        _buffTrigger = null;
    }

    protected abstract void OnInit();
    public abstract bool Check(LogicLiveObject liveObject);

    public int ConditionType => _type;
}