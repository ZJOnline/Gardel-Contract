using System;
using System.Threading.Tasks;
using GPCommon;
using UnityEngine;

namespace GPPlatform
{
    public enum UserLoginApproach
    {
        None = -1,
        WeChat = 1,
        aliPay,
        AppleSign,
        HyzAccount,
        Ysdk_QQ,
        Ysdk_WX,
        M4399,
        AliGame,
        Xiaomi,
        Facebook,
        Google,
        HyzGuest,
        GameCenter,
        Downjoy,
        Huawei,
        Heisha,
        Oppo,
        Vivo,
        
    }

    public class BaseChannel : ISDKChannel
    {
        private TaskCompletionSource<Tuple<bool, string>> _initTask;
        private TaskCompletionSource<Tuple<bool, string>> _loginTask;
        private TaskCompletionSource<bool> _logoutTask;
        private TaskCompletionSource<bool> _payTask;


        private AndroidJavaObject _jo;

        protected string StaticCallJavaClass;

        public Func<Task<UserLoginApproach>> WaitUserChoose;

        protected AndroidJavaObject CurrentActivityObj => _jo ?? (_jo = AndroidNativeUtils.GetCurrentActivity());

        public virtual ChannelType Channel
        {
            get { throw new NotImplementedException(); }
        }

        public virtual bool IsGuestAccount => false;

  
        public virtual void PreCall()
        {
            
        }
        public virtual Task<Tuple<bool, string>> Init()
        {
            throw new NotImplementedException();
        }


        public virtual Task<AccountInfo> Login()
        {
            throw new NotImplementedException();
        }

        public virtual async Task<bool> Logout()
        {
            return true;
        }

        public virtual void DoGuestBind()
        {

        }

        public virtual void DoQuite()
        {

        }

        public virtual void BindDevice(string userid, int serverIndex)
        {

        }

        public virtual void Update()
        {

        }
        public virtual Task<bool> Pay(int RmbNum, string mark, string productName)
        {
            throw new NotImplementedException();

        }

        public virtual Task<bool> Pay(params string[] paramList)
        {
            throw new NotImplementedException();

        }


        public virtual void OnInitCallback(string ret)
        {
        }

        public virtual void OnLoginCallback(string ret)
        {
        }

        public virtual void OnLogoutCallback(string ret)
        {
        }

        public virtual void OnPayCallback(string ret)
        {

        }

        public virtual void SubmitSDKData(CommonSDKSubmitData data)
        {
        }

        public virtual void NotifyZone(NotifyZoneInfo data)
        {

        }

        public virtual void SetServerID(string serverId)
        {

        }
        public virtual void CreateRole(CommonSDKSubmitData data)
        {

        }
        protected void StaticCall(string funcName, params object[] args)
        {
            if (StaticCallJavaClass.IsNullOrEmpty())
                throw new Exception($"StaticCallJavaClass haven't set yet in {Channel}");

            AndroidNativeUtils.StaticCall(StaticCallJavaClass, funcName, args);
        }

        protected async Task<Tuple<bool, string>> _Init(Action action)
        {
            _initTask = new TaskCompletionSource<Tuple<bool, string>>();
            action();
            return await _initTask.Task;
        }

        protected async Task<Tuple<bool, string>> _Login(Action action)
        {
            _loginTask = new TaskCompletionSource<Tuple<bool, string>>();
            action();
            return await _loginTask.Task;
        }

        protected async Task<bool> _Pay(Action action)
        {
            _payTask = new TaskCompletionSource<bool>();
            action();
            return await _payTask.Task;
        }

        protected async Task<bool> _Logout(Action action)
        {
            _logoutTask = new TaskCompletionSource<bool>();
            action();
            return await _logoutTask.Task;
        }

        protected void _OnInit(Action<TaskCompletionSource<Tuple<bool, string>>> action)
        {
            if (_initTask == null)
                return;

            var t = _initTask;
            _initTask = null;

            action(t);
        }

        protected void _OnPay(Action<TaskCompletionSource<bool>> action)
        {
            if (_payTask == null)
                return;

            var t = _payTask;
            _payTask = null;

            action(t);
        }

        protected void _OnLogin(Action<TaskCompletionSource<Tuple<bool, string>>> action)
        {
            if (_loginTask == null)
                return;

            var t = _loginTask;
            _loginTask = null;

            action(t);
        }

        protected void _OnLogout(Action<TaskCompletionSource<bool>> action)
        {
            if (_logoutTask == null)
                return;

            var t = _logoutTask;
            _logoutTask = null;

            action(t);
        }

  
    }
}