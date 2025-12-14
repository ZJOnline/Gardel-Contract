using LitJson;
using System;
using System.Threading.Tasks;
using UnityEngine;

namespace GPPlatform
{
    public class BilibiliChannel : BaseChannel
    {
        public const int StatusCode_Success = 10010;
        public const int StatusCode_Failed = 200;
        public const int StatusCode_Error = 300;

        public const string CALLBACKTYPE_INIT = "init"; //初始化
        public const string CALLBACKTYPE_PAY = "pay";  //支付
        public const string CALLBACKTYPE_SDKTYPE = "sdkType"; //获取sdktype
        public const string CALLBACKTYPE_CHANNELID = "channelId"; //获取渠道id
        public const string CALLBACKTYPE_FINGERPRINT = "fingerprint"; //获取设备指纹
        public const string CALLBACKTYPE_ISLOGIN = "isLogin";  //获取是否登录
        public const string CALLBACKTYPE_LOGIN = "login";  //登录
        public const string CALLBACKTYPE_LOGOUT = "logout";  //登出
        public const string CALLBACKTYPE_GETUSERINFO = "getUserInfo";  //获取用户信息
        public const string CALLBACKTYPE_ACCOUNTPROTECT = "accountProtect"; //账号保护
        public const string CALLBACKTYPE_AGREEMENTWITHLICENCE = "agreementWithLicence"; //用户协议
        public const string CALLBACKTYPE_AGREEMENTWITHPRIVACY = "agreementWithPrivacy"; //隐私政策
        public const string CALLBACKTYPE_GEETESTVIEW = "geetestView"; //人机验证
        public const string CALLBACKTYPE_ACCOUNTINVALID = "AccountInvalid"; //账号异常
        public const string CALLBACKTYPE_ISREALNAMEAUTH = "isRealNameAuth"; //获取是否还没
        public const string CALLBACKTYPE_EXIT = "exit"; //退出
        public const string CALLBACKTYPE_QUIT = "quit"; //退出游戏杀死进程的那种

        public static string app_id = string.Empty; // 在外面设置
        public static string merchant_id = string.Empty;
        public static string server_id = string.Empty;
        public static string app_key = string.Empty;
        public override ChannelType Channel => ChannelType.Bilibili;

        public string uid;
        public string userName;
        bool is_initSucess = false;

        public event System.Action InvalidCallbackAction;
        public override async Task<Tuple<bool, string>> Init()
        {
            if (app_id == string.Empty ||
                merchant_id == string.Empty ||
                server_id == string.Empty ||
                app_key == string.Empty)
                throw new Exception("set game id before use!");

            StaticCallJavaClass = "com.oceanvista.g06.bilibili.GSCSdkCenter";
            Debug.Log("BilibiliChannel::init");
            return await _Init(() =>
            {
                StaticCall("init", SDKManager.GameObjectName, merchant_id, app_id, server_id, app_key);
            });
        }

        public override async Task<AccountInfo> Login()
        {
            var sdkResult = await _Login(() => { StaticCall("login"); });
            if (sdkResult.Item1)
            {
                JsonData json = JsonMapper.ToObject(sdkResult.Item2);
                uid = (string)json["uid"];
                string access_token = (string)json["access_token"];
                userName = (string)json["username"]; 
                return new AccountInfo()
                {
                    Token = access_token,
                    UserId = uid
                };
            }

            return null;
        }

        public override async Task<bool> Logout()
        {
            var result = await _Logout(() => { StaticCall("logout"); });

            return result;
        }

        public override void DoQuite()
        {
            StaticCall("exit");
        }

        public override void NotifyZone(NotifyZoneInfo data)
        {
            StaticCall("notifyZone", server_id, data.server_name, data.role_id, data.role_name);
        }

        public override void CreateRole(CommonSDKSubmitData data)
        {
            StaticCall("createRole", data.PlayerName, data.UserId);
        }

