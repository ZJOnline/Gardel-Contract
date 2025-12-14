using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;


namespace GPPlatform
{

    /// <summary>
    /// 应用宝
    /// </summary>
    public class YsChannel : BaseChannel
    {

        public string getAccessToken;
        public string open_id;
        public string getPayToken;
        public string pf;
        public string pf_key;

        private UserLoginApproach _userLoginApproach = UserLoginApproach.Ysdk_QQ;

        public Action AntiAddicBackOnLoginAction;
        public override void PreCall()
        {

        }

        public override async Task<Tuple<bool, string>> Init()
        {
#if !UNITY_EDITOR && UNITY_ANDROID
            return await _Init(() =>
            {
                CurrentActivityObj.Call("initSDK", SDKManager.GameObjectName);
            });
#else
            return new Tuple<bool, string>(true, "");
#endif
        
        }


        public override async Task<AccountInfo> Login()
        {
             _userLoginApproach = await WaitUserChoose();

            switch (_userLoginApproach)
            {
                case UserLoginApproach.Ysdk_QQ:
                    return await DoQQLogin();
                case UserLoginApproach.Ysdk_WX:
                    return await DoWeChatLogin();
                default:
                    throw new NotSupportedException($"unknown login approach {_userLoginApproach}");
            }
        }

        private async Task<AccountInfo> DoWeChatLogin()
        {
            var sdkResult = await _Login(() => { CurrentActivityObj.Call("LoginWX"); });

            if (sdkResult.Item1)
            {
                var tokenAndUid = sdkResult.Item2.Split('|');// getAccessToken| open_id|getPayToken|pf|pf_key
                if (tokenAndUid.Length == 5)
                {
                    getAccessToken = tokenAndUid[0];
                    open_id = tokenAndUid[1];
                    getPayToken = tokenAndUid[2];
                    pf = tokenAndUid[3];
                    pf_key = tokenAndUid[4];
                    return new AccountInfo() 
                    {
                        Token = tokenAndUid[0],
                        UserId = tokenAndUid[1],
                    };
                }
            }
            return null;
        }
        private async Task<AccountInfo> DoQQLogin()
        {
            var sdkResult = await _Login(() => { CurrentActivityObj.Call("LoginQQ"); });

            if (sdkResult.Item1)
            {
                var tokenAndUid = sdkResult.Item2.Split('|');// getAccessToken| open_id|getPayToken|pf|pf_key
                if (tokenAndUid.Length == 5)
                {
                    getAccessToken = tokenAndUid[0];
                    open_id = tokenAndUid[1];
                    getPayToken = tokenAndUid[2];
                    pf = tokenAndUid[3];
                    pf_key = tokenAndUid[4];
                    return new AccountInfo() 
                    {
                        Token = tokenAndUid[0],
                        UserId = tokenAndUid[1],
                    };
                }
            }
            return null;
        }


        public override Task<bool> Pay(int RmbNum, string mark, string productName)
        {
            return base.Pay(RmbNum, mark, productName);
        }

        public async override Task<bool> Pay(params string[] paramList)
        {
            return await _Pay(() => { CurrentActivityObj.Call("Pay", paramList); });

        }

        #region 回调
        public override void OnInitCallback(string ret)
        {
            _OnInit((t) =>
            {
                if (ret.Equals("-1"))
                {
                    Debug.Log("sdk初始化失败" + ret);
                    t.TrySetResult(new Tuple<bool, string>(false, ""));
                }
                else
                {
                    Debug.Log("sdk初始化成功");
                    t.TrySetResult(new Tuple<bool, string>(true, ret));
                }
            });
        }
        public override void OnLoginCallback(string ret)
        {
            _OnLogin((t) =>
            {
                if (!ret.Equals("-1") )
                {
                    t.SetResult(new Tuple<bool, string>(true, ret));
                }
                else
                {
                    t.SetResult(new Tuple<bool, string>(false, ret)); // -1 登陆失败 -2 取消登录 -3 登录操作正在进行中
                }
            });
        }

        
        public void  OnAndroidCallback(string ret) 
        {
            //-1的时候 防沉迷
            if (ret.Equals("-1"))
            {
                AntiAddicBackOnLoginAction?.Invoke();
            }
        }

        public override void OnPayCallback(string ret)
        {
            
        }
        #endregion


        public override ChannelType Channel
        {
            get
            {
                switch (_userLoginApproach)
                {
                    case UserLoginApproach.Ysdk_QQ:
                        return ChannelType.Ysdk_QQ;
                    case UserLoginApproach.Ysdk_WX:
                        return ChannelType.Ysdk_WX;
                    default:
                        throw new NotSupportedException($"unknown login approach {_userLoginApproach}");
                }

            }
        }

    }
}

