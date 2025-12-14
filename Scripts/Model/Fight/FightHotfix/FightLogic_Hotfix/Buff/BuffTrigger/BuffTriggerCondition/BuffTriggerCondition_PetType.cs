using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;

public class BuffTriggerCondition_PetType : BuffTriggerCondition_Base
{
    private int _targetType;
    private bool _isYes;
    private List<int> _petTypeList;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _isYes = (int)_args[2] == 1;
        _petTypeList = new List<int>();
        for (var i = 3; i < _args.Count; i++)
        {
            _petTypeList.Add((int)_args[i]);
        }
    }

    protected override void OnDispose()
    {
        _petTypeList.Clear();
    }

    public override bool OnCheck()
    {
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (_isYes)
        {
            return _petTypeList.Contains((int)target.Race);
        }
        else
        {
            return !_petTypeList.Contains((int)target.Race);
        }
    }
}
