using System;
using System.Threading.Tasks;
using GPCommon;
using UnityEngine;


namespace GPPlatform
{
   
    public class HyzLoginUserInput
    {
        public string Account = "";
        public string Pass = "";
    }

    public class HyzChannel : BaseChannel
    {
        public static Action OnDoGuestAccountBind;
        private UserLoginApproach _userLoginApproach = UserLoginApproach.HyzAccount;

        public SignInWithApple signInWithApple;

        public override bool IsGuestAccount =>
            TouristsRegisterExtension.IsTouristRegisterAccount(SDKManager.AccountInfo.Account);

        public Func<Task<HyzLoginUserInput>> StartHyzLogin;

        public Func<Task<HyzLoginUserInput>> StartHyzGuestLogin;

        public Action<Login.Output> ShowHyzLoginTip;
        public override void PreCall()
        {
        }

        public override async Task<Tuple<bool, string>> Init()
        {
            return new Tuple<bool, string>(true, "");
        }

        private ISDKUserApproach userApproach;
        public override async Task<AccountInfo> Login()
        {
      
            _userLoginApproach = await WaitUserChoose();
            //_userLoginApproach = await HyzLoginHandler.StartWaitChooseLogin();

             userApproach = BaseUserApproach.GetApproch(this, _userLoginApproach, _Init, _Login, _Logout);
            PlatformAPISetting.Channel = Channel;
            // 指定为用户选择的渠道，游客注册会传渠道
        
            return await userApproach.Login();
        }

        private async Task<AccountInfo> DoWeChatLogin()
        {
            OnLoginCallback("-1");
#if UNITY_ANDROID && !UNITY_EDITOR
                StaticCallJavaClass = "com.hyz.wechatlib.UnitybridgeAndroidWeChat";
                var ret = await _Init(() =>
                 {
                     StaticCall("U2A_RegistAppIDtoWX",
                           "wxc5adb2a1980e9b42", SDKManager.GameObjectName);
                 });
                if (ret.Item1)
                {
                    var loginRet = await _Login(() =>
                      {
                          StaticCall("U2A_Login", "snsapi_userinfo", "g06_wx_Login");
                      });
                    if (loginRet.Item1)
                    {
                        var tokenAndUid = loginRet.Item2.Split('@');
                        if (tokenAndUid.Length == 2)
                        {
                            return new AccountInfo() //
                            {
                                //UserId = tokenAndUid[0],//openId
                                UserId = string.Empty,
                                Token = tokenAndUid[1],//Code
                            };
                        }

                    }
                }
#endif
            return null;

        }
        private async Task<AccountInfo> DoAliPayLogin()
        {
            OnLoginCallback("-1");
            var result = await PlatformInterface.GetAlipayAuthInfo();
            if (result.IsSuccess())
            {

#if UNITY_ANDROID && !UNITY_EDITOR
                StaticCallJavaClass = "com.hyz.alilib.UnitybridgeAndroid";
                var ret = await _Init(() =>
                 {
                     StaticCall("initSDK",
                           SDKManager.GameObjectName);
                 });
                if (ret.Item1)
                {
                    var loginRet = await _Login(() =>
                      {
                          StaticCall("U2A_AppLoginUsingZFB", result.authInfo, true);
                      });
                    if (loginRet.Item1)
                    {
                        var tokenAndUid = loginRet.Item2.Split('@');
                        if (tokenAndUid.Length == 2)
                        {
                            return new AccountInfo() //
                            {
                                UserId = tokenAndUid[0],//getUserId
                                Token = tokenAndUid[1],//AuthCode
                            };
                        }

                    }
                }
#endif
            }
            return null;
        }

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


        private async Task<AccountInfo> DoHyzGuestLogin()
        {
            var userInput = await StartHyzLogin();

            if (userInput != null && !userInput.Account.IsNullOrEmpty() && !userInput.Pass.IsNullOrEmpty())
            {
                var accountInfo = new AccountInfo
                {
                    Account = userInput.Account,
                    PassWord = userInput.Pass,
                };
                var result = await PlatformInterface.Login(accountInfo.Account, accountInfo.PassWord, null, null, null);
                ShowHyzLoginTip.Invoke(result);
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
            }
            return null;
        }


        public override async Task<bool> Logout()
        {
            return true;
        }

