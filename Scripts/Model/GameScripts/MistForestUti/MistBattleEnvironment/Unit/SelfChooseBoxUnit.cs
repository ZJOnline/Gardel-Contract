using ETModel;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    public class SelfChooseBoxUnit : CommonBoxUnit
    {
        public MistOptionalBoxConfig ChooseBoxConfig { private set; get; }
        public List<long> ClaimedOptionalBoxRewardIndexList => GetCompolexPropertyValue(ComplexPropTypeEnum.CpteClaimedOptionalBoxRewardIndex);
        //是否兑换了所有奖励
        public bool IsGettedAll => ClaimedOptionalBoxRewardIndexList != null && ClaimedOptionalBoxRewardIndexList.Count >= ChooseBoxConfig.optionallist.Count;

        public override bool CanLocalPlayerSee => base.CanLocalPlayerSee && !IsGettedAll;

        public SelfChooseBoxUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        public override void Reactive(NetPropertyMeta meta)
        {
            base.Reactive(meta);
            ChooseBoxConfig = LogicConfigManager.Instance.GetExcelData<MistOptionalBoxConfig>()["id"][ConfigId];
            if (ChooseBoxConfig == null)
            {
                Log.Error("自选宝箱MistOptionalBoxConfig未找到对应配置。id：" + ConfigId);
            }
        }

        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            if (IsGettedAll)
                return false;
            return base.OnCanBeTouched(toucher);
        }
    }
}