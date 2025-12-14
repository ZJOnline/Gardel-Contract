using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections.Generic;

public class BuffTriggerCondition_OwnBuffKind : BuffTriggerCondition_Base
{
    private int _targetType;
    private bool _isOwn;
    private int _buffKind;
    protected override void OnInit()
    {
        _targetType = (int)_args[1];
        _isOwn = (int)_args[2] == 1;
        _buffKind = (int)_args[3];
    }
    protected override void OnDispose()
    {

    }

    public override bool OnCheck()
    {
        LogicLiveObject target = _buffTrigger.GetLiveObjectByType(_targetType);
        if (target == null)
            return false;
        List<BuffBase> buffList = target.GetAllBuffs();
        if (_isOwn)
        {
            for (var i = 0; i < buffList.Count; i++)
            {
                if (CheckBuffKind(buffList[i]))
                {
                    return true;
                }
            }
            return false;
        }
        else
        {
            for (var i = 0; i < buffList.Count; i++)
            {
                if (CheckBuffKind(buffList[i]))
                {
                    return false;
                }
            }
            return true;
        }
    }

    private bool CheckBuffKind(BuffBase buff)
    {
        switch (_buffKind)
        {
            case 1:
                return !buff.IsDebuff;
            case 2:
                return buff.IsDebuff;
            case 3:
                return buff.IsControlBuff;
            case 4:
                return !buff.IsControlBuff;
        }
        return false;
    }
}
