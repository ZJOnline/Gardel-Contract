using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ETModel;
using GPPlatform;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("Certification", EnumUIType.Window)]
    public partial class Certification : UIViewModelBase
    {
        private bool isPost;
        protected override void OnAwake()
        {
            Close_ButtonEx.onClick.Add(() => { Hide(); GameDocument.Instance.LoginManager.CancelBind = true; });
            Cancel_ButtonEx.onClick.Add(() => { Hide(); GameDocument.Instance.LoginManager.CancelBind = true; });
            Ok_ButtonEx.onClick.Add(() =>
            {
                string name = Name_InputField.text;
                string idCard = Id_InputField.text;
                if (string.IsNullOrEmpty(name))
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[331]);
                }
                else if (!(idCard.Length == 15 || idCard.Length == 18))
                {
                    TipsView.ShowTipsView(GameDocument.Instance.StrLib[332]);
                }
                else
                {
                    var login = GameDocument.Instance.LoginManager;
                    if (login != null)
                    {
                        login.BindCard(name, idCard, isPost);
                      
                    }
                    if (isPost == false)
                    {
                        Hide();
                    }
                }
            });
        }
        protected override void OnShow()
        {
            valueChange(string.Empty);
            GameDocument.Instance.LoginManager.CancelBind = false;
            GameDocument.Instance.LoginManager.OnbindidcardUpdate += Certification_OnbindidcardUpdate;
            Name_InputField.text = string.Empty;
            Id_InputField.text = string.Empty;

            Name_InputField.onValueChanged.Add(valueChange);
            Id_InputField.onValueChanged.Add(valueChange);
        }

        private void valueChange(string obj)
        {
            Ok_ButtonEx.interactable = Name_InputField.text.Length > 0 && Id_InputField.text.Length > 0;
        }

        protected override void OnClickMask()
        {
            return;
            //Hide(); GameDocument.Instance.LoginManager.CancelBind = true;
        }

        public void SetData(bool isPost)
        {
            this.isPost = isPost;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.LoginManager.OnbindidcardUpdate -= Certification_OnbindidcardUpdate;
        }
        private void Certification_OnbindidcardUpdate(bool success)
        {
            if (success)
            {
                Hide();
            }
        }
    }

}
