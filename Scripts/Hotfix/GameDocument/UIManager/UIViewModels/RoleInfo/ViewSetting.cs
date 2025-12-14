using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using UnityEngine.UI;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("ViewSetting", EnumUIType.Window)]
    public partial class ViewSetting : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Close.onClick.Add(() => Hide());
            Nomally_Toggle.onValueChanged.Add((isOn) => { onValueChanged(Nomally_Toggle, isOn); });
            IponeX_Toggle.onValueChanged.Add((isOn) => { onValueChanged(IponeX_Toggle, isOn); });
            Automatch_Toggle.onValueChanged.Add((isOn) => { onValueChanged(Automatch_Toggle, isOn); });
            Ok_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.SettingManager.SetScreenMatchMode();
                var view = GameDocument.Instance.UIManager.GetUIViewModel<MainView>();
                if (view != null && view.UIState == EnumViewState.Shown)
                {
                    view.AdaptiveImage();
                }
                Hide();
            });
            Btn_Red_ButtonEx.onClick.Add(() => Hide());
        }
        protected override void OnShow()
        {
            var value = PlayerPrefsTool.ScreenMatch.GetValue();
            Automatch_Toggle.isOn = value == 0;
            IponeX_Toggle.isOn = value == 1;
            Nomally_Toggle.isOn = value == 2;

        }
        private void onValueChanged(Toggle toggle, bool isOn)
        {
            if (isOn)
            {
                if (toggle == Automatch_Toggle)
                    PlayerPrefsTool.ScreenMatch.SetValue(0);
                else if (toggle == IponeX_Toggle)
                    PlayerPrefsTool.ScreenMatch.SetValue(1);
                else if (toggle == Nomally_Toggle)
                    PlayerPrefsTool.ScreenMatch.SetValue(2);

            }
        }
    }

}

