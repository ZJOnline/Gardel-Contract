using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System.Collections.Generic;


public enum AttrParamEnum
{
    Value1,
    ClampPersent,
    Value2,
    UnclampPersent,
}

/// <summary>
/// 
/// </summary>
public class FightData
{
    private LogicLiveObject _owner;
    private Fix64 _curHp;
    private Fix64 _initMaxHp;//初始最大血量
    private Fix64 _disableMaxHp;//无效最大血量
    private Fix64 _avaiableMaxHp;//有效最大血量
    private Fix64 _attackSpeed;//普攻速度

    //总属性 = 值1*（1+受限百分比+不受限百分比）+值2
    private Dictionary<AttributeEnum, Fix64> _attrBase;    //初始属性
    private Dictionary<AttributeEnum, Fix64> _attrValue1;    //值1
    private Dictionary<AttributeEnum, Fix64> _attrValue2 = new Dictionary<AttributeEnum, Fix64>();    //值2
    private Dictionary<AttributeEnum, Fix64> _attrCurClampPersent = new Dictionary<AttributeEnum, Fix64>();  //当前受限百分比
    private Dictionary<AttributeEnum, Fix64> _attrTotalClampPersent = new Dictionary<AttributeEnum, Fix64>();  //总共受限百分比
    private Dictionary<AttributeEnum, Fix64> _attrUnclampPersent = new Dictionary<AttributeEnum, Fix64>();//不受限百分比
    private Dictionary<AttributeEnum, Fix64> _attrCombine = new Dictionary<AttributeEnum, Fix64>();   //综合属性：值1*（受限百分比+不受限百分比）
    private Dictionary<AttributeEnum, Fix64> _attrTotal = new Dictionary<AttributeEnum, Fix64>();   //总属性：综合属性+值2


    public bool IsInfiniteHp { get; set; }

    public FightData(LogicLiveObject owner, Fix64 curHp, Dictionary<AttributeEnum, Fix64> attrValueDic)
    {
        _owner = owner;
        _attrBase = attrValueDic ?? new Dictionary<AttributeEnum, Fix64>();
        _attrValue1 = new Dictionary<AttributeEnum, Fix64>(_attrBase);
        foreach (var kv in _attrValue1)
        {
            RefreshCombineDic(kv.Key, true);
        }
        _initMaxHp = GetAttribute(AttributeEnum.Health);
        SetCurHp(curHp);
    }

    public void Dispose()
    {
        _owner = null;
    }

    public void SetCurHp(Fix64 curHp)
    {
        _curHp = Fix64.Clamp(curHp, Fix64.Zero, AvaiableMaxHp);
        _owner.CastEvent(LogicObjectEvent.CurHpChange);
    }

    public void ChangeDisableMaxHp(Fix64 changeValue)
    {
        _disableMaxHp += changeValue;
        _disableMaxHp = Fix64.Clamp(_disableMaxHp, Fix64.Zero, MaxHp);
        RefreshAvaiableMaxHp();
    }

    public void ChangeAttribute(AttributeEnum attrId, Fix64 changeValue, AttrParamEnum paramEnum, ChangeMaxHpEnum changeMaxHpEnum)
    {
        switch (paramEnum)
        {
            case AttrParamEnum.Value1:
                _attrValue1[attrId] = GetDicValue(_attrValue1, attrId) + changeValue;
                RefreshCombineDic(attrId, false, changeMaxHpEnum);
                break;
            case AttrParamEnum.Value2:
                _attrValue2[attrId] = GetDicValue(_attrValue2, attrId) + changeValue;
                RefreshTotalDic(attrId, false, changeMaxHpEnum);
                break;
            case AttrParamEnum.ClampPersent:
                _attrTotalClampPersent[attrId] = GetDicValue(_attrTotalClampPersent, attrId) + changeValue;
                var clampValue = ClampPersent(attrId, _attrTotalClampPersent[attrId]);
                _attrCurClampPersent[attrId] = clampValue;
                RefreshCombineDic(attrId, false, changeMaxHpEnum);
                break;
            case AttrParamEnum.UnclampPersent:
                _attrUnclampPersent[attrId] = GetDicValue(_attrUnclampPersent, attrId) + changeValue;
                RefreshCombineDic(attrId, false, changeMaxHpEnum);
                break;
        }
    }

    public void SetAttribute(AttributeEnum attributeId, Fix64 value)
    {
        _attrValue1[attributeId] = value;
        RefreshCombineDic(attributeId);
    }

    public Fix64 GetAttribute(AttributeEnum attrId)
    {
        if (_owner.LogicObjectType == LogicObjectType.UIModel || _owner.LogicObjectType == LogicObjectType.Player)
        {
            return LogicConfigManager.Instance.FightAttribute_id[(int)attrId].playerdefault;
        }
        else
        {
            return GetDicValue(_attrTotal, attrId);
        }
    }

