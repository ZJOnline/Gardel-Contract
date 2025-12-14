using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("RegisterAccount", EnumUIType.Window)]
    public partial class RegisterAccount : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Close.onClick.Add(() => Hide());
            Cancel_ButtonEx.onClick.Add(() => Hide());
            Ok_ButtonEx.onClick.Add(() =>
            {
                var accountName = Maill_InputField.text;
                var password = Pass_InputField.text;
                var passwordConfirm = passpass_InputField.text;
                var UserId = GameDocument.Instance.LoginManager.accountInfo.UserId;
                if (CommonTools.CheckMaillValid(accountName))
                {
                    if (password.Equals(passwordConfirm))
                    {
                        var code = CommonTools.CheckPasswordValid(password);
                        switch (code)
                        {
                            case 1: GameDocument.Instance.LoginManager.UpdateUserAccount(accountName, password, UserId); break;
                            case 2: TipsView.ShowTipsView(GameDocument.Instance.StrLib[406]); break; //长度错误
                            case 3: TipsView.ShowTipsView(GameDocument.Instance.StrLib[407]); break; //包含特殊字符
                        }
                    }
                    else
                    {
                        TipsView.ShowTipsView(GameDocument.Instance.StrLib[405]);
                    }
                }
                else
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[404]);
                }
            });
        }

        protected override void OnShow()
        {
            var loginManager = GameDocument.Instance.LoginManager;
            loginManager.updateUserAccount += LoginManager_updateUserAccount;
            Maill_InputField.text = string.Empty;
            passpass_InputField.text = string.Empty;
            Pass_InputField.text = string.Empty;

        }
        protected override void OnHide()
        {
            GameDocument.Instance.LoginManager.updateUserAccount -= LoginManager_updateUserAccount;
        }
        private void LoginManager_updateUserAccount()
        {
            Hide();
        }
    }

}

