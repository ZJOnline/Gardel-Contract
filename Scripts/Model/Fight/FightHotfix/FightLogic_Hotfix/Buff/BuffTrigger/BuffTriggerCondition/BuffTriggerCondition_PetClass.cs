using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;

public class BuffTriggerCondition_PetClass : BuffTriggerCondition_Base
{
    private int _targetType;
    private bool _isYes;
    private List<int> _petClassList;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _isYes = (int)_args[2] == 1;
        _petClassList = new List<int>();
        for (var i = 3; i < _args.Count; i++)
        {
            _petClassList.Add((int)_args[i]);
        }
    }

    protected override void OnDispose()
    {
        _petClassList.Clear();
    }

    public override bool OnCheck()
    {
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target is LogicPet logicPet)
        {
            if (_isYes)
            {

                return _petClassList.Contains((int)logicPet.PetClass);
            }
            else
            {
                return !_petClassList.Contains((int)logicPet.PetClass);
            }
        }
        return false;
    }
}
