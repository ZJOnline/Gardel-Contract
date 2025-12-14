using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using GPCommon;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    public class CommonBoxUnit : MistUnit
    {
        private EnumErrorOp _touchUnlockBoxTip;

        public EnumMistSubBoxType SubBoxType => (EnumMistSubBoxType)GetPropertyValueInt(MistUnitPropTypeEnum.MuptSubBoxType);
        public int LeftTimes => GetPropertyValueInt(MistUnitPropTypeEnum.MuptSelfChooseBoxChooseTimes);
        public MistCommonBox BoxConfig;

        public override string ColorName
        {
            get
            {
                if (BoxConfig == null || BoxConfig.name == 0)
                    return string.Empty;
                string name = MistBattleEnvironment.LocalStringGetter(BoxConfig.name);
                return name.Colored(BoxConfig.namecolor);
            }
        }

        public bool IsLocked
        {
            get
            {
                switch (UnitType)
                {
                    case MistUnitTypeEnum.MutSealBox:
                    case MistUnitTypeEnum.MutDecipheringBox:
                    case MistUnitTypeEnum.MutMagicCycleBox:
                        return !GetPropertyValueBool(ETModel.Proto.MistUnitPropTypeEnum.MuptSealBoxState);
                    default:
                        return GetPropertyValueInt(MistUnitPropTypeEnum.MuptMagicGuardUnlockCount) > 0;
                }
            }
        }

        private EnumErrorOp GetTouchUnlockBoxTip()
        {
            switch (UnitType)
            {
                case ETModel.Proto.MistUnitTypeEnum.MutSealBox:
                    return EnumErrorOp.TouchUnlockSealBoxTip;
                case ETModel.Proto.MistUnitTypeEnum.MutDecipheringBox:
                    return EnumErrorOp.TouchUnlockDecipheringBoxTip;
                case MistUnitTypeEnum.MutMagicCycleBox:
                    return EnumErrorOp.TouchUnlockMagicCircleBoxTip;
                default:
                    return EnumErrorOp.TouchUnlockSelfChooseBoxTip;
            }
        }

        public CommonBoxUnit(NetPropertyMeta meta) : base(meta)
        {
        }

        public override void Reactive(NetPropertyMeta meta)
        {
            base.Reactive(meta);
            _touchUnlockBoxTip = GetTouchUnlockBoxTip();
            BoxConfig = LogicConfigManager.Instance.GetExcelData<MistCommonBox>()["id"][ImageId];
            if (BoxConfig == null)
            {
                Debug.LogError($"宝箱未配置MistCommonBox，UnitType:{UnitType},ConfigId:{ConfigId},ImageId:{ImageId}");
            }
        }

        protected override bool OnCanBeTouched(MovableUnit toucher)
        {
            if (toucher is PlayerUnit player)
            {
                if (!base.OnCanBeTouched(toucher))
                    return false;
                if (player.OpeningAreaBoxId == UnitId)
                    return false;
                if (SubBoxType == EnumMistSubBoxType.EmsbtLimitCountBox && LeftTimes <= 0)
                    return false;
                if (IsLocked)
                {
                    MistBattleEnvironment.Instance.RaiseErrorOp(_touchUnlockBoxTip);
                    return false;
                }
                return true;
            }
            return false;
        }
    }
}
