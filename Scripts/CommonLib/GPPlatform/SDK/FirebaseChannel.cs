using System;
using System.Collections.Generic;
using System.Runtime.InteropServices; // UNITY_IOS
using System.Threading.Tasks;
using Facebook.Unity;
using GPCommon;
using PushSDK;
using UnityEngine;

namespace GPPlatform
{
  

    public enum FirebaseLoginApproach
    {
        Google,
        GameCenter,
        Facebook,
        AppleSign,
        HyzGuest
    }

    /// <summary>
    /// Google GameCenter Facebook登录 HYZ仅支持游客登录
    /// </summary>
    public class FirebaseChannel : BaseChannel
    {
#if UNITY_IOS
        /// <summary>
        /// 插件中的方法：OC插件初始化
        /// </summary>
        [DllImport("__Internal")]
        private static extern void _DoStartSetup(string messageObj);

        [DllImport("__Internal")]
        private static extern void _DoUnity_GameCenterUserVerify();

        [DllImport("__Internal")]
        private static extern void _GetSystemVersion();
#endif

        public static Action OnDoGuestAccountBind;

        private static ShareDialogMode _facebookDialogMode = ShareDialogMode.AUTOMATIC;

        private UserLoginApproach _userLoginApproach = UserLoginApproach.HyzGuest;
        private ChannelType _platformChannelType;

        public Action<Login.Output> OutAction;
        public Action NeedGameCenterAction;
        public Func<Task<int>> HyzBindGues;
        private SignInWithApple signInWithApple;
        private bool tokenSent;
    
        public override void PreCall()
        {
            FB.Init();
#if UNITY_IOS
            Debug.Log("Social.localUser.Authenticate(OnGameCenterInit)");
            // GameCenter验证必须提前调用一次，不然弹出GameCenter会很慢，导致审核失败
            //Social.localUser.Authenticate(OnGameCenterInit);
#endif
        }

        private string _googleIdToken;

        public override bool IsGuestAccount => _userLoginApproach == UserLoginApproach.HyzGuest;

        public override void DoGuestBind()
        {
            if (OnDoGuestAccountBind == null)
                throw new Exception("Set OnDoAccountBind before use!");

            OnDoGuestAccountBind();
        }

        public override async Task<Tuple<bool, string>> Init()
        {

#if UNITY_IOS && UNITY_EDITOR
             return new Tuple<bool, string>(true, string.Empty);
#endif
            string devicesToken = string.Empty;
            PushHelper.ChannelType channel = PushHelper.ChannelType.Google;

#if UNITY_IOS
            byte[] token = UnityEngine.iOS.NotificationServices.deviceToken;
            if (token != null)
            {
                devicesToken = System.BitConverter.ToString(token).Replace("-", "");
            }
            Debug.Log($"devicesToken=={devicesToken}token={token}");
            channel = PushHelper.ChannelType.iOS;
            // OC 插件初始化
            _DoStartSetup(SDKManager.GameObjectName);
                 signInWithApple = new SignInWithApple();
            _GetSystemVersion();
#endif

            // Firebase初始化
            bool isComplete = false;
            bool isSuccess = false;
            string failedInfo = "";
            FB.Mobile.SetAdvertiserTrackingEnabled(true);
#if Firebase
 Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
            {
                isComplete = true;

                var dependencyStatus = task.Result;
                if (dependencyStatus == Firebase.DependencyStatus.Available)
                {
                    isSuccess = true;

                    // Create and hold a reference to your FirebaseApp,
                    // where app is a Firebase.FirebaseApp property of your application class.
                    //   app = Firebase.FirebaseApp.DefaultInstance;

                    MainThreadSynchronizer.Dispatch(() => { Debug.Log($"Firebase:{dependencyStatus}"); });

                    // Set a flag here to indicate whether Firebase is ready to use by your app.

                    // Log an event with no parameters.
                    Firebase.Analytics.FirebaseAnalytics
                        .LogEvent(Firebase.Analytics.FirebaseAnalytics.EventLogin);
                }
                else
                {
                    isSuccess = false;

                    failedInfo = $"Could not resolve all Firebase dependencies: {dependencyStatus}";
                    MainThreadSynchronizer.Dispatch(() => { Debug.LogError(failedInfo); });

                    // Firebase Unity SDK is not safe to use here.
                }
            });
#endif

