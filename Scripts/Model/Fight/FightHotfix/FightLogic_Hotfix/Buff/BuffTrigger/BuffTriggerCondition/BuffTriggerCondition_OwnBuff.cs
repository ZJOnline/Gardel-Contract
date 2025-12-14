using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;

public class BuffTriggerCondition_OwnBuff : BuffTriggerCondition_Base
{
    private int _targetType;
    private List<int> _buffList = new List<int>();
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        for (var i = 2; i < _args.Count; i++)
        {
            _buffList.Add((int)_args[i]);
        }
    }

    protected override void OnDispose()
    {
        _buffList.Clear();
    }

    public override bool OnCheck()
    {
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return false;
        foreach (var buffId in _buffList)
        {
            if (target.HasBuff(buffId))
            {
                return true;
            }
        }
        return false;
    }
}
