using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("ModifyPassword", EnumUIType.Window)]
    public partial class ModifyPassword : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Close.onClick.Add(() => Hide());
            Cancel_ButtonEx.onClick.Add(() => Hide());
            Ok_ButtonEx.onClick.Add(() => 
            {
                var oldpass = oldPass_InputField.text;
                var password = pass_InputField.text;
                var passwordConfirm = newPass_InputField.text;
                    if (password.Equals(passwordConfirm))
                    {
                        var code = CommonTools.CheckPasswordValid(password);
                        switch (code)
                        {
                            case 1: GameDocument.Instance.LoginManager.ChangPass(oldpass, password,()=> {
                                MessageBox.Invoke(GameDocument.Instance.StrLib[5001026],()=> { Hide(); });
                                }); break;
                            case 2: MessageBox.Invoke(GameDocument.Instance.StrLib[406]); break; //长度错误
                            case 3: MessageBox.Invoke(GameDocument.Instance.StrLib[407]); break; //包含特殊字符
                        }
                    }
                    else
                    {
                    MessageBox.Invoke(GameDocument.Instance.StrLib[405]);
                    }
            });
        }

        protected override void OnShow()
        {
            oldPass_InputField.text = string.Empty;
            newPass_InputField.text = string.Empty;
            pass_InputField.text = string.Empty;
        }
    }

}
