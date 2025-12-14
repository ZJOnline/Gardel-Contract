using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;
using System;

namespace ETHotfix
{
    [Flags]
    public enum QualityEnum
    {
        /// <summary> 传说 </summary>
        legend = 0x08,
        /// <summary> 史诗 </summary>
        epic = 0x04,
        /// <summary> 稀有 </summary>
        rare = 0x02,
        /// <summary> 精良 </summary>
        excellent = 0x01,
        none=0,
    }
    [Flags]
    public enum TypeEnum
    {
        none = 0,
        /// <summary> 肉盾 </summary>
        tank = 0x1,
        /// <summary> 输出 </summary>
        damagedealer = 0x2,
        /// <summary> 辅助 </summary>
        support = 0x4,
      
    }
    [Flags]
    public enum RangEnum
    {
        none = 0,
        /// <summary> 近战 </summary>
        melee = 0x1,
        /// <summary>远程 </summary>
        remotely = 0x2,
    }

    [UIViewModel("PrepareWarFilter", EnumUIType.Window)]
    public partial class PrepareWarFilter : UIViewModelBase
    {

        private bool isAll;
        private Toggle[] QualityToggles;
        private Toggle[] TypeToggles;
        private Toggle[] RangToggles;
        private QualityEnum qualityType;
        private TypeEnum typeEnum;
        private RangEnum rangEnum;
        public Action action;
        protected override void OnAwake()
        {
            qualityType = QualityEnum.legend | QualityEnum.epic | QualityEnum.excellent | QualityEnum.rare;
            typeEnum = TypeEnum.tank | TypeEnum.damagedealer | TypeEnum.support;
            rangEnum = RangEnum.melee| RangEnum.remotely;
            isAll = true;
            QualityToggles = QualityNode.GetComponentsInChildren<Toggle>();
            foreach (var item in QualityToggles)
            {
                item.onValueChanged.Add((bool value) => ValueChange(item, value));
            }

            TypeToggles = TypeNode.GetComponentsInChildren<Toggle>();
            foreach (var item in TypeToggles)
            {
                item.onValueChanged.Add((bool value) => ValueChange(item, value));
            }

            RangToggles = RangeNode.GetComponentsInChildren<Toggle>();
            foreach (var item in RangToggles)
            {
                item.onValueChanged.Add((bool value) => ValueChange(item, value));
            }

            AllToggle.isOn = true;
            AllToggle.onValueChanged.Add(AllValueChange);

            CloseBtn_ButtonEx.onClick.Add(() =>
            {
                Hide();
            });
            OkBtn_ButtonEx.onClick.Add(() =>
            {
                action?.Invoke();
                Hide();
            });
        }
        protected override void OnClickMask()
        {
            
        }
        private void AllValueChange(bool isOn)
        {
            foreach (var item in QualityToggles)
            {
                item.isOn = isOn;
            }
            foreach (var item in TypeToggles)
            {
                item.isOn = isOn;
            }
            foreach (var item in RangToggles)
            {
                item.isOn = isOn;
            }

        }
        protected void ValueChange(Toggle go, bool isOn)
        {
            switch (go)
            {
                case Toggle targetItem when targetItem == qjlToggle:
                    qualityType = isOn ? qualityType | QualityEnum.excellent : qualityType ^ QualityEnum.excellent;
                    break;
                case Toggle targetItem when targetItem == qssToggle:
                    qualityType = isOn ? qualityType | QualityEnum.epic : qualityType ^ QualityEnum.epic;
                    break;
                case Toggle targetItem when targetItem == qxyToggle:
                    qualityType = isOn ? qualityType | QualityEnum.rare : qualityType ^ QualityEnum.rare;
                    break;
                case Toggle targetItem when targetItem == qcsToggle:
                    qualityType = isOn ? qualityType | QualityEnum.legend : qualityType ^ QualityEnum.legend;
                    break;
                case Toggle targetItem when targetItem == trdToggle:
                    typeEnum = isOn ? typeEnum | TypeEnum.tank : typeEnum ^ TypeEnum.tank;
                    break;
                case Toggle targetItem when targetItem == tscToggle:
                    typeEnum = isOn ? typeEnum | TypeEnum.damagedealer : typeEnum ^ TypeEnum.damagedealer;
                    break;
                case Toggle targetItem when targetItem == tzfToggle:
                    typeEnum = isOn ? typeEnum | TypeEnum.support : typeEnum ^ TypeEnum.support;
                    break;
                case Toggle targetItem when targetItem == rjzToggle:
                    rangEnum = isOn ? rangEnum | RangEnum.melee : rangEnum ^ RangEnum.melee;
                    break;
                case Toggle targetItem when targetItem == rycToggle:
                    rangEnum = isOn ? rangEnum | RangEnum.remotely : rangEnum ^ RangEnum.remotely;
                    break;

            }
            AllToggle.onValueChanged.RemoveAllListeners();
            if (AllToggle.isOn == true && isOn == false)
            {
                AllToggle.isOn = false;
                AllToggle.onValueChanged.Add(AllValueChange);
            }
            else
            {
                foreach (var item in QualityToggles)
                {
                    if (item.isOn == false)
                    {
                        AllToggleState(item);
                        return;
                    }
                }
                foreach (var item in TypeToggles)
                {
                    if (item.isOn == false)
                    {
                        AllToggleState(item);
                        return;
                    }
                }
                foreach (var item in RangToggles)
                {
                    if (item.isOn == false)
                    {
                        AllToggleState(item);
                        return;
                    }
                }
                AllToggle.isOn = true;
                AllToggle.onValueChanged.Add(AllValueChange);
            }
        }

        private void AllToggleState(Toggle item)
        {
            AllToggle.isOn = item.isOn;
            AllToggle.onValueChanged.Add(AllValueChange);
        }
    }
}