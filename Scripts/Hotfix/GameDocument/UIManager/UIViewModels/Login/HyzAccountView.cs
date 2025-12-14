using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;

namespace ETHotfix
{
    [UIViewModel("HyzAccountView", EnumUIType.Window)]
    public partial class HyzAccountView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() => { LoginManager.HyzAccountOperating = 0;  Hide(); });
            Btn_Yellow_ButtonEx.onClick.Add(() =>
            {
                var account = Mail_InputField.text;
                var password = Pass_InputField.text;
                if (CommonTools.CheckPhoneValid(Mail_InputField.text)|| TouristsRegisterExtension.IsTouristRegisterAccount(Mail_InputField.text))
                {
                    var code = CommonTools.CheckPasswordValid(Pass_InputField.text);
                    switch (code)
                    {
                        case 1:
                            {
                                LoginManager.HyzAccountOperating =2;
                                GameDocument.Instance.LoginManager.SetHyzLoginUserInput(new HyzLoginUserInput()
                                {
                                    Account = account,
                                    Pass= password
                                });
                                Hide();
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
            
            Btn_Red_ButtonEx.onClick.Add(() =>
            {
                LoginManager.HyzAccountOperating = 1;
                GameDocument.Instance.LoginManager.SetHyzLoginUserInput(null);
                Hide();
            });
        }

        protected override void OnClickMask()
        {
            LoginManager.HyzAccountOperating = 0;
            Hide();
        }
        protected override void OnShow()
        {
            var account = PlayerPrefsUtils.GetAaccount();
            Mail_InputField.text = account;
            var password = PlayerPrefsUtils.GetPassWord();
            Pass_InputField.text = password;
        }
    }
}
