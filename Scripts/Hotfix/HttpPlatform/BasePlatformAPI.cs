using System;
using GPCommon;
using GPPlatform;
using LitJson;
using Newtonsoft.Json;
using UnityEngine;

namespace ETHotfix.HttpPlatform
{
    public interface IHttpPlatformOutput
    {
        int RetCode { get; set; }
        string RetDesc { get; set; }
        string Error { get; set; }
    }

    public interface IPlatformAPI
    {
        string URLKey { get; }
        PlatformServerInfo PlatformServer { get; }
        bool Waiting { get; }
        IHttpPlatformOutput PlatformOutput { get; }
        void Send();
    }

    public class BasePlatformOutput : IHttpPlatformOutput
    {
        public int retCode;
        public string retDes;
        public string error;

        public int RetCode
        {
            get { return retCode; }
            set { retCode = value; }
        }

        public string RetDesc
        {
            get { return retDes.ParsePlatformText(); }
            set { retDes = value; }
        }

        public string Error
        {
            get { return error; }
            set { error = value; }
        }
    }

    [Serializable]
    public class PlatformPostData
    {
        public string data;
        public string version;
        public string channel;
        public string platform;
#if !AESGCMENCRYPT
        public string sign;
        public string clientId;
        public string salt;
#endif
    }


    public class BasePlatformAPI<TInput, TOutput> : WebAPI<PlatformPostData, TOutput>, IPlatformAPI
        where TOutput : IHttpPlatformOutput
    {
        private class PlatformAPILogger : IWebAPILogger
        {
            public void Log(string info, string tag)
            {
                Debug.Log($"ETHotfix.HttpPlatform [{tag}] {info}".Colored("#AD4B61"));
            }
        }

        private readonly TInput _input;

        public BasePlatformAPI(TInput input)
        {
            TimeoutInSec = PlatformAPISetting.RequestTimeOutInSec;

            Waiting = false;
            CheckPlatformSetting();

            Logger = new PlatformAPILogger();

            _input = input;
        }

        private void CheckPlatformSetting()
        {
            if (PlatformAPISetting.AccountServerInfo == null)
                throw new Exception("AccountServerInfo is null, set 'PlatformAPISetting.AccountServerInfo' first");

            if (PlatformAPISetting.LoginServerInfo == null)
                throw new Exception("LoginServerInfo is null, set 'PlatformAPISetting.LoginServerInfo' first");

            if (string.IsNullOrEmpty(PlatformAPISetting.ClientId))
                throw new Exception("ClientId is null, set 'PlatformAPISetting.ClientId' first");

            if (string.IsNullOrEmpty(PlatformAPISetting.ClientSecret))
                throw new Exception("ClientSecret is null, set 'PlatformAPISetting.ClientSecret' first");
        }

        public virtual string URLKey => null;

        public virtual PlatformServerInfo PlatformServer => null;


        public void Send()
        {
            Waiting = true;

            var url = $"{PlatformServer.Url}/{URLKey}";

            // Encapsulate input data as platform post data
            var postData = new PlatformPostData
            {
                data = JsonMapper.ToJson(_input),
                version = PlatformServer.Version,
#if !AESGCMENCRYPT
                salt = "huanyouzhe",
                clientId = PlatformAPISetting.ClientId,
#endif
                channel = PlatformAPISetting.Channel.ToString(),
                platform = PlatformAPISetting.Platform
            };

#if !AESGCMENCRYPT
            postData.sign =
                Sign.CreateSign(
                    $"{postData.clientId}{postData.data}{postData.version}{postData.salt}{PlatformAPISetting.ClientSecret}");
#endif
            postData.data= postData.data.Replace("\"", "\\\"");
            Send(postData, url);
        }

        protected override void OnWebAPIRespond(TOutput output)
        {
            Waiting = false;
            RequestOutput = output;
        }

        protected override void OnWebAPIFailed(string info)
        {
            Waiting = false;
            RequestOutput = Activator.CreateInstance<TOutput>();

            RequestOutput.RetCode = PlatformAPISetting.NetworkIssueRetCode;
            RequestOutput.RetDesc = info;
        }

        protected override string LogTag()
        {
            return URLKey;
        }

        public TOutput RequestOutput { private set; get; }

        public bool Waiting { private set; get; }

        public IHttpPlatformOutput PlatformOutput => RequestOutput;
    }
}