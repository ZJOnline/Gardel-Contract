using ETModel;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

public class BuffFunc_ChangeProperty : BuffFuncBase
{
    private AttributeEnum _propertyId1;
    private AttributeEnum _propertyId2;
    private int _delta1;
    private int _delta2;

    private Fix64 _baseValue;
    private Fix64 _curValue;

    private Fix64 _totalChangeValue;

    protected override void OnInit()
    {
        _propertyId1 = (AttributeEnum)_args[1];
        _propertyId2 = (AttributeEnum)_args[2];
        _delta1 = (int)_args[3];
        _delta2 = (int)_args[4];

        _baseValue = _curValue = Owner.GetCombineAttribute(_propertyId1);

        Owner.BattleLogic.EventComponent.Regist(EventId.LiveObjectPropertyChange, OnPropertyChange);
    }
    protected override void OnDispose()
    {
        Owner.ChangeAttribute(_propertyId2, -_totalChangeValue, AttrParamEnum.Value2);
        Owner.BattleLogic.EventComponent.UnRegist(EventId.LiveObjectPropertyChange, OnPropertyChange);
    }

    protected override void OnTrigger()
    {
        Fix64 newValue = Owner.GetCombineAttribute(_propertyId1);
        newValue = Fix64.Max(_baseValue, newValue);
        if (newValue == _curValue)
            return;
        Fix64 changeValue = ((newValue - _curValue) / _delta1) * _delta2;
        if (changeValue == Fix64.Zero)
            return;
        _curValue = newValue;
        _totalChangeValue += changeValue;
        Owner.ChangeAttribute(_propertyId2, changeValue, AttrParamEnum.Value2);
        Owner.CastEvent(LogicObjectEvent.FightHudAttribute, _propertyId2, changeValue);
    }

    private void OnPropertyChange(object data)
    {
        AttributeEnum propertyId = (AttributeEnum)data;
        if (propertyId == _propertyId1)
        {
            TryTrigger();
        }
    }
}
