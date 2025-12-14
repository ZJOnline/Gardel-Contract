using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using GPCommon;

namespace ETHotfix
{
    [UIViewModel("FirstPayView", EnumUIType.Window)]
    public partial class FirstPayView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close_ButtonEx.onClick.Add(Hide);            
        }

        protected override void OnShow()
        {
            var firstPayActivity = GameDocument.Instance.ActivityManager.FirstPayActivity;
            if (firstPayActivity.IsFirstPayEnable)
            {
                CumuPayToggle_Toggle.gameObject.SetActiveEx(true);
                CumuPayToggle_Toggle.isOn = true;
            }
            else
            {
                CumuPayToggle_Toggle.gameObject.SetActiveEx(false);
                FirstPayToggle_Toggle.isOn = true;
            }

            FirstPayText.gameObject.SetActiveEx(!FirstPayToggle_Toggle.isOn);
            CumuPayText.gameObject.SetActiveEx(!CumuPayToggle_Toggle.isOn);

            FirstPayToggle_Toggle.onValueChanged.Add((isOn) => { FirstPayText.gameObject.SetActiveEx(!isOn); });
            CumuPayToggle_Toggle.onValueChanged.Add((isOn) => { CumuPayText.gameObject.SetActiveEx(!isOn); });
        }
    }
}
