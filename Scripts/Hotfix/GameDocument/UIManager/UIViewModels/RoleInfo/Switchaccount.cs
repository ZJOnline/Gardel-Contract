using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;
using GPPlatform;

namespace ETHotfix
{
    [UIViewModel("Switchaccount", EnumUIType.Window)]
    public partial class Switchaccount : UIViewModelBase
    {
        private bool isSwitch;
        protected override void OnAwake()
        {

            Close.onClick.Add(() => { Hide(); });
            Cancel_ButtonEx.onClick.Add(() =>
            {
                Login();
            });
            Ok_ButtonEx.onClick.Add(() =>
            {
                if (CommonTools.CheckMaillValid(Mail_InputField.text) || PlayerPrefsUtils.GetAaccount().Equals(Mail_InputField.text) && TouristsRegisterExtension.IsTouristRegisterAccount(Mail_InputField.text))
                {
                    var code = CommonTools.CheckPasswordValid(Pass_InputField.text);
                    switch (code)
                    {
                        case 1:
                            {
                                Login();
                            }
                            break;
                        case 2: TipsView.ShowTipsView(GameDocument.Instance.StrLib[406]); break; //长度错误
                        case 3: TipsView.ShowTipsView(GameDocument.Instance.StrLib[407]); break; //包含特殊字符
                    }
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[404]);
                }
            });
        }

        private void Login()
        {
            Hide();
           // if (isSwitch)
            {
                GameDocument.Instance.LoginManager.SetHyzLoginUserInput(new HyzLoginUserInput() { Account = Mail_InputField.text, Pass = Pass_InputField.text });
                GameDocument.Instance.LoginManager.CheckLogin();
            }
        }

        protected override void OnShow()
        {
            Mail_InputField.text = PlayerPrefsUtils.GetAaccount();
            Pass_InputField.text = PlayerPrefsUtils.GetPassWord();
        }

        public void SetEnter(bool flag)
        {
            isSwitch = flag;

        }
    }

}
