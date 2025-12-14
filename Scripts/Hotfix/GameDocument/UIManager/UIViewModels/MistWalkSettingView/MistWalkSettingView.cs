using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("MistWalkSettingView", EnumUIType.Window)]
    public partial class MistWalkSettingView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { Hide(); });
            Toggle_Rocker.onValueChanged.Add(OnToggleValueChange);
            Toggle_Point.onValueChanged.Add(OnToggleValueChange);
        }

        protected override void OnShow()
        {
            if (MistBattleEnvironment.MoveControlType == MistMoveControlEnum.MovePad)
            {
                Toggle_Rocker.isOn = true;
            }
            else
            {
                Toggle_Point.isOn = true;
            }
        }

        private void OnToggleValueChange(bool select)
        {
            if (!select) return;
            if (Toggle_Rocker.isOn)
            {
                MistBattleEnvironment.MoveControlType = MistMoveControlEnum.MovePad;
            }
            else if (Toggle_Point.isOn)
            {
                MistBattleEnvironment.MoveControlType = MistMoveControlEnum.MouseAStar;
            }
        }
    }
}
