using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;

public enum LogicObjectHandlerEnum
{
    Suck,
    SuckOverFlow,
    Cured,
    Damage,
    Damaged,
}

public class LogicObjectHandler
{

    private Dictionary<LogicObjectHandlerEnum, List<Func<LogicLiveObject, Fix64, Fix64>>> _dic = new Dictionary<LogicObjectHandlerEnum, List<Func<LogicLiveObject, Fix64, Fix64>>>();
    public void Dispose()
    {
        _dic.Clear();
        _dic = null;
    }

    public void Regist(LogicObjectHandlerEnum handlerEnum, Func<LogicLiveObject, Fix64, Fix64> func)
    {
        if (!_dic.TryGetValue(handlerEnum, out List<Func<LogicLiveObject, Fix64, Fix64>> list))
        {
            list = new List<Func<LogicLiveObject, Fix64, Fix64>>();
            _dic[handlerEnum] = list;
        }
        if (!list.Contains(func))
        {
            list.Add(func);
        }
    }

    public void UnRegist(LogicObjectHandlerEnum handlerEnum, Func<LogicLiveObject, Fix64, Fix64> func)
    {
        if (_dic.TryGetValue(handlerEnum, out List<Func<LogicLiveObject, Fix64, Fix64>> list))
        {
            list.Remove(func);
        }
    }

    public Fix64 Handle(LogicObjectHandlerEnum handlerEnum, LogicLiveObject liveObject, Fix64 value)
    {
        if (_dic.TryGetValue(handlerEnum, out List<Func<LogicLiveObject, Fix64, Fix64>> list))
        {
            for (var i = 0; i < list.Count; i++)
            {
                value = list[i](liveObject, value);
            }
        }
        return value;
    }

    //#region 吸血
    //private List<Func<LogicLiveObject, Fix64, Fix64>> _suckHandler = new List<Func<LogicLiveObject, Fix64, Fix64>>();
    //public void RegistSuck(Func<LogicLiveObject, Fix64, Fix64> func)
    //{
    //    if (!_suckHandler.Contains(func))
    //    {
    //        _suckHandler.Add(func);
    //    }
    //}
    //public void UnRegistSuck(Func<LogicLiveObject, Fix64, Fix64> func)
    //{
    //    if (_suckHandler.Contains(func))
    //    {
    //        _suckHandler.Remove(func);
    //    }
    //}

    //public Fix64 HandleSuck(LogicLiveObject liveObject, Fix64 overflow)
    //{
    //    for (var i = 0; i < _suckHandler.Count; i++)
    //    {
    //        overflow = _suckHandler[i](liveObject, overflow);
    //    }
    //    return overflow;
    //}
    //#endregion


    //#region 吸血溢出
    //private List<Func<LogicLiveObject, Fix64, Fix64>> _suckOverflowHandler = new List<Func<LogicLiveObject, Fix64, Fix64>>();
    //public void RegistSuckOverflow(Func<LogicLiveObject, Fix64, Fix64> func)
    //{
    //    if (!_suckOverflowHandler.Contains(func))
    //    {
    //        _suckOverflowHandler.Add(func);
    //    }
    //}
    //public void UnRegistSuckOverflow(Func<LogicLiveObject, Fix64, Fix64> func)
    //{
    //    if (_suckOverflowHandler.Contains(func))
    //    {
    //        _suckOverflowHandler.Remove(func);
    //    }
    //}

    //public Fix64 HandleSuckOverflow(LogicLiveObject liveObject, Fix64 overflow)
    //{
    //    for (var i = 0; i < _suckOverflowHandler.Count; i++)
    //    {
    //        overflow = _suckOverflowHandler[i](liveObject, overflow);
    //    }
    //    return overflow;
    //}
    //#endregion

    //#region 被伤害
    //private List<Func<LogicLiveObject, Fix64, Fix64>> _beDamagedHandler = new List<Func<LogicLiveObject, Fix64, Fix64>>();
    //public void RegistBeDamaged(Func<LogicLiveObject, Fix64, Fix64> func)
    //{
    //    if (!_beDamagedHandler.Contains(func))
    //    {
    //        _beDamagedHandler.Add(func);
    //    }
    //}
    //public void UnRegistBeDamaged(Func<LogicLiveObject, Fix64, Fix64> func)
    //{
    //    if (_beDamagedHandler.Contains(func))
    //    {
    //        _beDamagedHandler.Remove(func);
    //    }
    //}

    //public Fix64 HandleBeDamaged(LogicLiveObject liveObject, Fix64 damage)
    //{
    //    for (var i = 0; i < _beDamagedHandler.Count; i++)
    //    {
    //        damage = _beDamagedHandler[i](liveObject, damage);
    //    }
    //    return damage;
    //}
    //#endregion

    //#region 伤害
    //private List<Func<LogicLiveObject, Fix64, Fix64>> _damageHandler = new List<Func<LogicLiveObject, Fix64, Fix64>>();
    //public void RegistDamage(Func<LogicLiveObject, Fix64, Fix64> func)
    //{
    //    if (!_damageHandler.Contains(func))
    //    {
    //        _damageHandler.Add(func);
    //    }
    //}
    //public void UnRegistDamage(Func<LogicLiveObject, Fix64, Fix64> func)
    //{
    //    if (_damageHandler.Contains(func))
    //    {
    //        _damageHandler.Remove(func);
    //    }
    //}

    //public Fix64 HandleDamage(LogicLiveObject liveObject, Fix64 damage)
    //{
    //    for (var i = 0; i < _damageHandler.Count; i++)
    //    {
    //        damage = _damageHandler[i](liveObject, damage);
    //    }
    //    return damage;
    //}
    //#endregion

    //#region 被治疗
    //private List<Func<LogicLiveObject, Fix64, Fix64>> _beCuredHandler = new List<Func<LogicLiveObject, Fix64, Fix64>>();
    //public void RegistBeCured(Func<LogicLiveObject, Fix64, Fix64> func)
    //{
    //    if (!_beCuredHandler.Contains(func))
    //    {
    //        _beCuredHandler.Add(func);
    //    }
    //}
    //public void UnRegistBeCured(Func<LogicLiveObject, Fix64, Fix64> func)
    //{
    //    if (_beCuredHandler.Contains(func))
    //    {
    //        _beCuredHandler.Remove(func);
    //    }
    //}

    //public Fix64 HandleBeCured(LogicLiveObject liveObject, Fix64 cure)
    //{
    //    for (var i = 0; i < _beCuredHandler.Count; i++)
    //    {
    //        cure = _beCuredHandler[i](liveObject, cure);
    //    }
    //    return cure;
    //}
    //#endregion
}
