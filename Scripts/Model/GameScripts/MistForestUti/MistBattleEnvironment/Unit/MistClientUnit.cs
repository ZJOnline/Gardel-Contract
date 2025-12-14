using ETModel;
using ETModel.Proto;
using System;

namespace GameClass
{
    public class MistClientUnit : MistUnit
    {
        public override bool UseNamePlate => base.UseNamePlate && ClientType != MistClientUnitTypeEnum.McutEventPos;
        public MistClientUnitTypeEnum ClientType => (MistClientUnitTypeEnum)ConfigId;
        public MistClientUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        protected override bool GetCanTriggerDynamicBtn()
        {
            return MistDynamicBtnSystem.CanTriggerDynamicBtn(MistDynamicBtnType.ClientUnit, ConfigId);
        }

        protected override void RefreshShowDynamicBtn()
        {
            EventManager.Dispatch(EventId.OnMistShowDynamicBtn, IsShowDynamicBtn, MistDynamicBtnType.ClientUnit, ClientType, this);
        }

    }
}