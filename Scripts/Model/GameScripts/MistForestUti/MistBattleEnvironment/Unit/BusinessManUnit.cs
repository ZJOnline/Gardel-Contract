using ETModel;
using ETModel.Proto;

namespace GameClass
{
    public class BusinessManUnit : MistUnit
    {
        public int CardDigit => GetPropertyValueInt(ETModel.Proto.MistUnitPropTypeEnum.MuptBusinessManCardDigit);
        public int RemainTimes => GetPropertyValueInt(ETModel.Proto.MistUnitPropTypeEnum.MuptBusinessManRemainTimes);
        public int MaxTimes => GetPropertyValueInt(ETModel.Proto.MistUnitPropTypeEnum.MuptBusinessManMaxTimes);
        public BusinessManUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        protected override void OnPropertyChanged(MistUnitPropTypeEnum changeProperty, long oldValue, long newValue)
        {
            base.OnPropertyChanged(changeProperty, oldValue, newValue);
            switch (changeProperty)
            {
                case MistUnitPropTypeEnum.MuptBusinessManCardDigit:
                    if (newValue > 0)
                    {
                        EventManager.Dispatch(EventId.ShowBusinessManChooseView, UnitId, CardDigit);
                    }
                    break;
                case MistUnitPropTypeEnum.MuptLifeState:
                    if (newValue == (int)LifeStateEnum.LseDead)
                    {
                        EventManager.Dispatch(EventId.OnMistBusinessManDead, UnitId);
                    }
                    break;
            }
        }
    }
}