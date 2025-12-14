using System;
using System.Threading.Tasks;
using UnityEngine;
using GPCommon;
using System.Runtime.InteropServices;
using System.Xml;


namespace GPPlatform
{
    public class AccountInfo
    {
        // 环游者渠道账号
        public string Account = "";
        // 环游者渠道密码
        public string PassWord = "";

        public string Token = "";

        public string UserId = "";

        public string RegCode = "";

        /// <summary> 当前绑定的手机号码 </summary>
        public string Telephone = "";

        /// <summary> 当前绑定的身份信息 </summary>
        public string BindIDNumber = "";

        /// <summary> 真实姓名 </summary>
        public string RealName = "";

        /// <summary> 是否绑定过手机 </summary>
        public bool IsBindedTelephone => !string.IsNullOrEmpty(Telephone);

        /// <summary> 是否绑定过身份信息 </summary>
        public bool IsBindedIDNumber => !string.IsNullOrEmpty(BindIDNumber);

        public bool Certification;

        /// <summary>
        /// 如果登陆服务器返回了userId或token，则以平台为准
        /// </summary>
        public void RefreshByAPIOutput(ServerList.Output output)
        {

            if (!output.IsSuccess())
                return;

            if (!output.userId.IsNullOrEmpty())
            {
                UserId = output.userId;
                Debug.Log("User id change to " + UserId);
            }

            if (!output.userToken.IsNullOrEmpty())
            {
                Token = output.userToken;
                Debug.Log("Token change to " + Token);
            }
        }
    }

    public class CommonSDKSubmitData
    {
        public string ServerId;
        public string ServerName;
        public string UserId;
        public string PlayerName;
        public int PlayerLevel;
        public long PlayerCreateTimestampInMilli;
    }

    /// <summary>
    /// 充值之前的需要的一些信息
    /// </summary>
    public class NotifyZoneInfo
    {
        public string server_id;
        public string server_name;
        public string role_id;
        public string role_name;
    }

    public class SDKManager : MonoBehaviour
    {
        public const string GameObjectName = "SDKManager";
        private static readonly string xmlPath = Application.dataPath + "AndroidManifest.xml";

        public static AccountInfo AccountInfo { get; private set; }

        private static SDKManager _instance;

        static Timer timer;

        public static Action<bool> WaitAction;

        public static Action MessageAction;

        public static bool isWait;
        public static bool isWaitLogin;
        public static bool isSupportSignInWithApple;
        //Support for Apple Sign in iOS 13
        private const int SignInWithAppleiOSVersion = 13;

        public static int SourceId;
#if Firebase
        private static AppsFlyerObjectScript appsFlyerObject;
#endif
        /// <summary>
        /// 某些渠道，比如GameCenter，需要在最早的时机初始化
        /// </summary>
        public static void PreCall()
        {

#if UNITY_ANDROID && !UNITY_EDITOR
            using (AndroidJavaClass jpushClass = new AndroidJavaClass("com.plugins.PluginsBridge"))
            {
                if (jpushClass != null)
                {
                    AndroidJavaObject _plugin = jpushClass.CallStatic<AndroidJavaObject>("getInstance");
                    if (_plugin != null)
                    {
                        string sourceId = _plugin.CallStatic<string>("getMetaData", "sourceId");
                        if (!string.IsNullOrEmpty(sourceId))
                        {
                            int.TryParse(sourceId, out SourceId);
                        }
                    }
                }
            }
#endif
            Debug.Log($"SDKManager::PreCall====>{SourceId}");
            SDKChannel.PreCall();
        }