            // 等待Firebase和Facebook均初始化完成再进行下一步
            while (!isComplete || !FB.IsInitialized)
            {
                await Awaiters.NextFrame;
            }

            FB.ActivateApp();
            Debug.Log($"{FB.AppId}===={FB.ClientToken}");
#if UNITY_ANDROID && !UNITY_EDITOR
            var googleInitResult = await _Init(() =>
            {
                CurrentActivityObj.Call("initSDK", SDKManager.GameObjectName);
            });

            if (!googleInitResult.Item1)
                return googleInitResult;

            _googleIdToken = googleInitResult.Item2;
            var AndrodidevicesToken = SDKManager.GetAdvertisingID(true);
            PushSDK.PushHelper.Init(PlatformAPISetting.PushServerUrl, PlatformAPISetting.ClientId, PlatformAPISetting.ClientSecret, PlatformAPISetting.pushSvrVersion, PlatformAPISetting.Salt, PlatformAPISetting.Channel.ToString(), PlatformAPISetting.Platform, AndrodidevicesToken, PushHelper.ChannelType.Google);
#endif

            return new Tuple<bool, string>(isSuccess, failedInfo);
        }

        public override async Task<AccountInfo> Login()
        {

            _userLoginApproach = await WaitUserChoose();
            PlatformAPISetting.Channel = Channel; // 指定为用户选择的渠道，游客注册会传渠道

            switch (_userLoginApproach)
            {
                case UserLoginApproach.Google:
                    return await DoGoogleLogin();
                case UserLoginApproach.GameCenter:
                    return await DoGameCenterLogin();
                case UserLoginApproach.Facebook:
                    return await DoFacebookLogin();
                case UserLoginApproach.HyzGuest:
                    return await DoHyzGuestLogin();
                case UserLoginApproach.AppleSign:
                    return await DoSignInWithApple();
                default:
                    throw new NotSupportedException($"unknown login approach {_userLoginApproach}");
            }
        }

        public override void Update()
        {
            if (signInWithApple != null)
            {
                signInWithApple.Update();

            }
#if UNITY_IOS
        if (!tokenSent)
        { 
            byte[] token = UnityEngine.iOS.NotificationServices.deviceToken;
            if (token != null)
            {   
                string devicesToken = System.BitConverter.ToString(token).Replace("-","");
                tokenSent = true;
                PushSDK.PushHelper.Init(PlatformAPISetting.PushServerUrl, PlatformAPISetting.ClientId, PlatformAPISetting.ClientSecret, PlatformAPISetting.pushSvrVersion, PlatformAPISetting.Salt, PlatformAPISetting.Channel.ToString(), PlatformAPISetting.Platform, devicesToken, PushHelper.ChannelType.iOS);

            }
                Debug.Log($"{token}==={tokenSent}");
        }
#endif


        }

        public override void BindDevice(string userid, int serverIndex)
        {
#if !UNITY_EDITOR
            PushSDK.PushHelper.BindDevice(userid, serverIndex);
#endif
        }

#region Hyz Guest

        public void ClearHyzGuestInfo()
        {
            HyzGuestAccount = "";
            HyzGuestPass = "";
        }

        private string HyzGuestAccount
        {
            get { return PlayerPrefs.GetString("FirebaseChannel_HyzGuestAccount"); }
            set { PlayerPrefs.SetString("FirebaseChannel_HyzGuestAccount", value); }
        }

        private string HyzGuestPass
        {
            get { return PlayerPrefs.GetString("FirebaseChannel_HyzGuestPass"); }
            set { PlayerPrefs.SetString("FirebaseChannel_HyzGuestPass", value); }
        }