        public override void DoGuestBind()
        {
            if (OnDoGuestAccountBind == null)
                throw new Exception("Set OnDoAccountBind before use!");

            OnDoGuestAccountBind();
        }

        public override void DoQuite()
        {
            // Ignore
        }

        public override void OnInitCallback(string ret)
        {
            _OnInit((t) =>
            {
                if (ret.Equals("0"))
                {
                    Debug.Log("Callback::sdk初始化成功");
                    t.TrySetResult(new Tuple<bool, string>(true, ""));
                }
                else
                {
                    Debug.Log("sdk初始化失败" + ret);
                    t.TrySetResult(new Tuple<bool, string>(false, ret));
                }
            });
        }

        public override void OnLoginCallback(string ret)
        {
            _OnLogin((t) =>
            {
                Debug.Log($"Callback::{ret}");
                if (!ret.Equals("-1"))
                {
                    t.SetResult(new Tuple<bool, string>(true, ret));
                }
                else
                {
                    t.SetResult(new Tuple<bool, string>(false, ret));
                }
            });
        }

        public override void OnLogoutCallback(string ret)
        {
            // Ignore
        }

        public override void SubmitSDKData(CommonSDKSubmitData data)
        {
            // Ignore
        }
        public override void CreateRole(CommonSDKSubmitData data)
        {
            // Ignore
        }
        public override void NotifyZone(NotifyZoneInfo data)
        {
            // Ignore
        }

        public override Task<bool> Pay(params string[] paramList)
        {
            throw new NotImplementedException();
        }

        public override async Task<bool> Pay(int RmbNum, string mark, string productName)
        {
            OnPayCallback("-1");
            if (productName.Equals("AliPay"))
            {
                StaticCallJavaClass = "com.hyz.alilib.UnitybridgeAndroid";
                var ret = await _Init(() =>
                {
                    StaticCall("initSDK",
                          SDKManager.GameObjectName);
                });
                if (ret.Item1)
                {
                    return await _Pay(() => { StaticCall("U2A_AppPayUsingZFB", mark); });
                }
                return false;
            }
            if (productName.Equals("WeChat"))
            {
                StaticCallJavaClass = "com.hyz.wechatlib.UnitybridgeAndroidWeChat";
                var ret = await _Init(() =>
                {
                    StaticCall("U2A_RegistAppIDtoWX",
                          "wxc5adb2a1980e9b42", SDKManager.GameObjectName);
                });
                if (ret.Item1)
                {
                    StaticCallJavaClass = "com.hyz.wechatlib.UnitybridgeAndroidWeChat";
                    return await _Pay(() => { StaticCall("U2A_AppPayUsingWX", mark); });
                }
            }
            return false;
        }

        public override void OnPayCallback(string ret)
        {
            PlatformAPISetting.Channel = Channel;
            _OnPay((t) =>
            {
                Debug.Log(ret);
                var retCode = ret.Split('|');
                if (retCode.Length == 2 && retCode[0] == "9000")
                {
                    Debug.Log("支付成功");
                    t.TrySetResult(true);
                }
                else
                {
                    Debug.Log("支付失败" + ret);
                    t.TrySetResult(false);
                }
            });
        }

        public override void SetServerID(string serverId)
        {

        }

        public override void Update()
        {
            //if (signInWithApple != null)
            //{
            //    signInWithApple.Update();
            //}
            if (userApproach is DoSignInWithAppleUserApproach  appleUserApproach )
            {
                appleUserApproach.Update();
            }
        }

        public override void BindDevice(string userId, int serverIndex = -1)
        {
            // Ignore
        }

        public override ChannelType Channel
        {
            get
            {
                switch (_userLoginApproach)
                {
                    case UserLoginApproach.WeChat:
                        return ChannelType.Wechat;
                    case UserLoginApproach.aliPay:
                        return ChannelType.Alipay;
                    case UserLoginApproach.HyzAccount:
                        return ChannelType.Hyz;
                    case UserLoginApproach.AppleSign:
                        return ChannelType.AppleSign;
                    case UserLoginApproach.HyzGuest:
                        return ChannelType.Hyz;
                    default:
                        throw new NotSupportedException($"unknown login approach {_userLoginApproach}");
                }
            }
        }
    }
}