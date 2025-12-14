using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace GPPlatform
{
    public class DownjoyChannel : BaseChannel
    {
        public override async Task<Tuple<bool, string>> Init()
        {
            return await _Init(() =>
            {
                CurrentActivityObj.Call("initSDK", SDKManager.GameObjectName);
            });
        }

        public override async Task<AccountInfo> Login()
        {
            var sdkResult = await _Login(() => { CurrentActivityObj.Call("doLogin"); });

            if (sdkResult.Item1)
            {
                string[] strarray = sdkResult.Item2.Split('|');
                if (strarray.Length >= 4)
                {
                    string umid = strarray[0];
                    //string username = strarray[1];
                    //string nickname = strarray[2];
                    string token = strarray[3];
                    return new AccountInfo()
                    {
                        Token = token,
                        UserId = umid,
                    };
                }
            }
            return null;
        }

        public override async Task<bool> Logout()
        {
            var result = await _Logout(() =>
            {
                CurrentActivityObj.Call("doLogout");
            });
            return result;
        }

        public override async Task<bool> Pay(params string[] paramList)
        {
            return await _Pay(() =>
            {
                CurrentActivityObj.Call("recharge", paramList[0]);
            });
        }

        public override void SetServerID(string serverId)
        {
            base.SetServerID(serverId);
        }

        public override void DoQuite()
        {
            base.DoQuite();
        }

        public override void OnInitCallback(string ret)
        {
            _OnInit((t) =>
            {
                if (ret.Equals("-1"))
                {
                    Debug.Log("downjoy sdk初始化失败" + ret);
                    t.TrySetResult(new Tuple<bool, string>(false, ""));
                }
                else
                {
                    Debug.Log("downjoy sdk初始化成功");
                    t.TrySetResult(new Tuple<bool, string>(true, ret));
                }
            });
        }

        public override void OnPayCallback(string ret)
        {
            _OnPay((t) =>
            {
                if (ret.StartsWith("FAIL:"))
                {
                    Debug.Log("支付失败" + ret);
                    t.SetResult(false);
                }
                else if (ret.StartsWith("CANACL:"))
                {
                    Debug.Log("支付取消" + ret);
                    t.SetResult(false);
                }
                else
                {
                    Debug.Log("支付成功" + ret);
                    t.SetResult(true);
                }
            });
        }

        public override void OnLoginCallback(string ret)
        {
            _OnLogin((t) =>
            {
                if (ret.StartsWith("FAIL:"))
                {
                    t.SetResult(new Tuple<bool, string>(true, ret.Substring(5)));
                }
                else if (ret.StartsWith("CANCEL:"))
                {
                    t.SetResult(new Tuple<bool, string>(true, ret.Substring(7)));
                }
                else
                {
                    t.SetResult(new Tuple<bool, string>(true, ret));
                }
            });
        }

        public override void OnLogoutCallback(string ret)
        {
            _OnLogout((t) =>
            {
                if (ret == "true")
                {
                    t.SetResult(true);
                }
                else
                {
                    t.SetResult(false);
                }
            });
        }

        public override ChannelType Channel => ChannelType.Downjoy;
    }
}