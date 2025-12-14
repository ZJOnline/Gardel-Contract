using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix;
using UnityEngine.UI;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("LanguageSetting", EnumUIType.Window)]
    public partial class LanguageSetting : UIViewModelBase
    {
        private EnumGameLanguage Language;
        protected override void OnAwake()
        {
            Close.onClick.Add(() => Hide());

            ChinaToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                onValueChanged(ChinaToggle_Toggle, isOn);
            });
            Btn_Red_ButtonEx.onClick.Add(() => Hide());
            EnglishToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                onValueChanged(EnglishToggle_Toggle, isOn);
            });

            TraditionalToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                onValueChanged(TraditionalToggle_Toggle, isOn);
            });

            Ok_ButtonEx.onClick.Add(() =>
            {
                if (GameDocument.Instance.GameLaunguageSetting != Language)
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[334], MessageBox.MessageBoxStyleFlag.BTN_CANCEL | MessageBox.MessageBoxStyleFlag.BTN_OK, (style) =>
                    {
                        if (style == MessageBox.MessageBoxStyleFlag.BTN_OK)
                        {
                            GameDocument.Instance.GameLaunguageSetting = Language;
                            GameDocument.Instance.ResetToLoginview();
                            GameDocument.Instance.LoginManager.DisconnectGameServer();
                        }
                    });
                }
                else
                {
                    Hide();
                }
            });
        }

        protected override void OnShow()
        {
            Language = GameDocument.Instance.GameLaunguageSetting;
            if (GameDocument.Instance.GameLaunguageSetting == EnumGameLanguage.English)
            {
                EnglishToggle_Toggle.isOn = true;
            }
            else if (GameDocument.Instance.GameLaunguageSetting == EnumGameLanguage.SChinese)
            {
                ChinaToggle_Toggle.isOn = true;
            }
            else
            {
                TraditionalToggle_Toggle.isOn = true;
            }
        }
        private void onValueChanged(Toggle go, bool isOn)
        {
            if (isOn)
            {
                if (go == ChinaToggle_Toggle)
                {
                    Language = EnumGameLanguage.SChinese;
                }
                else if (go == EnglishToggle_Toggle)
                {
                    Language = EnumGameLanguage.English;
                }
                else
                {
                    Language = EnumGameLanguage.TChinese;
                }

            }
        }

    }
}
