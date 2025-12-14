using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;
public enum StorageValueType
{
    SuckOverflow = 1,
    Damaged = 2,
    Cured = 3,
    Damage = 4,
    Suck = 5,
}

public class BuffStorageContext
{
    private Dictionary<StorageValueType, Fix64> _togetherDic = new Dictionary<StorageValueType, Fix64>();
    private Dictionary<StorageValueType, DictList<LogicLiveObject, Fix64>> _individualDic = new Dictionary<StorageValueType, DictList<LogicLiveObject, Fix64>>();

    public void AddTogetherValue(StorageValueType type, Fix64 addValue)
    {
        if (_togetherDic.TryGetValue(type, out Fix64 value))
        {
            _togetherDic[type] = value + addValue;
        }
        else
        {
            _togetherDic.Add(type, addValue);
        }
    }

    public Fix64 GetTogetherValue(StorageValueType type)
    {
        if (_togetherDic.TryGetValue(type, out Fix64 value))
        {
            return value;
        }
        else
        {
            return Fix64.Zero;
        }
    }

    public Fix64 UseTogetherValue(StorageValueType type)
    {
        Fix64 value = GetTogetherValue(type);
        ResetTogetherValue(type);
        return value;
    }

    public void ResetTogetherValue(StorageValueType type)
    {
        _togetherDic[type] = Fix64.Zero;
    }

    public void AddIndividualValue(StorageValueType type, LogicLiveObject target, Fix64 addValue)
    {
        if (!_individualDic.TryGetValue(type, out DictList<LogicLiveObject, Fix64> dictList))
        {
            dictList = new DictList<LogicLiveObject, Fix64>();
            _individualDic[type] = dictList;
        }
        if (dictList.TryGetValue(target, out Fix64 value))
        {
            dictList[target] = value + addValue;
        }
        else
        {
            dictList.Add(target, addValue);
        }
    }

    public Fix64 GetIndividualValue(StorageValueType type, LogicLiveObject target)
    {
        if (_individualDic.TryGetValue(type, out DictList<LogicLiveObject, Fix64> dictList))
        {
            if (dictList.TryGetValue(target, out Fix64 value))
            {
                return value;
            }
        }
        return Fix64.Zero;
    }

    public DictList<LogicLiveObject, Fix64> GetIndividualValues(StorageValueType type)
    {
        if (_individualDic.TryGetValue(type, out DictList<LogicLiveObject, Fix64> dict))
        {
            return dict;
        }
        return null;
    }

    public void ResetIndividualValue(StorageValueType type)
    {
        if (_individualDic.TryGetValue(type, out DictList<LogicLiveObject, Fix64> dictList))
        {
            dictList.Clear();
        }
    }

    public void Dispose()
    {
        _togetherDic.Clear();
        _individualDic.Clear();
    }
}
