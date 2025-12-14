using GPCommon;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace GPPlatform
{
    public class BaseUserApproach : ISDKUserApproach
    {
        protected Func<Action, Task<Tuple<bool, string>>> _Init;
        protected Func<Action, Task<Tuple<bool, string>>> _Login;
        protected Func<Action, Task<bool>> _Logout;

        protected string StaticCallJavaClass;
        protected BaseChannel _BaseChannel;
        public static ISDKUserApproach GetApproch(BaseChannel baseChannel, UserLoginApproach userLoginApproach, Func<Action, Task<Tuple<bool, string>>> init, Func<Action, Task<Tuple<bool, string>>> login,
           Func<Action, Task<bool>> logout)
        {
          
            BaseUserApproach baseUser = null;
            switch (userLoginApproach)
            {
                case UserLoginApproach.WeChat:
                    baseUser = new DoWeChatUserApproach();
                    break;
                case UserLoginApproach.aliPay:
                    baseUser = new DoAliPayUserApproach();
                    break;
                case UserLoginApproach.AppleSign:
                    baseUser = new DoSignInWithAppleUserApproach();
                    break;
                case UserLoginApproach.HyzAccount:
                    baseUser = new DoHyzUserApproach();
                    break;
                case UserLoginApproach.HyzGuest:
                    baseUser = new DoHyzGuestApproach();
                    break;
                case UserLoginApproach.Ysdk_QQ:
                    break;
                case UserLoginApproach.Ysdk_WX:
                    break;
            }
            baseUser.SetInitFun(baseChannel,init, login, logout);
            return baseUser;
        }

        public void SetInitFun(BaseChannel baseChannel, Func<Action,Task<Tuple<bool, string>>> init, Func<Action, Task<Tuple<bool, string>>> login,
           Func<Action, Task<bool>> logout)
        {
            _BaseChannel = baseChannel;
            _Init = init;
            _Login = login;
            _Logout = logout;
        }

        public virtual Task<Tuple<bool, string>> Init()
        {
            throw new NotImplementedException();
        }

        public virtual Task<AccountInfo> Login()
        {
            throw new NotImplementedException();
        }

        public virtual Task<bool> Logout()
        {
            throw new NotImplementedException();
        }

        protected void StaticCall(string funcName, params object[] args)
        {
            if (StaticCallJavaClass.IsNullOrEmpty())
                throw new Exception($"StaticCallJavaClass haven't set yet");

            AndroidNativeUtils.StaticCall(StaticCallJavaClass, funcName, args);
        }
    }

}
