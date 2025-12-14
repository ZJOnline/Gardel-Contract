using ETModel.Proto;

namespace GameClass
{
    public class NPCUnit : MistUnit
    {
        public bool CanAcceptNpcTask => GetPropertyValueBool(MistUnitPropTypeEnum.MuptCanAcceptNpcTask);
        public int TaskCfgId => GetPropertyValueInt(MistUnitPropTypeEnum.MuptNpcTaskCfgId);

        public override bool IsShowDynamicBtn => base.IsShowDynamicBtn && CanAcceptNpcTask;
        public NPCUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        protected override void OnPropertyChanged(MistUnitPropTypeEnum changeProperty, long oldValue, long newValue)
        {
            base.OnPropertyChanged(changeProperty, oldValue, newValue);
            if(changeProperty == MistUnitPropTypeEnum.MuptCanAcceptNpcTask)
            {
                RefreshShowDynamicBtn();
            }
        }
    }
}

