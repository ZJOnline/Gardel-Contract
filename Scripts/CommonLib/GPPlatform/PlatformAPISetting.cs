using UnityEngine;

namespace GPPlatform
{
    public enum ChannelType
    {
        Hyz,
        Qihoo,
        Ali,
        Xiaomi,
        Dangle,
        WeiQq,
        Google,
        Facebook,
        Apple,
        AppleSign,
        M4399,
        Bilibili,
        Alipay,
        Wechat,
        Ysdk_QQ,
        Ysdk_WX,
        Downjoy,
        Huawei,
        Heisha,
        Oppo,
        Vivo,
    }

    public class PlatformServerInfo
    {
        public string Url;
        public string Version;


        public PlatformServerInfo(string url, string version)
        {
            Url = url;
            Version = version;
        }

        public override string ToString()
        {
            return $"{Url} {Version}";
        }
    }

    public static class PlatformAPISetting
    {
        public static string ClientId;
        public static string ClientSecret;
        public static string ZoneName;
        public static PlatformServerInfo AccountServerInfo;
        public static PlatformServerInfo LoginServerInfo;
        public static PlatformServerInfo ServiceCenterServerIp;
        public static PlatformServerInfo AppsFlyerReportServerIp;
        public static PlatformServerInfo ChinaReportServerIp;
        public static string ServiceCenterServerH5Ip;
        public static string ServiceCenterServerH5HighServiceIp;
        public static PlatformServerInfo PayServerInfo;
        public static string PushServerUrl;
        
        public static ChannelType Channel = ChannelType.Hyz;
        public const int NetworkIssueRetCode = -1;
        public const int SuccessRetCode = 0;

      
#if UNITY_EDITOR
        public static readonly string AccountSvrVersion = "1.0.1";
#else   
        public static readonly string AccountSvrVersion = "2.0.2";
#endif

        public static readonly string LoginSvrVersion = "2.0.2";
        public static readonly string ServiceCenterSvrVersion = "1.0.2";
        public static readonly string PaySvrVersion = "1.0.0";
        public static readonly string pushSvrVersion = "2.0.2";

        public static float RequestTimeOutInSec = 10f;

        public static bool SpinRequestMode = false;
        public static float SpinRetryInterval = 1f;

        internal static readonly string Salt = "huanyouzhe";

        public static string NetworkType
        {
            get
            {
                switch (Application.internetReachability)
                {
                    case NetworkReachability.ReachableViaLocalAreaNetwork:
                        return "wifi";
                    case NetworkReachability.ReachableViaCarrierDataNetwork:
                        return "3G/4G";
                    default:
                        return "?";
                }
            }
        }

        public static string Platform
        {
            get
            {
#if UNITY_ANDROID
                return "Android";
#elif UNITY_IPHONE
                return "IOS";
#else
                return "EDITOR";
#endif
            }
        }
    }

    /// <summary>
    /// 不需要客户端解析文本，所以暂时没用
    /// </summary>
    public interface IPlatformServerRetCodeTranslator
    {
        string Translate(int retCode);
    }
}