        private async Task<AccountInfo> DoHyzGuestLogin()
        {
            var ret = await HyzBindGues();
            //if (ret == 0)
            //{
            //    return null;
            //}

            if (HyzGuestAccount.IsNullOrEmpty() || HyzGuestPass.IsNullOrEmpty())
            {
                var registerResult = await PlatformInterface.TouristsRegister(SDKManager.SourceId, SystemInfo.deviceModel, SystemInfo.deviceUniqueIdentifier);

                if (!registerResult.IsSuccess())
                    return null;

                if (registerResult.newUser == 1)
                {
                    PlatformInterface.AppsflyerRegister(registerResult.userId, PlatformAPISetting.Channel.ToString());
                }
                HyzGuestAccount = registerResult.passportId;
                HyzGuestPass = registerResult.password;
            }

            var accountInfo = new AccountInfo
            {
                Account = HyzGuestAccount,
                PassWord = HyzGuestPass,
            };

            var result = await PlatformInterface.Login(accountInfo.Account, accountInfo.PassWord, null, null, null);
            OutAction(result);

            if (result.IsSuccess())
            {
                accountInfo.UserId = result.userId;
                accountInfo.Token = result.token;
                accountInfo.Telephone = result.phone;
                accountInfo.BindIDNumber = result.idCard;
                accountInfo.RealName = result.realName;
                accountInfo.Certification = result.certification;
                return accountInfo;
            }

            if (result.RetCode == 201) // Passport does not exist, maybe server had cleared data
            {
                ClearHyzGuestInfo();
            }

            return null;
        }

#endregion

#region Facebook

        private bool _facebookLoginComplete;

        public async Task<AccountInfo> DoFacebookLogin()
        {
            if (FB.IsLoggedIn)
            {
                return FacebookAccountInfo();
            }

            _facebookLoginComplete = false;
            FB.LogInWithReadPermissions(new List<string>() { "public_profile", "email" },
                this.OnFacebookLogin);

            while (!_facebookLoginComplete)
            {
                await Awaiters.NextFrame;
            }

            return FB.IsLoggedIn ? FacebookAccountInfo() : null;
        }

        public void OnFacebookLogin(IResult result)
        {
            _facebookLoginComplete = true;

            if (result == null)
            {
                Debug.Log("OnFacebookLogin:Null Response\n");
                return;
            }

            Debug.Log("OnFacebookLogin:" + result);
        }

        private AccountInfo FacebookAccountInfo()
        {
            return new AccountInfo()
            {
                UserId = AccessToken.CurrentAccessToken.UserId,
                Token = AccessToken.CurrentAccessToken.TokenString,
            };
        }

        //        private void OnInitFacebookComplete()
        //        {
        //            FB.Mobile.ShareDialogMode = _facebookDialogMode;
        //
        //            var logMessage = string.Format(
        //                "OnInitFacebookComplete IsLoggedIn='{0}' IsInitialized='{1}' CurrentAccessToken='{2}' ShareDialogMode='{3}'",
        //                FB.IsLoggedIn,
        //                FB.IsInitialized,
        //                AccessToken.CurrentAccessToken, _facebookDialogMode);
        //
        //            Debug.Log(logMessage);
        //        }
        //
        //        private void OnFacebookHideUnity(bool isGameShown)
        //        {
        //            Debug.Log("OnFacebookHideUnity: Is game shown: " + isGameShown);
        //        }



#region GameCenter

        public static Action OnGameCenterUserChanged;

        private bool _gameCenterIsAuthenticating;
        private string _currentUserId = null;
        private bool _gameCenterInitSuccess;

        private void OnGameCenterInit(bool success)
        {
            _gameCenterIsAuthenticating = false;
            _gameCenterInitSuccess = success;

            if (success)
            {
                var userInfo =
                    $"OnGameCenterInit: Username: {Social.localUser.userName}\nUser ID: {Social.localUser.id}\nIsUnderage: {Social.localUser.underage}";

                Debug.Log(userInfo);

                // 从后台弹出后切换账号，再切回，此回调也会触发
                if (!_currentUserId.IsNullOrEmpty() && Social.localUser.id != _currentUserId)
                {
                    Debug.Log("OnGameCenterInit::OnGameCenterUserChanged");

                    // 账号切换通知
                    OnGameCenterUserChanged?.Invoke();
                }

                _currentUserId = Social.localUser.id;
            }
            else
            {
                Debug.Log("OnGameCenterInit::Failed to authenticate");
            }
        }

