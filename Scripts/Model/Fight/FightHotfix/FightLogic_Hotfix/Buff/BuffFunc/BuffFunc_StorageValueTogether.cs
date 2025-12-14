using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Skill.SkillEvent;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffFunc_StorageValueTogether : BuffFuncBase
{
    private StorageValueType _storageType;
    private Fix64 _maxStorageValue;
    private Fix64 _storageRate;
    private Fix64 _reduceRate;
    private TARGET_CAMP_TYPE _targetCamp;
    private Fix64 _range;

    private bool _isInfiniteStorage;//储存是否无上限

    private LogicLiveObject _target;
    private Fix64 _value;

    protected override void OnInit()
    {
        _storageType = (StorageValueType)_args[1];
        _maxStorageValue = (Fix64)_args[2];
        _storageRate = (Fix64)_args[3];
        _reduceRate = (Fix64)_args[4];
        _targetCamp = (TARGET_CAMP_TYPE)_args[5];
        _range = (Fix64)_args[6];
        _isInfiniteStorage = _maxStorageValue <= Fix64.Zero;
        AddListeners();
    }

    protected override void OnDispose()
    {
        _target = null;
        _value = Fix64.Zero;
        RemoveListeners();
    }

    private void AddListeners()
    {
        switch (_storageType)
        {
            case StorageValueType.SuckOverflow:
                _buff.Owner.BattleLogic.LogicObjectHandler.Regist(LogicObjectHandlerEnum.SuckOverFlow, DoStorage);
                break;
            case StorageValueType.Damaged:
                _buff.Owner.BattleLogic.LogicObjectHandler.Regist(LogicObjectHandlerEnum.Damaged, DoStorage);
                break;
            case StorageValueType.Cured:
                _buff.Owner.BattleLogic.LogicObjectHandler.Regist(LogicObjectHandlerEnum.Cured, DoStorage);
                break;
            case StorageValueType.Damage:
                _buff.Owner.BattleLogic.LogicObjectHandler.Regist(LogicObjectHandlerEnum.Damage, DoStorage);
                break;
            case StorageValueType.Suck:
                _buff.Owner.BattleLogic.LogicObjectHandler.Regist(LogicObjectHandlerEnum.Suck, DoStorage);
                break;
        }
    }

    private void RemoveListeners()
    {
        switch (_storageType)
        {
            case StorageValueType.SuckOverflow:
                _buff.Owner.BattleLogic.LogicObjectHandler.UnRegist(LogicObjectHandlerEnum.SuckOverFlow, DoStorage);
                break;
            case StorageValueType.Damaged:
                _buff.Owner.BattleLogic.LogicObjectHandler.UnRegist(LogicObjectHandlerEnum.Damaged, DoStorage);
                break;
            case StorageValueType.Cured:
                _buff.Owner.BattleLogic.LogicObjectHandler.UnRegist(LogicObjectHandlerEnum.Cured, DoStorage);
                break;
            case StorageValueType.Damage:
                _buff.Owner.BattleLogic.LogicObjectHandler.UnRegist(LogicObjectHandlerEnum.Damage, DoStorage);
                break;
            case StorageValueType.Suck:
                _buff.Owner.BattleLogic.LogicObjectHandler.UnRegist(LogicObjectHandlerEnum.Suck, DoStorage);
                break;
        }
    }

    private Fix64 DoStorage(LogicLiveObject target, Fix64 value)
    {
        _target = target;
        _value = value;
        TryTrigger();
        return _value;
    }

    private bool CheckTarget(LogicLiveObject target)
    {
        return LogicObjectUtil.IsTargetCamp(_targetCamp, _buff.Owner, target);
    }

    private bool CheckRange(LogicLiveObject target)
    {
        return LogicObjectUtil.IsTargetInRange(_buff.Owner, target, _range);
    }

    protected override void OnTrigger()
    {
        if (CheckTarget(_target) && CheckRange(_target))
        {
            //储存
            var storageValue = _value * _storageRate / PropertyUtil.PERSCENT_RATE;
            if (!_isInfiniteStorage)
            {
                Fix64 curValue = _buff.StorageContext.GetTogetherValue(_storageType);
                Fix64 restValue = _maxStorageValue - curValue;
                storageValue = Fix64.Min(restValue, storageValue);
            }
            _buff.StorageContext.AddTogetherValue(_storageType, storageValue);

            //吸收
            _value = _value * (Fix64.Hundred - _reduceRate) / PropertyUtil.PERSCENT_RATE;
        }
    }
}
