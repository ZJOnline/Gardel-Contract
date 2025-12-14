using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using GPPlatform;

namespace ETHotfix
{
    [UIViewModel("PhoneLoginView", EnumUIType.Window)]
    public partial class PhoneLoginView : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_Reg_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<PhoneRegView>();
            });

            Btn_Login_ButtonEx.onClick.Add(() =>
            {
                if (CommonTools.CheckPhoneValid(Phone_InputField.text))
                {
                    var code = CommonTools.CheckPasswordValid(Pass_InputField.text);
                    switch (code)
                    {
                        case 1:
                            {
                            
                                GameDocument.Instance.LoginManager.SetHyzLoginUserInput(new HyzLoginUserInput()
                                {
                                    Account = Phone_InputField.text,
                                    Pass = Pass_InputField.text
                                });
                               
                                Hide();
                            }; break;
                        case 2: MessageBox.Invoke(GameDocument.Instance.StrLib[406]); break; //长度错误
                        case 3: MessageBox.Invoke(GameDocument.Instance.StrLib[407]); break; //包含特殊字符
                    }
                }
                else
                {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[5001001]);
                }

            });

            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnClickMask()
        {

        }

        protected override void OnShow()
        {
            Phone_InputField.text = PlayerPrefsUtils.GetAaccount();
            Pass_InputField.text = PlayerPrefsUtils.GetPassWord();

            if (CommonTools.CheckPhoneValid(Phone_InputField.text))
            {
                var type = CommonTools.CheckPasswordValid(Pass_InputField.text);
                if (type == 1)
                {
                    Btn_Login_ButtonEx.onClick?.Invoke();
                }
            }
        }
    }
}
