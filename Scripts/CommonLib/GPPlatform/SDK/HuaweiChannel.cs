using System;
using System.Threading.Tasks;
using LitJson;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace GPPlatform
{
    public class HuaweiChannel : BaseChannel
    {
        /// <summary>
        /// 已购未发货
        /// </summary>
        public const int StatusCode_Success_Owned = 10001;
        public const int StatusCode_Success = 10010;
        public const int StatusCode_Failed = 200;
        public const int StatusCode_Error = 300;

        // public const string CALLBACKTYPE_INIT = "init"; //初始化
        // public const string CALLBACKTYPE_PAY = "pay";  //支付
        // public const string CALLBACKTYPE_SDKTYPE = "sdkType"; //获取sdktype
        // public const string CALLBACKTYPE_CHANNELID = "channelId"; //获取渠道id
        // public const string CALLBACKTYPE_FINGERPRINT = "fingerprint"; //获取设备指纹
        // public const string CALLBACKTYPE_ISLOGIN = "isLogin";  //获取是否登录
        // public const string CALLBACKTYPE_LOGIN = "login";  //登录
        // public const string CALLBACKTYPE_LOGOUT = "logout";  //登出
        // public const string CALLBACKTYPE_GETUSERINFO = "getUserInfo";  //获取用户信息
        // public const string CALLBACKTYPE_ACCOUNTPROTECT = "accountProtect"; //账号保护
        // public const string CALLBACKTYPE_AGREEMENTWITHLICENCE = "agreementWithLicence"; //用户协议
        // public const string CALLBACKTYPE_AGREEMENTWITHPRIVACY = "agreementWithPrivacy"; //隐私政策
        // public const string CALLBACKTYPE_GEETESTVIEW = "geetestView"; //人机验证
        // public const string CALLBACKTYPE_ACCOUNTINVALID = "AccountInvalid"; //账号异常
        // public const string CALLBACKTYPE_ISREALNAMEAUTH = "isRealNameAuth"; //获取是否还没
        // public const string CALLBACKTYPE_EXIT = "exit"; //退出
        // public const string CALLBACKTYPE_QUIT = "quit"; //退出游戏杀死进程的那种
        
        public override ChannelType Channel => ChannelType.Huawei;
        public string uid;
        public string nickName;
        public string PayInAppPurchaseData { private set; get; }
        public string PayInAppDataSignature {private set; get;}
        private static AndroidJavaObject HUAWEI_JO;
        public static void SetHuaweiSDK()
        {
            var jc = new AndroidJavaClass(Application.identifier+".HuaweiSDK");
            HUAWEI_JO = jc.GetStatic<AndroidJavaObject>("instance");
        }

        public static void Call(string funcName, params object[] args)
        {
            if (HUAWEI_JO == null)
            {
                return;
            }
            HUAWEI_JO.Call(funcName,args);
        }
        public override async Task<Tuple<bool, string>> Init()
        {
            Debug.Log("HuaweiChannel::init");
            SetHuaweiSDK();
            return await _Init(() =>
            {
                Call("init", SDKManager.GameObjectName);
            });
        }

        public override async Task<AccountInfo> Login()
        {
            var waitUser = await WaitUserChoose();
            
            var sdkResult = await _Login(() => { Call("login"); });
            if (sdkResult.Item1)
            {
                JsonData json = JsonMapper.ToObject(sdkResult.Item2);
                uid = (string)json["uid"];
                string token = (string)json["token"];
                nickName = (string)json["nickname"]; 
                return new AccountInfo()
                {
                    Token = token,
                    UserId = uid
                };
            }

            return null;
        }

        public override async Task<bool> Logout()
        {
            var result = await _Logout(() => { Call("logout"); });

            return result;
        }

        public override void DoQuite()
        {
            Call("exit");
        }

        public override void NotifyZone(NotifyZoneInfo data)
        {
            // Call("notifyZone", server_id, data.server_name, data.role_id, data.role_name);
        }

        public override void CreateRole(CommonSDKSubmitData data)
        {
            Call("createRole", data.PlayerName, data.UserId);
        }
        
        public override async Task<bool> Pay(params string[] paramList)
        {
            if (paramList.Length > 0)
            {
                var productId = paramList[0];
                var orderId = paramList[1];
                return await _Pay(() => { Call("pay",productId,orderId); });
            }
            else
            {
                return false;
            }
        }
        
        public override void OnInitCallback(string ret)
        {
            base.OnInitCallback(ret);
            JsonData json = JsonMapper.ToObject(ret);
            int code = (int)json["code"];
            JsonData data = json["data"];            
            _OnInit((t) =>
            {
                if (code == StatusCode_Success)
                {
                    Debug.Log("HUAWEI sdk init success");
                    t.TrySetResult(new Tuple<bool, string>(true, ""));
                }
                else
                {
                    Debug.Log("HUAWEI sdk init failed " + ret);
                    t.TrySetResult(new Tuple<bool, string>(false, ret));
                }
            });            
        }
        
        public override void OnLoginCallback(string ret)
        {
            JsonData json = JsonMapper.ToObject(ret);
            int code = (int)json["code"];
            String data = (string)json["data"];             
            _OnLogin((t) =>
            {
                if (code == StatusCode_Success)
                {
                    t.SetResult(new Tuple<bool, string>(true, data));
                }
                else
                {
                    t.SetResult(new Tuple<bool, string>(false, data));
                }
            });
        }
        
        public override void OnPayCallback(string ret)
        {
            JsonData json = JsonMapper.ToObject(ret);
            int code = (int)json["code"];
            String data = (string) json["data"];
            _OnPay((t) =>
            {
                if (code == StatusCode_Success)
                {
                    JsonData dataJson = JsonMapper.ToObject(data);
                    PayInAppPurchaseData = (string) dataJson["inAppPurchaseData"];
                    PayInAppDataSignature = (string) dataJson["inAppDataSignature"];
                    
                    Debug.Log("支付成功");
                    t.TrySetResult(true);
                }
                // else if (code == StatusCode_Success_Owned)
                // {
                //     
                // }
                else
                {
                    Debug.Log("支付失败" + ret);
                    t.TrySetResult(false);
                }
            });
        }
        public void DonePay(string channelPayInAppPurchaseData)
        {
            Call("consumePurchase",channelPayInAppPurchaseData);
        }
    }
}