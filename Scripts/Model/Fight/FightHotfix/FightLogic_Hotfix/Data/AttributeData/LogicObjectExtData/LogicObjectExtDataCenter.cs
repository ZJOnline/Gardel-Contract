using FightLogic_Hotfix.Scripts.LogicObject;
using System;
using System.Collections.Generic;

public class LogicObjectExtDataCenter
{
    private Dictionary<Type, LOEBaseData> _dic = new Dictionary<Type, LOEBaseData>();
    private LogicLiveObject _caster;

    public LogicLiveObject Caster => _caster;

    public LogicObjectExtDataCenter(LogicLiveObject caster)
    {
        _caster = caster;
    }

    public T GetData<T>() where T : LOEBaseData, new()
    {
        Type type = typeof(T);
        if (_dic.TryGetValue(type, out LOEBaseData value))
        {
            return (T)value;
        }
        var data = new T();
        _dic[type] = data;
        data.Init(_caster);
        return data;
    }

    public bool HasData<T>()
    {
        return _dic.ContainsKey(typeof(T));
    }

    public void Dispose()
    {
        foreach (var data in _dic.Values)
        {
            data.Dispose();
        }
        _dic.Clear();
    }
}