    public Fix64 GetAttributeValue(AttributeEnum attrId)
    {
        if (_attrValue1.TryGetValue(attrId, out Fix64 value))
        {
            return value;
        }
        return Fix64.Zero;
    }

    public Fix64 GetCombineAttribute(AttributeEnum attrId)
    {
        return GetDicValue(_attrCombine, attrId);
    }

    public Dictionary<AttributeEnum, Fix64> GetBaseAttrDic()
    {
        return _attrBase;
    }


    private Fix64 GetDicValue(Dictionary<AttributeEnum, Fix64> attrDic, AttributeEnum attrId)
    {
        if (attrDic.TryGetValue(attrId, out Fix64 result))
        {
            return result;
        }
        return Fix64.Zero;
    }

    private void RefreshCombineDic(AttributeEnum attrId, bool isInit = false, ChangeMaxHpEnum changeMaxHpEnum = ChangeMaxHpEnum.SameValue)
    {
        Fix64 value = GetDicValue(_attrValue1, attrId);
        Fix64 clampPersent = GetDicValue(_attrCurClampPersent, attrId);
        Fix64 unclampPersent = GetDicValue(_attrUnclampPersent, attrId);
        Fix64 combineValue = value * ((PropertyUtil.PERSCENT_RATE + clampPersent + unclampPersent) / PropertyUtil.PERSCENT_RATE);
        _attrCombine[attrId] = combineValue;
        RefreshTotalDic(attrId, isInit, changeMaxHpEnum);
    }

    private void RefreshTotalDic(AttributeEnum attrId, bool isInit = false, ChangeMaxHpEnum changeMaxHpEnum = ChangeMaxHpEnum.SameValue)
    {
        Fix64 value = GetDicValue(_attrCombine, attrId) + GetDicValue(_attrValue2, attrId);
        Fix64 oldValue = GetAttribute(attrId);
        value = ClampTotal(attrId, value);
        _attrTotal[attrId] = value;

        if (oldValue != value)
        {
            switch (attrId)
            {
                case AttributeEnum.Health:
                    OnMaxHpChange(oldValue, changeMaxHpEnum);
                    break;
                case AttributeEnum.Speed:
                    if (!isInit)
                    {
                        _owner.RefreshSpeed();
                    }
                    break;
                case AttributeEnum.AttackSpeed:
                    _attackSpeed = value / PropertyUtil.PERSCENT_RATE;
                    break;
            }
            _owner.BattleLogic.EventComponent.Dispatch(EventId.LiveObjectPropertyChange, attrId);
        }
    }

    private Fix64 ClampTotal(AttributeEnum attrId, Fix64 value)
    {
        FightAttribute config = PropertyUtil.GetAttributeConfig((int)attrId);
        if (config.islimitminvalue)
        {
            value = Fix64.Max((Fix64)config.minvalue, value);
        }
        if (config.islimitmaxvalue)
        {
            value = Fix64.Min((Fix64)config.maxvalue, value);
        }
        return value;
    }

    private Fix64 ClampPersent(AttributeEnum attrId, Fix64 value)
    {
        FightAttribute config = PropertyUtil.GetAttributeConfig((int)attrId);

        if (config.islimitminpersent)
        {
            value = Fix64.Max((Fix64)config.minpersent, value);
        }

        bool isBoss = _owner.LogicObjectType == LogicObjectType.Pet && (_owner as LogicPet).IsBoss;
        if (isBoss ? config.islimitmaxpersent_boss : config.islimitmaxpersent)
        {
            value = Fix64.Min((Fix64)config.maxpersent, value);
        }
        return value;
    }

    private void RefreshAvaiableMaxHp()
    {
        _avaiableMaxHp = Fix64.Max(Fix64.Zero, MaxHp - _disableMaxHp);
    }

    private void OnMaxHpChange(Fix64 oldMaxHp, ChangeMaxHpEnum changeHpEnum)
    {
        Fix64 changeValue = MaxHp - oldMaxHp;
        if (changeValue != Fix64.Zero)
        {
            RefreshAvaiableMaxHp();
            switch (changeHpEnum)
            {
                case ChangeMaxHpEnum.SameValue:
                    SetCurHp(_curHp + changeValue);
                    break;
                case ChangeMaxHpEnum.SamePersent:
                    SetCurHp(_curHp * (MaxHp / oldMaxHp));
                    break;
                default:
                    break;
            }
        }
    }


    public Fix64 CurHp => _curHp;
    public Fix64 MaxHp => GetAttribute(AttributeEnum.Health);
    public Fix64 InitMaxHp => _initMaxHp;
    public Fix64 AvaiableMaxHp => _avaiableMaxHp;
    public Fix64 Speed => GetAttribute(AttributeEnum.Speed);
    public Fix64 AttackSpeed => _attackSpeed;
}