        // GameCenter login, 先调用Unity的Authenticate, 然后通过oc插件获得token
        public async Task<AccountInfo> DoGameCenterLogin()
        {
            while (_gameCenterIsAuthenticating)
                await Awaiters.NextFrame;

            if (!_gameCenterInitSuccess)
            {
                NeedGameCenterAction();
                return null;
            }

#if UNITY_IOS
            var sdkResult = await _Login(() => { _DoUnity_GameCenterUserVerify();  });

            if (sdkResult.Item1)
            {
                return new AccountInfo()
                {
                    Token = sdkResult.Item2 // oc内负责组织好Token
                };
            }
#endif

            return null;
        }

#endregion


#region SignInWithApple 
        private bool _signInWithAppleComplete;
        private UserInfo appleUserInfo;
        private string error;
        public async Task<AccountInfo> DoSignInWithApple()
        {
            if (signInWithApple == null)
            {
                signInWithApple = new SignInWithApple();
            }
            Debug.Log("DoSignInWithApple");
            signInWithApple.Login(SignInWithAppleComplet);
            _signInWithAppleComplete = false;
            //while (!_signInWithAppleComplete)
            //{
            //    await Awaiters.NextFrame;
            //}
            await Awaiters.Until(() => _signInWithAppleComplete);
            Debug.Log("DoSignInWithApple Complete");
            if (string.IsNullOrEmpty(error))
            {
                return new AccountInfo() { Token = $"{appleUserInfo.userId},{appleUserInfo.authorizationCode},{appleUserInfo.idToken}" };
            }
            return null;
        }

        void SignInWithAppleComplet(SignInWithApple.CallbackArgs args)
        {
            _signInWithAppleComplete = true;
            error = args.error;
            Debug.Log(args.error);
            if (string.IsNullOrEmpty(args.error))
            {
                appleUserInfo = args.userInfo;
            }
        }
#endregion

#region Google

        public async Task<AccountInfo> DoGoogleLogin()
        {
            //谷歌token一个半小时会过期 不做判断
            // if (_googleIdToken.IsNullOrEmpty())
            {
#if UNITY_ANDROID && !UNITY_EDITOR
            var googleInitResult = await _Init(() =>
            {
                CurrentActivityObj.Call("initSDK", SDKManager.GameObjectName);
            });

            if (!googleInitResult.Item1)
                return null;

            _googleIdToken = googleInitResult.Item2;
#endif
            }
            return new AccountInfo()
            {
                Token = _googleIdToken // google是idToken
            };
        }

#endregion


        public override async Task<bool> Logout()
        {
            switch (_userLoginApproach)
            {
                case UserLoginApproach.Google:
                case UserLoginApproach.GameCenter:
                case UserLoginApproach.HyzGuest:
                case UserLoginApproach.AppleSign:
                    break;
                case UserLoginApproach.Facebook:
                    FB.LogOut();
                    break;
                default:
                    throw new NotSupportedException($"unknown login approach {_userLoginApproach}");
            }

            return true;
        }

        public override void DoQuite()
        {
            // Ignore
        }

        public override void OnInitCallback(string ret)
        {
            _OnInit((t) =>
            {
                if (ret.Equals("-1"))
                {
                    t.SetResult(new Tuple<bool, string>(false, ret));
                }
                else
                {
                    t.SetResult(new Tuple<bool, string>(true, ret)); // google idtoken
                }
            });
        }

        public override void OnLoginCallback(string ret)
        {
            _OnLogin((t) =>
            {
                if (ret.Equals("-1"))
                {
                    t.SetResult(new Tuple<bool, string>(false, ret));
                }
                else
                {
                    t.SetResult(new Tuple<bool, string>(true, ret));
                }
            });
        }

        public override ChannelType Channel
        {
            get
            {
                switch (_userLoginApproach)
                {
                    case UserLoginApproach.Facebook:
                        return ChannelType.Facebook;
                    case UserLoginApproach.Google:
                        return ChannelType.Google;
                    case UserLoginApproach.GameCenter:
                        return ChannelType.Apple;
                    case UserLoginApproach.HyzGuest:
                        return ChannelType.Hyz;
                    case UserLoginApproach.AppleSign:
                        return ChannelType.AppleSign;
                    default:
                        throw new NotSupportedException($"unknown login approach {_userLoginApproach}");
                }
            }
        }
    }
#endregion
}