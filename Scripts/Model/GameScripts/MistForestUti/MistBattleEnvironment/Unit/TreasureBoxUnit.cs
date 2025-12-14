using ETModel.Proto;
using Excel;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class TreasureBoxUnit : MistUnit
    {
        public int BoxRewardId { get; private set; }

        public string EffectPrefabName { get; private set; }

        public int CarryId { get; private set; }

        private MistBox _boxConfig;

        public override string ColorName
        {
            get
            {
                if (_boxConfig == null || _boxConfig.boxname == 0)
                    return string.Empty;
                string name = MistBattleEnvironment.LocalStringGetter(_boxConfig.boxname);
                string colorStr = MistBattleEnvironment.GetQualityColorStr(_boxConfig.qualitylevel);
                return name.Colored(colorStr);
            }
        }

        public TreasureBoxUnit(NetPropertyMeta meta) : base(meta) { }

        public override void Reactive(NetPropertyMeta meta)
        {
            base.Reactive(meta);

            BoxRewardId = GetPropertyValueInt(MistUnitPropTypeEnum.MuptBoxRewardId);
            _boxConfig = MistBattleEnvironment.ExcelGetter.GetExcelData<Excel.MistBox>()["rewardid"][BoxRewardId];
            if (_boxConfig != null)
            {
                EffectPrefabName = _boxConfig.boxeffectprefab;
            }
            else
            {
                Debug.LogError($"宝箱配置表无效:{BoxRewardId}，坐标：{Position.x},{Position.y}");
            }

            var lootConf = MistBattleEnvironment.ExcelGetter.GetExcelData<Excel.MistLootPackCarryConfig>()["id"][BoxRewardId];
            if (lootConf != null)
            {
                CarryId = BoxRewardId;
            }
            else
            {
                Debug.LogError($"宝箱配置表ID不在MistLootPackCarryConfig中:{BoxRewardId}，坐标：{Position.x},{Position.y}");
            }
        }

        public override void Dismiss()
        {
            base.Dismiss();

            BoxRewardId = default;
            EffectPrefabName = default;
        }

        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            if (toucher.IsLocalUnit)
            {
                if (MistBattleEnvironment.CheckItemLimited(CarryId))
                {
                    MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.LootPackLimited, CarryId);
                    return false;
                }
                else if (IsBoxSealed)
                {
                    MistBattleEnvironment.Instance.RaiseErrorOp(EnumErrorOp.TouchUnlockSelfChooseBoxTip);
                    return false;
                }
                else
                    return true;
            }
            return false;
        }

        private bool IsBoxSealed => GetPropertyValueInt(MistUnitPropTypeEnum.MuptMagicGuardUnlockCount) > 0;
    }
}
