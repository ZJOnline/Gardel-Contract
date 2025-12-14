using ETModel;
using ETModel.Proto;

namespace GameClass
{
    public class ActivityBossUnit : MistUnit
    {
        public int Stage => GetPropertyValueInt(MistUnitPropTypeEnum.MuptActivityBossStage);
        public ActivityBossUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        protected override void OnPropertyChanged(MistUnitPropTypeEnum changeProperty, long oldValue, long newValue)
        {
            base.OnPropertyChanged(changeProperty, oldValue, newValue);
            switch(changeProperty)
            {
                case MistUnitPropTypeEnum.MuptActivityBossStage:
                    EventManager.Dispatch(EventId.OnMistActivityBossStageChange);
                    break;
                case MistUnitPropTypeEnum.MuptUnitRemainHp:
                    EventManager.Dispatch(EventId.OnMistActivityBossRemainHpChange);
                    break;
            }
        }
    }
}
