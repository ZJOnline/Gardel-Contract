using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GPPlatform;
using GPCommon;
using ETModel;
namespace ETHotfix
{
    [UIViewModel("CorrectAccountView", EnumUIType.Window)]
    public partial class CorrectAccountView : UIViewModelBase
    {
        private int Temp;
        private GPPlatform.ChannelType OldchannelType;
        protected override void OnAwake()
        {
            Btn_Close.onClick.Add(() =>
            {
                Hide();
            });
            HyzGame_ButtonEx.onClick.Add(() => { GameDocument.Instance.UIManager.ShowUI<RegisterAccount>(); });
            facebookGame_ButtonEx.onClick.Add(() =>
                {
                    Login(UserLoginApproach.Facebook);
                });
            gameCenter_ButtonEx.onClick.Add(() =>
            {
                Login(UserLoginApproach.AppleSign);
            });
            googleGame_ButtonEx.onClick.Add(() =>
            {
                Login(UserLoginApproach.Google);
            });
        }

        private async void Login(UserLoginApproach channelType)
        {
            if (SDKManager.SDKChannel is FirebaseChannel firebaseChannel)
            {
                AccountInfo account = null;
                GPPlatform.ChannelType BindchannelType = GPPlatform.ChannelType.Hyz;
                switch (channelType)
                {
                    case UserLoginApproach.Google:
                        BindchannelType = GPPlatform.ChannelType.Google;
                        account =await firebaseChannel.DoGoogleLogin();
                        break;
                    case UserLoginApproach.AppleSign:
                        BindchannelType = GPPlatform.ChannelType.AppleSign;
                        account = await firebaseChannel.DoSignInWithApple();
                        break;
                    case UserLoginApproach.Facebook:
                        BindchannelType = GPPlatform.ChannelType.Facebook;
                        account = await firebaseChannel.DoFacebookLogin();
                        break;
                }
                if (account != null)
                {
                    GameDocument.Instance.LoginManager.TouristsBindAccount(GameDocument.Instance.LoginManager.accountInfo.UserId, BindchannelType.ToString(),
                     PlatformAPISetting.Platform, SDKManager.SourceId, account.UserId, account.Token, channelType);
                }
            }

        }

        private void LoginManager_updateUserAccount()
        {
            Hide();
        }

        protected override void OnShow()
        {
            HyzGame_ButtonEx.gameObject.SetActive(false);
            gameCenter_ButtonEx.gameObject.SetActive(Defines.iOSPlatform && SDKManager.isSupportSignInWithApple);
            googleGame_ButtonEx.gameObject.SetActive(!Defines.iOSPlatform);
            GameDocument.Instance.LoginManager.updateUserAccount += LoginManager_updateUserAccount;
        }

        protected override void OnHide()
        {
            GameDocument.Instance.LoginManager.updateUserAccount -= LoginManager_updateUserAccount;
        }
    }
}