using System;
using System.Threading.Tasks;
using GPCommon;
using LitJson;
using UnityEngine;

namespace GPPlatform
{
    public class HeishaChannel : BaseChannel
    {
        
        public override ChannelType Channel => ChannelType.Heisha;
        /// <summary>
        /// 已购未发货
        /// </summary>
        public const int StatusCode_Success_Owned = 10001;
        public const int StatusCode_Success = 10010;
        public const int StatusCode_Failed = 200;
        public const int StatusCode_Error = 300;
        
        public string AppId { set; get; } // 在外面设置
        public string AppKey { set; get; } // 在外面设置
        private static AndroidJavaObject SDK_JO;
        public static void SetSDK()
        {
            var jc = new AndroidJavaClass(Application.identifier+".HeishaSDK");
            SDK_JO = jc.GetStatic<AndroidJavaObject>("instance");
        }

        public static void Call(string funcName, params object[] args)
        {
            if (SDK_JO == null)
            {
                return;
            }
            SDK_JO.Call(funcName,args);
        }
        public override async Task<Tuple<bool, string>> Init()
        {
            SetSDK();
            if (AppId.IsNullOrEmpty() || AppKey.IsNullOrEmpty())
                throw new Exception("set AppId && AppKey before use!");
            
            return await _Init(() =>
            {
                Call("init", SDKManager.GameObjectName, AppId, AppKey);
            });
        }

        public void AgreedUserAgreement()
        {
            Call("agreedUserAgreement");
        }
        
        public override async Task<AccountInfo> Login()
        {
            var waitUser = await WaitUserChoose();
            
            var sdkResult = await _Login(() => { Call("login"); });
            if (sdkResult.Item1)
            {
                JsonData json = JsonMapper.ToObject(sdkResult.Item2);
                string uid = (string)json["uid"];
                string session = (string)json["session"];
                string nick = (string)json["nickname"];
                return new AccountInfo()
                {
                    Token = session,
                    UserId = uid
                };
            }

            return null;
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
                    Debug.Log("HEISHA sdk init success");
                    t.TrySetResult(new Tuple<bool, string>(true, ""));
                }
                else
                {
                    Debug.Log("HEISHA sdk init failed " + ret);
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
        
        public override async Task<bool> Pay(params string[] paramList)
        {
            if (paramList.Length > 0)
            {
                var signJsonStr = paramList[0];
                return await _Pay(() => { Call("pay",signJsonStr); });
            }
            else
            {
                return false;
            }
        }
        
        public override void OnPayCallback(string ret)
        {
            JsonData json = JsonMapper.ToObject(ret);
            int code = (int)json["code"];
            // String data = (string) json["data"];
            _OnPay((t) =>
            {
                if (code == StatusCode_Success)
                {
                    // JsonData dataJson = JsonMapper.ToObject(data);
                    // PayInAppPurchaseData = (string) dataJson["inAppPurchaseData"];
                    // PayInAppDataSignature = (string) dataJson["inAppDataSignature"];
                    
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
    }
}