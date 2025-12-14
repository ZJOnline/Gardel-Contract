using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace PushSDK
{
    public static class PushHelper
    {
        private static string Url = "";     // http://192.168.0.229:9596/
        private static string ClientId = "";
        private static string ClientSecret = "";
        private static string Version = "1.0.0";
        private static string Salt = "huanyouzhe";
        private static string Channel = "Hyz";  
        private static string Platform = "Android"; 

        private static string DeviceToken = ""; 
        private static int SystemChannelType = 2;

        public enum ChannelType
        {
            iOS = 1,
            Google,
            Huawei,
            Xiaomi,
            Oppo,
            Vivo,
        }

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="url">请求后台地址,格式：http://192.168.255.255:8080 </param>
        /// <param name="clientId">应用的AppId 具有唯一性</param>
        /// <param name="clientSecret">应用的AppSecret</param>
        /// <param name="version">版本号</param>
        /// <param name="salt">签名加的盐</param>
        /// <param name="channel">渠道</param>
        /// <param name="platform">平台</param>
        /// <param name="deviceToken">设备token</param>
        /// <param name="channelType">推送渠道 从1开始 1:ios 2:google 3:huawei 4:xiaomi 5:oppo 6:vivo</param>
        /// <returns></returns>
        public static void Init(string url, string clientId,string clientSecret, string version, string salt, string channel, string platform,string deviceToken, ChannelType channelType)
        {
            UnityEngine.Debug.Log($"Init{url},{clientId},{clientSecret}, {version},{salt},{channel},{platform},{ deviceToken},{channelType}");
            Url = url + "/";
            ClientId = clientId;
            ClientSecret = clientSecret;
            Version = version;
            Salt = salt;
            Channel = channel;
            Platform = platform;
            DeviceToken = deviceToken;
            SystemChannelType = (int)channelType;
        }

        //**************************** Tag相关 *********************************
        /// <summary>
        /// 绑定TAG
        /// </summary>
        /// <param name="userId">用户Id</param>
        /// <param name="tag">关联Tag，多tag用逗号分隔</param>
        /// <param name="serverIndex">服务器索引，-1表示全服,默认-1</param>
        /// <returns>Http请求的结果,json串</returns>
        public static string BindTag(string userId, string tag, int serverIndex = -1)
        {
            PushServiceTagData pushServiceTagData = new PushServiceTagData();
            pushServiceTagData.userId = userId;
            pushServiceTagData.tag = tag;
            pushServiceTagData.channel = SystemChannelType;
            pushServiceTagData.serverIndex = serverIndex;

            return HttpPost("device/tag/add", pushServiceTagData);
        }
        /// <summary>
        /// 删除TAG
        /// </summary>
        /// <param name="userId">用户Id</param>
        /// <param name="tag">关联Tag，一次只能删除一个tag</param>
        /// <param name="serverIndex">服务器索引，-1表示全服,默认-1</param>
        /// <returns>Http请求的结果,json串</returns>
        public static string RemoveTag(string userId, string tag, int serverIndex = -1)
        {
            PushServiceTagData pushServiceTagData = new PushServiceTagData();
            pushServiceTagData.userId = userId;
            pushServiceTagData.tag = tag;
            pushServiceTagData.channel = SystemChannelType;
            pushServiceTagData.serverIndex = serverIndex;

            return HttpPost("device/tag/delete", pushServiceTagData);
        }

        //**************************** 设备相关 *********************************
        /// <summary>
        /// 绑定设备账号
        /// </summary>
        /// <param name="userId">用户Id</param>
        /// <param name="serverIndex">服务器索引，-1表示全服,默认-1</param>
        /// <returns>Http请求的结果,json串</returns>
        public static string BindDevice(string userId,int serverIndex = -1)
        {
            PushServiceData pushServiceDeviceData = new PushServiceData();
            pushServiceDeviceData.userId = userId;
            pushServiceDeviceData.deviceToken = DeviceToken;
            pushServiceDeviceData.channel = SystemChannelType;
            pushServiceDeviceData.serverIndex = serverIndex;

            return HttpPost("device/user/add", pushServiceDeviceData);
        }
        /// <summary>
        /// 删除设备账号
        /// </summary>
        /// <param name="userId">用户Id</param>
        /// <param name="serverIndex">服务器索引，-1表示全服,默认-1</param>
        /// <returns>Http请求的结果,json串</returns>
        public static string RemoveDevice(string userId, int serverIndex = -1)
        {
            PushServiceData pushServiceDeviceData = new PushServiceData();
            pushServiceDeviceData.userId = userId;
            pushServiceDeviceData.deviceToken = DeviceToken;
            //pushServiceDeviceData.channel = SystemChannelType;
            pushServiceDeviceData.serverIndex = serverIndex;

            return HttpPost("device/user/delete", pushServiceDeviceData);
        }

        //**************************** 推送通知相关 *********************************
        /// <summary>
        /// 绑定设备账号
        /// </summary>
        /// <param name="title">推送主题</param>
        /// <param name="body">推送内容</param>
        /// <param name="multimedia">多媒体url</param>
        /// <param name="targetType">标签类型</param>
        /// <param name="targetValue">标签值</param>
        /// <param name="sourceType">来源类型,必填：1平台。2 SDK</param>
        /// <param name="pushType">推送类型,必填：1即时推送，2定时推送</param>
        /// <param name="serverIndex">服务器索引，-1表示全服,默认-1</param>
        /// <returns>Http请求的结果,json串</returns>
        public static string PushNotification(string title, string body, string multimedia, string targetType, string targetValue, int sourceType, int pushType, int serverIndex = -1)
        {
            PushServiceNotificationData pushServiceDeviceData = new PushServiceNotificationData();
            pushServiceDeviceData.title = title;
            pushServiceDeviceData.body = body;
            pushServiceDeviceData.multimedia = multimedia;
            pushServiceDeviceData.targetType = targetType;
            pushServiceDeviceData.targetValue = targetValue;
            pushServiceDeviceData.sourceType = sourceType;
            pushServiceDeviceData.pushType = pushType;
            pushServiceDeviceData.serverIndex = serverIndex;

            return HttpPost("push/notification", pushServiceDeviceData);
        }

        //**********************************************************************
        //发消息
        private static string HttpPost(string url, PushServiceData data)
        {
            PushData pushData = new PushData();
            pushData.clientId = ClientId;
            pushData.salt = Salt;
            string jsonstring1 = JsonConvert.SerializeObject(data);
            pushData.data = jsonstring1;
            pushData.channel = Channel;
            pushData.sign = GetSign(data);
            pushData.version = Version;
            pushData.platform = Platform;
            // 业务json字符串
            string jsonstring = JsonConvert.SerializeObject(pushData);
            UnityEngine.Debug.Log("Send Msg: " + jsonstring);
            return HttpTools.HttpPost(Url + url, jsonstring);
        }
        //获取签名
        private static string GetSign(PushServiceData data)
        {
            // 业务json字符串
            string jsonstring = JsonConvert.SerializeObject(data);
            //转字典类型
            //Dictionary<string, string> ProductDetailList = JsonConvert.DeserializeObject<Dictionary<string, string>>(jsonstring);
            //参数排序
            //string dataStr = GetSortedParas(ProductDetailList);
            string signData = ClientId + jsonstring + Version + Salt + ClientSecret;
            signData = MD5Encrypt(signData);

            return signData;
        }

        /// <summary>
        /// 用MD5加密字符串
        /// </summary>
        /// <param name="password">待加密的字符串</param>
        /// <returns></returns>
        private static string MD5Encrypt(string password)
        {
            MD5CryptoServiceProvider md5Hasher = new MD5CryptoServiceProvider();
            byte[] hashedDataBytes;
            hashedDataBytes = md5Hasher.ComputeHash((Encoding.UTF8).GetBytes(password));
            StringBuilder tmp = new StringBuilder();
            foreach (byte i in hashedDataBytes)
            {
                tmp.Append(i.ToString("x2"));
            }
            return tmp.ToString();
        }
        //对字典排序
        private static string GetSortedParas(Dictionary<string, string> dic)
        {
            dic = dic.OrderBy(key => key.Key).ToDictionary(keyItem => keyItem.Key, valueItem => valueItem.Value);
            var sbPara = new StringBuilder(1024);
            foreach (var para in dic.Where(para => !string.IsNullOrWhiteSpace(para.Value)))
            {
                sbPara.AppendFormat("{0}={1}&", para.Key, para.Value);
            }
            return sbPara.ToString().TrimEnd('&');
        }

    }
}
