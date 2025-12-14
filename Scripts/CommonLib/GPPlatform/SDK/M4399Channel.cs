using System;
using System.Threading.Tasks;
using GPCommon;
using UnityEngine;

namespace GPPlatform
{
    public interface IM4399LoginHandler
    {
        Task<int> StartM4399Login();


    }
    public class M4399Channel : BaseChannel
    {
        public static IM4399LoginHandler M4399LoginHandler;
        private UserLoginApproach _userLoginApproach;
        public static int GAME_KEY; // 在外面设置 126080
        public Action OnLogoutAction;
        public override async Task<Tuple<bool, string>> Init()
        {
            if (GAME_KEY == 0)
                throw new Exception("set game id before use!");

            return await _Init(() =>
            {
                CurrentActivityObj.Call("initSDK", GAME_KEY.ToString(), 0,0,false, SDKManager.GameObjectName);
            });
        }

        public override async Task<AccountInfo> Login()
        {
            //if (M4399LoginHandler == null)
            //    throw new Exception("Set M4399LoginHandler before use!");
            //_userLoginApproach = await M4399LoginHandler.StartM4399Login();

            //if (WaitUserChoose!=null)
            {
                _userLoginApproach =await WaitUserChoose();
            }
           
            if (_userLoginApproach!=0)
            {
                var sdkResult = await _Login(() => { CurrentActivityObj.Call("doLogin"); });

                if (sdkResult.Item1)
                {
                    var tokenAndUid = sdkResult.Item2.Split('@');
                    if (tokenAndUid.Length == 2)
                    {
                        return new AccountInfo() // 的是uid|state
                        {
                            Token = tokenAndUid[1],
                            UserId = tokenAndUid[0],
                        };
                    }
                    throw new Exception("M4399 sdk login return error: " + tokenAndUid);
                }
            }
            return null;
        }

        public override async Task<bool> Logout()
        {
            return true;
        }

        public override async Task<bool> Pay(int RmbNum, string mark, string productName)
        {
          return  await _Pay(() => { CurrentActivityObj.Call("recharge", RmbNum, mark, productName); });
        }

        public override void SetServerID(string serverId)
        {
            Debug.Log("SetServerID");
            CurrentActivityObj.Call("setServerID", serverId);
        }

      

        public override void DoQuite()
        {
            Debug.Log("doQuite");
            CurrentActivityObj.Call("doQuite");
        }

        public override void OnLogoutCallback(string ret)
        {
            OnLogoutAction?.Invoke();
        }


        public override void OnInitCallback(string ret)
        {
            _OnInit((t) =>
            {
                if (ret.Equals("-1"))
                {
                    Debug.Log("sdk初始化失败" + ret);
                    t.TrySetResult(new Tuple<bool, string>(false,""));
                }
                else
                {
                    Debug.Log("sdk初始化成功");
                    t.TrySetResult(new Tuple<bool, string>(true, ret));
                }
            });
        }

        public override void OnPayCallback(string ret)
        {
            _OnPay((t) =>
            {
                Debug.Log(ret);
                var retCode = ret.Split('|');
                if (retCode.Length==2&&retCode[0]=="1")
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

        public override void OnLoginCallback(string ret)
        {
            _OnLogin((t) =>
            {
                if (!ret.Equals("-1") && !ret.Equals("-2") && !ret.Equals("-3"))
                {
                    t.SetResult(new Tuple<bool, string>(true, ret));
                }
                else
                {
                    t.SetResult(new Tuple<bool, string>(false, ret)); // -1 登陆失败 -2 取消登录 -3 登录操作正在进行中
                }
            });
        }

        public override ChannelType Channel => ChannelType.M4399;
    }
}

