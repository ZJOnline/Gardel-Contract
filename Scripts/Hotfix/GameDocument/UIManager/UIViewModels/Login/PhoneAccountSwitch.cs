using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;

namespace ETHotfix
{
    [UIViewModel("PhoneAccountSwitch", EnumUIType.Window)]
    public partial class PhoneAccountSwitch : UIViewModelBase
    {
        protected override void OnAwake()
        {
            Btn_LoginOut_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.LoginManager.isAutoLogin = false;
                PlayerPrefsUtils.SetAaccount(string.Empty);
                PlayerPrefsUtils.SetPassWord(string.Empty);
                GameDocument.Instance.LoginManager.Reset();
                var view = GameDocument.Instance.UIManager.GetUIViewModel<LoginView>();
                if (view != null && view.UIState == EnumViewState.Shown)
                {
                    view.initView();
                }
                else
                {
                    GameDocument.Instance.LoginManager.isAutoLogin = false;
                    GameDocument.Instance.ResetToLoginview();
                    GameDocument.Instance.LoginManager.DisconnectGameServer();
                }
                Hide();

            });
            Btn_Modify_ButtonEx.onClick.Add(() =>
            {
                GameDocument.Instance.UIManager.ShowUI<ModifyPassword>();
            });

            Btn_Close.onClick.Add(Hide);
        }

        protected override void OnShow()
        {
            Phone_InputField.text = PlayerPrefsUtils.GetAaccount();
            Pass_InputField.text = PlayerPrefsUtils.GetPassWord();
        }
    }
}