        /// <summary>
        /// 获取iOS获取idfa android 获取advertising_id
        /// </summary>
        /// <returns></returns>
        public static string GetAdvertisingID(bool isAnroid)
        {
            string _strAdvertisingID = string.Empty;
            if (string.IsNullOrEmpty(_strAdvertisingID))
            {
                _strAdvertisingID = string.Empty;
#if UNITY_ANDROID
                try
                {
                    if (isAnroid)
                    {
                        using (AndroidJavaClass up = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                        {
                            using (AndroidJavaObject currentActivity = up.GetStatic<AndroidJavaObject>("currentActivity"))
                            {
                                using (AndroidJavaClass client = new AndroidJavaClass("com.google.android.gms.ads.identifier.AdvertisingIdClient"))
                                {
                                    using (AndroidJavaObject adInfo = client.CallStatic<AndroidJavaObject>("getAdvertisingIdInfo", currentActivity))
                                    {
                                        if (adInfo != null)
                                        {
                                            _strAdvertisingID = adInfo.Call<string>("getId");
                                            if (string.IsNullOrEmpty(_strAdvertisingID))
                                                _strAdvertisingID = string.Empty;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch (System.Exception e)
                {

                }
#elif UNITY_IOS
                if(isAnroid == false)
                {
                    if (UnityEngine.iOS.Device.advertisingTrackingEnabled)
                    {
                    _strAdvertisingID = UnityEngine.iOS.Device.advertisingIdentifier;
                    }
                     else
                    {
                    _strAdvertisingID = string.Empty;
                    }
                }
#endif

            }
            return _strAdvertisingID;
        }

        public static string GetAndroidId()
        {
            string androidId = string.Empty;
#if UNITY_ANDROID && !UNITY_EDITOR
            var CurrentActivityObj = AndroidNativeUtils.GetCurrentActivity();
            Debug.Log("00000");
            androidId = CurrentActivityObj.Call<string>("androidId");
            Debug.Log($"androidId:{androidId}");
#endif
            return androidId;
        }

        public static string GetOAID()
        {
            string getOaid = string.Empty;
#if UNITY_ANDROID && !UNITY_EDITOR
            var CurrentActivityObj = AndroidNativeUtils.GetCurrentActivity();
            Debug.Log("33333");
            getOaid= CurrentActivityObj.CallStatic<string>("getOaid");
            Debug.Log($"GetOAID:{getOaid}");
#endif
            return getOaid;
        }

        public static string GetAndroidIMEI()
        {
            string DeviceIMEI = string.Empty;
#if UNITY_ANDROID && !UNITY_EDITOR
            var CurrentActivityObj = AndroidNativeUtils.GetCurrentActivity();
            Debug.Log("11111");
            DeviceIMEI = CurrentActivityObj.Call<string>("getIMEIDeviceId");
            Debug.Log($"GetDeviceIMEI:{DeviceIMEI}");
#endif
            return DeviceIMEI;
        }

        public static string GetUserAgent() 
        {
            string GetUserAgent = string.Empty;
#if UNITY_ANDROID && !UNITY_EDITOR
            var CurrentActivityObj = AndroidNativeUtils.GetCurrentActivity();
            Debug.Log("4444");
            GetUserAgent = CurrentActivityObj.Call<string>("GetUserAgent");
            Debug.Log($"GetUserAgent:{GetUserAgent}");
#endif
            return GetUserAgent;

            

        }

        //public static string setScreen(bool isvertical)
        //{
        //    string androidId = string.Empty;
        //    var CurrentActivityObj = AndroidNativeUtils.GetCurrentActivity();
        //    CurrentActivityObj.Call("setScreen", isvertical);
        //    return androidId;
        //}


        public static string GetAppsflyerId()
        {
#if Firebase
            return AppsFlyerSDK.AppsFlyer.getAppsFlyerId();
#endif
            return string.Empty;
        }
        /// <summary>
        /// 推送绑定设备
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="serverIndex"></param>
        public static void BindDevice(string userId, int serverIndex)
        {
            SDKChannel.BindDevice(userId, serverIndex);
        }
        public static void SetServerID(string serverId)
        {
            SDKChannel.SetServerID(serverId);
        }
        public static async Task<Tuple<bool, string>> Init()
        {
            if (_instance != null)
                return new Tuple<bool, string>(true, "");

            var go = new GameObject(GameObjectName);
            _instance = go.AddComponent<SDKManager>();
            DontDestroyOnLoad(go);

            var result = await SDKChannel.Init();
            if (result.Item1)
            {
                PlatformAPISetting.Channel = SDKChannel.Channel;
            }

            return result;
        }




        public static async Task Login(bool isSwitch = false)
        {
            Debug.Log("SDKManager::Login");

            await Logout();
            timer = null;
            isWait = false;
            isWaitLogin = false;
            while (AccountInfo == null)
            {
                isWaitLogin = true;
                Debug.Log("SDKManager::_Login");
                AccountInfo = await SDKChannel.Login();
                //if (SDKChannel.Channel == ChannelType.Hyz)
                //{
                //    if (isSwitch == false)
                //    {
                //        if (isWait == false)
                //        {
                //            WaitAction?.Invoke(AccountInfo == null);
                //        }
                //        if (AccountInfo == null)
                //        {
                //            if (timer == null && isWait == false)
                //            {
                //                timer = Timer.DelayAction(10, () =>
                //                {
                //                    isWait = true;
                //                    MessageAction?.Invoke();
                //                    timer.TryKill();
                //                    timer = null;
                //                });
                //            }
                //        }
                //        else
                //        {
                //            timer.TryKill();
                //        }
                //        await Awaiters.Until(() => !isWait);
                //    }
                //}
            }
            isWaitLogin = false;
            PlatformAPISetting.Channel = SDKChannel.Channel;
        }
        public static async Task<bool> Pay(int rmb, string order, string productName)
        {
            Debug.Log("SDKManager::Pay");
            if (AccountInfo != null)
            {
                return await SDKChannel.Pay(rmb, order, productName);
            }
            return false;
        }

        public static async Task<bool> Pay(params string[] paramList)
        {
            Debug.Log("SDKManager::Pay params");
            if (AccountInfo != null)
            {
                return await SDKChannel.Pay(paramList);
            }
            return false;
        }


        public static async Task Logout()
        {
            Debug.Log("SDKManager::Logout");

            if (AccountInfo != null)
            {
                var b = false;
                do
                {
                    Debug.Log("SDKManager::_Logout");
                    b = await SDKChannel.Logout();
                } while (!b);

                AccountInfo = null;
            }
        }

        public static void SubmitSDKData(CommonSDKSubmitData data)
        {
            Debug.Log("SDKManager::SubmitSDKData");
            SDKChannel.SubmitSDKData(data);
        }

        public static void NotifyZoneInfo(NotifyZoneInfo notifyZoneInfo)
        {
            Debug.Log("SDKManager::NotifyZoneInfo");
            SDKChannel.NotifyZone(notifyZoneInfo);
        }

        public static void CreateRole(CommonSDKSubmitData data)
        {
            Debug.Log("SDKManager::CreateRole");
            SDKChannel.CreateRole(data);
        }

        /// <summary>
        /// 为什么写这个方法是因为安卓微信 支付宝登录 的时候调到微信 支付宝界面的时候 用户切出去了 
        /// 这个时候 登录 支付 task 还在等待这个时候点击按钮无反应
        /// </summary>
        public static void OnFinishCallBack()
        {
            _instance.LoginCallback("-1");
            _instance.OnPayCallback("-1");
        }

#if Ali
        public static ISDKChannel SDKChannel = new AligamesChannel();
#elif Mi
        public static ISDKChannel SDKChannel = new MiChannel();
#elif Firebase
        public static ISDKChannel SDKChannel = new FirebaseChannel();
#elif M4399
        public static ISDKChannel SDKChannel = new M4399Channel();
#elif Bilibili
        public static ISDKChannel SDKChannel = new BilibiliChannel();
#elif YsSDK
        public static ISDKChannel SDKChannel = new YsChannel();
#elif Downjoy
        public static ISDKChannel SDKChannel = new DownjoyChannel();
#elif Huawei
        public static ISDKChannel SDKChannel = new HuaweiChannel();
#elif Xiaomi
        public static ISDKChannel SDKChannel = new XiaomiChannel();      
#elif Heisha
        public static ISDKChannel SDKChannel = new HeishaChannel();             
#elif Oppo
        public static ISDKChannel SDKChannel = new OppoChannel();
#elif Vivo
        public static ISDKChannel SDKChannel = new VivoChannel();
#else
        public static ISDKChannel SDKChannel = new HyzChannel();

#endif

        void Update()
        {
            if (Input.GetKey(KeyCode.Escape)) //响应Android 返回键
            {
                SDKChannel.DoQuite();
            }
            else
            {
                SDKChannel.Update();
            }

        }

#region SDK Callback

        /// <summary>
        /// sdk初始化
        /// </summary>
        /// <param name="ret">0表示初始化成功, firebase渠道 -1表示失败，其他表示idtoken</param>
        public void onInitCallBack(string ret)
        {
            Debug.Log($"SDKCallback:onInitCallBack {ret}");
            SDKChannel.OnInitCallback(ret);
        }

        /// <summary> 登陆回调 </summary>
        /// <param name="result">360返回-1表示用户取消登录 ali返回-1表示登陆失败 apple -1 表示失败</param>
        public void LoginCallback(string result)
        {
            Debug.Log($"SDKCallback:LoginCallback {result}");
            SDKChannel.OnLoginCallback(result);
        }

        /// <summary>
        /// 退出账号
        /// </summary>
        /// <param name="ret"></param>
        public void onLogoutCallBack(string ret)
        {
            Debug.Log($"SDKCallback:onLogoutCallBack {ret}");
            SDKChannel.OnLogoutCallback(ret);
        }

        public void OnPayCallback(string ret)
        {
            Debug.Log($"SDKCallback:OnPayCallback {ret}");
            SDKChannel.OnPayCallback(ret);
        }

        /// <summary>
        /// 退出游戏成功
        /// </summary>
        /// <param name="ret"></param>
        public void onExitSucc(string ret)
        {
            Debug.Log($"SDKCallback:onExitSucc {ret}");
            Application.Quit();
        }

        /// <summary>
        /// 退出游戏失败
        /// </summary>
        public void onExitCanceled(string ret)
        {
            Debug.Log($"SDKCallback:onExitCanceled {ret}");
        }

        /// <summary>
        /// 创建订单成功
        /// </summary>
        /// <param name="ret"></param>
        public void onCreateOrderSucc(string ret)
        {
            Debug.Log($"SDKCallback:onCreateOrderSucc {ret}");
        }

        /// <summary> 退出支付 </summary>
        /// <param name="ret"></param>
        public void onPayUserExit(string ret)
        {
            Debug.Log($"SDKCallback:onPayUserExit {ret}");
        }

        /// <summary>
        /// 获取苹果操作系统版本回调
        /// </summary>
        /// <param name="Version"></param>
        public void OnVersionBack(string Version)
        {
            int iOSVersion = 0;
            var versions = Version.Split('.');
            if (versions.Length > 0)
            {
                int.TryParse(versions[0], out iOSVersion);
                isSupportSignInWithApple = iOSVersion >= SignInWithAppleiOSVersion;
            }

            Debug.Log($"SDKCallback OnVersionBack{iOSVersion}");
        }

        /// <summary>
        /// Bilibili专有回调
        /// </summary>
        /// <param name="json"></param>
        public void OnGSCSdkCallback(string json)
        {
            Debug.Log($"OnGSCSdkCallback:{json}");
            if (SDKChannel is BilibiliChannel bilibiliChannel)
            {
                bilibiliChannel.OnGSCSdkCallback(json);
            }
            else if (SDKChannel is YsChannel ysChannel)
            {
                ysChannel.OnAndroidCallback(json);
            }

        }

        /// <summary>
        /// 九游专用回调
        /// </summary>
        public void OnAligameSdkCallback(string json)
        {
            Debug.Log($"OnAligameSdkCallback:{json}");
            if(SDKChannel is AligamesChannel aligamesChannel)
            {
                string[] array = json.Split('#');
                aligamesChannel.OnAligameSdkCallback(array[0], array[1]);
            }
        }

        /// <summary>
        /// Vivo补单回调
        /// </summary>
        /// <param name="orderNo"></param>
        public void OnVivoResendOrderCallback(string orders)
        {
            Debug.Log($"OnVivoResendOrderCallback:{orders}");
            if (SDKChannel is VivoChannel vivoChannel)
            {
                string[] array = orders.Split('|');
                vivoChannel.ResendOrder(array[0], array[1]);
            }
        }


        public void OnGetOAID(string oaid) 
        {
            Debug.Log($"OnGetOAID:{oaid}");
        }
#endregion
    }
}