        /**
        * @param uid    用户的唯一标识(整型)
        * @param username 用户名或者email（唯一）
        * @param role  充值的角色信息
        * @param serverId 区服号
        * @param total_fee 充值金额
        * @param game_money 游戏币，需要用充值金额*充值比率
        * @param out_trade_no 充值订单号
        * @param subject  充值主题
        * @param body 充值描述
        * @param extension_info 附加信息，会在服务器异步回调中原样传回
        * @notify_url 异步通知地址
        * @order_sign 订单参数签名
        */
        public override async Task<bool> Pay(params string[] paramList)
        {
            if (paramList.Length == 12)
            {
                long.TryParse(paramList[0], out long uid);
                var username = paramList[1];
                var role = paramList[2];
                var serverId = paramList[3];
                int.TryParse(paramList[4], out int total_fee);
                int.TryParse(paramList[5], out int game_money);
                var out_trade_no = paramList[6];
                var subject = paramList[7];
                var body = paramList[8];
                var extension_info = paramList[9];
                var notify_url = paramList[10];
                var order_sign = paramList[11];
                return await _Pay(() => { StaticCall("pay", uid, username, role, serverId, total_fee, game_money, out_trade_no, subject, body, extension_info, notify_url, order_sign); });

            }
            else
            {
                return false;
            }
        }
        public void StartHeart()
        {
            StaticCall("start");
        }
        public void StopHeart()
        {
            StaticCall("stop");
        }
        public void OnGSCSdkCallback(string jsonstr)
        {
            Debug.Log("OnGSCSdkCallback message: jsonstr=" + jsonstr);
            JsonData json = JsonMapper.ToObject(jsonstr);
            string callbackType = (string)json["callbackType"];
            int code = (int)json["code"];
            JsonData data = json["data"];
            switch (callbackType)
            {
                case CALLBACKTYPE_INIT:
                    OnInitCallback(code, (string)data);
                    break;
                case CALLBACKTYPE_PAY:
                    OnPayCallback(code, (string)data);
                    break;
                case CALLBACKTYPE_SDKTYPE:
                    //OnSdkTypeCallback(code, (string)data);
                    break;
                case CALLBACKTYPE_CHANNELID:
                    //OnChannelIdCallback(code, (string)data);
                    break;
                case CALLBACKTYPE_FINGERPRINT:
                    //OnFingerPrintCallback(code, (string)data);
                    break;
                case CALLBACKTYPE_ISLOGIN:
                    //OnIsLoginCallback(code, data);
                    break;
                case CALLBACKTYPE_ISREALNAMEAUTH:
                    OnIsRealNameAuthCallback(code, data);
                    break;
                case CALLBACKTYPE_LOGIN:
                    OnLoginCallback(code, (string)data);
                    break;
                case CALLBACKTYPE_LOGOUT:
                    OnLogoutCallback(code, (string)data);
                    break;
                case CALLBACKTYPE_GETUSERINFO:
                    //OnGetUserInfoCallback(code, (string)data);
                    break;
                case CALLBACKTYPE_ACCOUNTPROTECT:
                    //OnAccountProtectCallback(code, (string)data);
                    break;
                case CALLBACKTYPE_AGREEMENTWITHLICENCE:
                    //OnAgreementWithLicenceCallback(code, (string)data);
                    break;
                case CALLBACKTYPE_AGREEMENTWITHPRIVACY:
                    //OnAgreementWithPrivacyCallback(code, (string)data);
                    break;
                case CALLBACKTYPE_GEETESTVIEW:
                    //OnGeetestViewCallback(code, (string)data);
                    break;
                case CALLBACKTYPE_ACCOUNTINVALID:
                    OnAccountInvalidCallback(code, (string)data);
                    break;
                case CALLBACKTYPE_EXIT:
                    OnExitCallback((string)data);
                    break;
                case CALLBACKTYPE_QUIT:
                    OnQuitCallback((string)data);
                    break;
                default:
                    return;
            }
        }

        private void OnAccountInvalidCallback(int code, string data)
        {
            //用户已失效
            if (is_initSucess)
                InvalidCallbackAction?.Invoke();
        }

        private void OnQuitCallback(string data)
        {
            Application.Quit();
        }

        public void OnExitCallback(string ret)
        {
            Application.Quit();
            StopHeart();
        }

        public void OnInitCallback(int code, string ret)
        {
            _OnInit((t) =>
            {
                if (code == StatusCode_Success)
                {
                    is_initSucess = true;
                    Debug.Log("sdk初始化成功");
                    t.TrySetResult(new Tuple<bool, string>(true, ""));
                }
                else
                {
                    is_initSucess = false;
                    Debug.Log("sdk初始化失败" + ret);
                    t.TrySetResult(new Tuple<bool, string>(false, ret));
                }
            });
        }

        public void OnLoginCallback(int code, string ret)
        {
            _OnLogin((t) =>
            {
                if (code == StatusCode_Success)
                {
                    t.SetResult(new Tuple<bool, string>(true, ret));
                }
                else
                {
                    t.SetResult(new Tuple<bool, string>(false, ret));
                }
            });
        }

        public void OnLogoutCallback(int code, string ret)
        {
            _OnLogout((t) =>
            {
                if (code == StatusCode_Success)
                {
                    t.SetResult(true);
                }
                else
                {
                    t.SetResult(false);
                }
            });
        }

        public void OnPayCallback(int code, string ret)
        {
            _OnPay((t) =>
            {
                if (code == StatusCode_Success)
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
        public void OnIsRealNameAuthCallback(int code, JsonData data)
        {
            //下面的用于demo,请改成自己的代码 
            Debug.Log("OnIsRealNameAuthCallback" + data);
            if (code == StatusCode_Success)
            {
                bool isRealName = (bool)data;
                //GSCSdkInterface.showToast("OnIsRealNameAuthCallback " + " isRealName: " + isRealName);
            }
            else
            {
                string message = (string)data;
                //GSCSdkInterface.showToast("OnIsRealNameAuthCallback " + " code: " + code + " message: +" + message);
            }
        }
    }
}