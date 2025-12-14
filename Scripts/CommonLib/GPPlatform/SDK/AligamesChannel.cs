using System;
using System.Threading.Tasks;
using UnityEngine;

namespace GPPlatform
{
    public class AligamesChannel : BaseChannel
    {
        public static int AliGameId = 0; // 在外面设置

        public override ChannelType Channel => ChannelType.Ali;

        public override async Task<Tuple<bool, string>> Init()
        {
            if (AliGameId == 0)
                throw new Exception("set game id before use!");

            StaticCallJavaClass = "cn.uc.gamesdk.unity3d.UCGameSdk";
            Debug.Log("AligamesChannel::Init");
            return await _Init(() =>
            {
                StaticCall("initSDK", false,
                    SDKManager.GameObjectName, AliGameId, true, true, 1);
            });
        }

        public override async Task<AccountInfo> Login()
        {
            var sdkResult = await _Login(() => { StaticCall("login"); });
            if (sdkResult.Item1)
            {
                return new AccountInfo()
                {
                    Token = sdkResult.Item2 // 九游直接返回的是token
                };
            }

            return null;
        }

        public override async Task<bool> Pay(params string[] paramList)
        {
            return await _Pay(() => { StaticCall("pay", paramList[0], paramList[1], paramList[2], paramList[3], paramList[4], paramList[5], paramList[6]); });
        }

        public override async Task<bool> Logout()
        {
            var result = await _Logout(() => { StaticCall("logout"); });

            return result;
        }

        public override void DoQuite()
        {
            StaticCall("exitSDK");
        }

        public override void OnInitCallback(string ret)
        {
            _OnInit((t) =>
            {
                if (ret.Equals("0"))
                {
                    Debug.Log("sdk初始化成功");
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
                if (!ret.Equals("-1"))
                {
                    t.SetResult(new Tuple<bool, string>(true, ret)); // 九游登陆成功返回sid
                }
                else
                {
                    t.SetResult(new Tuple<bool, string>(false, ret));
                }
            });
        }

        public override void OnLogoutCallback(string ret)
        {
            _OnLogout((t) =>
            {
                if (ret.Equals("0"))
                {
                    t.SetResult(true);
                }
                else
                {
                    t.SetResult(false);
                }
            });
        }

        public override void SubmitSDKData(CommonSDKSubmitData data)
        {
            StaticCall("submitRoleData", data.ServerId, data.ServerName, data.UserId, data.PlayerName,
                (long) data.PlayerLevel,
                data.PlayerCreateTimestampInMilli / 1000L); // Milli - > Sec
        }

        public void OnAligameSdkCallback(string calltype, string json)
        {
            if(calltype == "onCreateOrderSucc")
            {
                //创建订单成功
            }
            else if(calltype == "onPayUserExit")
            {
                //退出支付界面(这里并没有是否支付成功的回调)
                _OnPay((t) =>
                {
                    t.SetResult(true);
                });
            }
        }
    }
}