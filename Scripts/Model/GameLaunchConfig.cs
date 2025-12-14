using GameClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ETModel
{
    [Serializable]
    public struct GameLaunchConfig
    {
        private static readonly string CLIENTID = "8138959711";
        private static readonly string CLIENTSECRET = "4d7930ae9ad048fdafeed546b41de07c";

        private static readonly FieldInfo[] fields = typeof(GameLaunchConfig).GetFields(BindingFlags.Instance | BindingFlags.Public);

        public static Dictionary<string, GameLaunchConfig> PresistConfig = new Dictionary<string, GameLaunchConfig>();

        public static string EqualConfig(GameLaunchConfig config)
        {
            foreach (var conf in PresistConfig)
            {
                if (conf.Value.IsEqual(config))
                {
                    return conf.Key;
                }
            }

            return "自定义";
        }

        static GameLaunchConfig()
        {
            PresistConfig.Add("高航", new GameLaunchConfig
            {
                ConfigName = "高航",
                Language = EnumGameLanguage.Auto,
                GameServer = "192.168.0.52:10001",
                ZoneName = "国际区",
                LoginServerUrl = "http://192.168.0.201:8687",
                AccountServerUrl = "http://192.168.0.201:8989",
                ServiceCenterServerIp = "http://192.168.0.201:8788",
                PayCenterServerIp = "http://192.168.0.201:8781",
                FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
                ClientId = CLIENTID,
                ClientSecret = CLIENTSECRET
            });
            PresistConfig.Add("韩熙", new GameLaunchConfig
            {
                ConfigName = "韩熙",
                Language = EnumGameLanguage.Auto,
                GameServer = "192.168.0.171:10001",
                ZoneName = "国际区",
                LoginServerUrl = "http://192.168.0.201:8687",
                AccountServerUrl = "http://192.168.0.201:8989",
                ServiceCenterServerIp = "http://192.168.0.201:8788",
                PayCenterServerIp = "http://192.168.0.201:8781",
                FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
                ClientId = CLIENTID,
                ClientSecret = CLIENTSECRET
            });
            PresistConfig.Add("谢亚秋", new GameLaunchConfig
            {
                ConfigName = "谢亚秋",
                Language = EnumGameLanguage.Auto,
                GameServer = "192.168.0.109:10001",
                ZoneName = "国际区",
                LoginServerUrl = "http://192.168.0.201:8687",
                AccountServerUrl = "http://192.168.0.201:8989",
                ServiceCenterServerIp = "http://192.168.0.201:8788",
                PayCenterServerIp = "http://192.168.0.202:8781/",
                ChatSDKServerIp = "192.168.0.229:8082",
                FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
                ClientId = CLIENTID,
                ClientSecret = CLIENTSECRET,
            });
            PresistConfig.Add("罗雲", new GameLaunchConfig
            {
                ConfigName = "罗雲",
                Language = EnumGameLanguage.Auto,
                GameServer = "192.168.0.76:10001",
                ZoneName = "国际区",
                LoginServerUrl = "http://192.168.0.201:8687",
                AccountServerUrl = "http://192.168.0.201:8989",
                ServiceCenterServerIp = "http://192.168.0.201:8788",
                PayCenterServerIp = "http://192.168.0.202:8781/",
                ChatSDKServerIp = "192.168.0.229:8082",
                FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
                ClientId = CLIENTID,
                ClientSecret = CLIENTSECRET,
            });
            // 
            PresistConfig.Add("内网", new GameLaunchConfig
            {
                ConfigName = "内网",
                Language = EnumGameLanguage.Auto,
                GameServer = string.Empty,
                ZoneName = "国际区",
                LoginServerUrl = "http://192.168.0.201:8687",
                AccountServerUrl = "http://192.168.0.201:8989",
                ServiceCenterServerIp = "http://192.168.0.201:8788",
                ServiceCenterServerH5Ip = "http://192.168.0.201:8080/kfxt/index.html",
                PayCenterServerIp = "http://192.168.0.201:8781",
                ChatSDKServerIp = "192.168.0.229:8082",
                FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
                ClientId = CLIENTID,
                ClientSecret = CLIENTSECRET,
                PushServerUrl = "http://192.168.0.201:9597",
                AppsFlyerReportServerIp = "http://192.168.0.201:8821",
                ChinaReportServerIp = "http://192.168.0.201:8822",
            });

            // 外网测试充值 http://49.4.31.240:8781/
            PresistConfig.Add("北美分支稳定测试服", new GameLaunchConfig
            {
                ConfigName = "北美分支稳定测试服",
                Language = EnumGameLanguage.Auto,
                GameServer = string.Empty,
                ZoneName = "国际区",
                LoginServerUrl = "https://platform-test.huanyz.com/login",
                AccountServerUrl = "https://platform-test.huanyz.com/account",
                ServiceCenterServerIp = "https://platform-test.huanyz.com/feedback",
                ServiceCenterServerH5Ip = "https://platform-test.huanyz.com/feedback-client-h5/index.html",
                ServiceHighServiceIp = "https://platform-test.huanyz.com:8642/",
                PayCenterServerIp = "https://platform-test.huanyz.com/paycenter",
                PushServerUrl = "https://platform-test.huanyz.com/pushtrans",
                AppsFlyerReportServerIp = "https://platform-test.huanyz.com/appsflyer",
                ChatSDKServerIp = "platform-test.huanyz.com:8082",
                FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
                ClientId = "7198958917",
                ClientSecret = "21c0acb93d134fdcbced39cedf130d1e"
            });

            PresistConfig.Add("国内分支稳定测试服", new GameLaunchConfig
            {
                ConfigName = "国内分支稳定测试服",
                Language = EnumGameLanguage.Auto,
                GameServer = string.Empty,
                ZoneName = "中国区",
                LoginServerUrl = "https://platform-test.huanyz.com/login",
                AccountServerUrl = "https://platform-test.huanyz.com/account",
                ServiceCenterServerIp = "https://platform-test.huanyz.com/feedback",
                ServiceCenterServerH5Ip = "https://platform-test.huanyz.com/feedback-client-h5/index.html",
                ServiceHighServiceIp = "https://platform-test.huanyz.com:8642/",
                PayCenterServerIp = "https://platform-test.huanyz.com/paycenter",
                PushServerUrl = "https://platform-test.huanyz.com/pushtrans",
                AppsFlyerReportServerIp = "https://platform-test.huanyz.com/appsflyer",
                ChatSDKServerIp = "platform-test.huanyz.com:8082",
                FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
                ClientId = "1142636562",
                ClientSecret = "9e83444a592042bd800cc949f3d0b572"
            });

            PresistConfig.Add("外网开发测试", new GameLaunchConfig
            {
                ConfigName = "外网开发测试",
                Language = EnumGameLanguage.Auto,
                GameServer = string.Empty,
                ZoneName = "国际区",
                LoginServerUrl = "https://platform-test.huanyz.com/login",
                AccountServerUrl = "https://platform-test.huanyz.com/account",
                ServiceCenterServerIp = "https://platform-test.huanyz.com/feedback",
                ServiceCenterServerH5Ip = "https://platform-test.huanyz.com/feedback-client-h5/index.html",
                ServiceHighServiceIp = "https://platform-test.huanyz.com:8642/",
                PayCenterServerIp = "https://platform-test.huanyz.com/paycenter",
                PushServerUrl = "https://platform-test.huanyz.com/pushtrans",
                AppsFlyerReportServerIp = "https://platform-test.huanyz.com/appsflyer",
                ChinaReportServerIp = "https://platform-test.huanyz.com/advertising",
                ChatSDKServerIp = "platform-test.huanyz.com:8082",
                FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
                ClientId = "4162315231",
                ClientSecret = "b9a33ab957cb45fa94c21afbe79bb7fc"
            });
            PresistConfig.Add("商务发行", new GameLaunchConfig
            {
                ConfigName = "商务发行",
                Language = EnumGameLanguage.Auto,
                GameServer = string.Empty,
                ZoneName = "国际区",
                LoginServerUrl = "https://platform-test.huanyz.com/login",
                AccountServerUrl = "https://platform-test.huanyz.com/account",
                ServiceCenterServerIp = "https://platform-test.huanyz.com/feedback",
                ServiceCenterServerH5Ip = "https://platform-test.huanyz.com/feedback-client-h5/index.html",
                PayCenterServerIp = "https://platform-test.huanyz.com/paycenter",
                FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
                ClientId = "8138959711",
                ClientSecret = "4d7930ae9ad048fdafeed546b41de07c"
            });

            PresistConfig.Add("国内正式", new GameLaunchConfig
            {
                ConfigName = "国内正式",
                Language = EnumGameLanguage.SChinese,
                GameServer = string.Empty,
                ZoneName = "中国区",
                LoginServerUrl = "https://login.huanyz.com",
                AccountServerUrl = "https://account.huanyz.com",
                ServiceCenterServerIp = "https://feedback.huanyz.com",
                ServiceCenterServerH5Ip = "https://feedback-h5.huanyz.com/index.html",
                ServiceHighServiceIp = "https://customer-h5.huanyz.com/index.html",
                PayCenterServerIp = "https://pay.huanyz.com",
                PushServerUrl = "https://pushtrans.huanyz.com/",
                AppsFlyerReportServerIp = "https://appsflyer.huanyz.com/",
                ChinaReportServerIp = "https://advertising.huanyz.com/",
                ChatSDKServerIp = "im.huanyz.com:8082",
                FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
                ClientId = "1142636562",
                ClientSecret = "9e83444a592042bd800cc949f3d0b572",
                ExternalConfig = true
            });

            //PresistConfig.Add("版署服", new GameLaunchConfig
            //{
            //    ConfigName = "版署服",
            //    Language = EnumGameLanguage.Auto,
            //    GameServer = string.Empty,
            //    ZoneName = "国际区",
            //    LoginServerUrl = "http://49.4.31.240:8687",
            //    AccountServerUrl = "http://49.4.31.240:8989",
            //    ServiceCenterServerIp = "http://49.4.31.240:8788",
            //    ClientId = "4162315231",
            //    ClientSecret = "b9a33ab957cb45fa94c21afbe79bb7fc",
            //    PayCenterServerIp = "https://platform-test.huanyz.com/paycenter",
            //    ChatServerIp = "49.4.31.240:8823",
            //    FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
            //});
            PresistConfig.Add("新版署", new GameLaunchConfig
            {
                ConfigName = "新版署",
                Language = EnumGameLanguage.SChinese,
                GameServer = string.Empty,
                ZoneName = "国际区",
                LoginServerUrl = "https://cnplatform-banhao.huanyz.com/login",
                AccountServerUrl = "https://cnplatform-banhao.huanyz.com/account",
                ServiceCenterServerH5Ip = "https://cnplatform-banhao.huanyz.com/feedback-client-h5",
                ServiceCenterServerIp = "https://cnplatform-banhao.huanyz.com/feedback",
                ClientId = "3137813618",
                ClientSecret = "8ed4abb3c4cc4e83b81ba0c30cb050b3",
                PayCenterServerIp = "https://cnplatform-banhao.huanyz.com/paycenter",
                FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
            });

            PresistConfig.Add("策划专用", new GameLaunchConfig
            {
                ConfigName = "策划专用",
                Language = EnumGameLanguage.Auto,
                GameServer = "192.168.0.85:10001",
                ZoneName = "国际区",
                LoginServerUrl = "http://192.168.0.201:8687",
                AccountServerUrl = "http://192.168.0.201:8989",
                ServiceCenterServerIp = "http://192.168.0.201:8788",
                ServiceCenterServerH5Ip = "http://192.168.0.201:8080/kfxt/index.html",
                PayCenterServerIp = "http://192.168.0.201:8781",
                ChatSDKServerIp = "192.168.0.229:8082",
                FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
                ClientId = CLIENTID,
                ClientSecret = CLIENTSECRET,
                PushServerUrl = "http://192.168.0.201:9597",
                AppsFlyerReportServerIp = "http://192.168.0.201:8821",
            });

            PresistConfig.Add("美国正式", new GameLaunchConfig
            {
                ConfigName = "美国正式",
                Language = EnumGameLanguage.English,
                GameServer = string.Empty,
                ZoneName = "国际区",
                LoginServerUrl = "https://us-east-login.huanyz.com",
                AccountServerUrl = "https://us-east-account.huanyz.com",
                ServiceCenterServerIp = "https://us-east-feedback.huanyz.com",
                ServiceCenterServerH5Ip = "https://usfeedback-h5.huanyz.com/index.html",
                PayCenterServerIp = "https://us-east-pay.huanyz.com",
                PushServerUrl = "https://us-east-pushtrans.huanyz.com",
                AppsFlyerReportServerIp = "https://us-east-appsflyer.huanyz.com",
                ChatSDKServerIp = "us-east-im.huanyz.com:8082",
                FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
                ClientId = "6109363944",
                ClientSecret = "1ea0ad81653b4c92a74f371b3a161509",
                ExternalConfig = true
            });
            PresistConfig.Add("临时服", new GameLaunchConfig
            {
                ConfigName = "临时服",
                Language = EnumGameLanguage.Auto,
                GameServer = "124.70.64.254:10001",
                ZoneName = "国际区",
                LoginServerUrl = "http://192.168.0.201:8687",
                AccountServerUrl = "http://192.168.0.201:8989",
                ServiceCenterServerIp = "http://192.168.0.201:8788",
                PayCenterServerIp = "http://192.168.0.201:8781",
                FileDownloadUrl = "https://update-platform.huanyz.com/game/g06",
                ClientId = CLIENTID,
                ClientSecret = CLIENTSECRET
            });
        }


        public EnumGameLanguage Language;
        public string GameServer;
        public string LoginServerUrl;
        public string AccountServerUrl;
        public string ClientId;
        public string ClientSecret;
        public string PayCenterServerIp;
        public string ServiceCenterServerIp;
        public string ServiceCenterServerH5Ip;
        public string ServiceHighServiceIp;
        public string PushServerUrl;
        public string AppsFlyerReportServerIp;
        public string ChinaReportServerIp;
        public string ConfigName;
        public string FileDownloadUrl;
        //public string ChatServerIp;
        public string ChatSDKServerIp;
        public bool ExternalConfig;
        public string ZoneName;
        public bool IsEqual(GameLaunchConfig other)
        {
            foreach (var field in fields)
            {
                var selfValue = field.GetValue(this);
                var otherValue = field.GetValue(other);

                if (field.FieldType == typeof(string))
                {
                    if (selfValue == null) selfValue = string.Empty;
                    if (otherValue == null) otherValue = string.Empty;
                }
                if (selfValue.GetHashCode() != otherValue.GetHashCode())
                    return false;
            }

            return true;
        }
    }
}
