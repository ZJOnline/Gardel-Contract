using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffFunc_StorageValueIndividual : BuffFuncBase
{
    private StorageValueType _storageType;
    private Fix64 _maxStorageValue;
    private Fix64 _storageRate;

    private bool _isInfiniteStorage;//储存是否无上限

    private LogicLiveObject _target;
    private Fix64 _value;

    protected override void OnInit()
    {
        _storageType = (StorageValueType)_args[1];
        _maxStorageValue = (Fix64)_args[2];
        _storageRate = (Fix64)_args[3];
        _isInfiniteStorage = _maxStorageValue <= Fix64.Zero;

        switch (_storageType)
        {
            case StorageValueType.Damaged:
                _buff.Owner.EventCtrl.Regist<LogicLiveObject, Fix64>(LogicEventCtrl.LogicEventId.BeDamagedPost, OnBeDamagedPost);
                break;
        }
    }

    protected override void OnDispose()
    {
        switch (_storageType)
        {
            case StorageValueType.Damaged:
                _buff.Owner.EventCtrl.UnRegist<LogicLiveObject, Fix64>(LogicEventCtrl.LogicEventId.BeDamagedPost, OnBeDamagedPost);
                break;
        }

        _target = null;
    }

    private void OnBeDamagedPost(LogicLiveObject target, Fix64 damage)
    {
        _target = target;
        _value = damage;
        TryTrigger();
    }

    protected override void OnTrigger()
    {
        var storageValue = _value * _storageRate / PropertyUtil.PERSCENT_RATE;
        if (!_isInfiniteStorage)
        {
            Fix64 curValue = _buff.StorageContext.GetIndividualValue(_storageType, _target);
            Fix64 restValue = _maxStorageValue - curValue;
            storageValue = Fix64.Min(restValue, storageValue);
        }
        _buff.StorageContext.AddIndividualValue(_storageType, _target, storageValue);
    }
}
