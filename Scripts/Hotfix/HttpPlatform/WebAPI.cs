using System;
using System.Text;
using BestHTTP;
using LitJson;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto.Tls;
using AesGcmCrypt;
using Org.BouncyCastle.Utilities.Date;
using GPPlatform;

namespace ETHotfix.HttpPlatform
{
    public interface IWebAPILogger
    {
        void Log(string info, string tag);
    }

    public class WebAPI<TInput, TOutput>
    {
        public IWebAPILogger Logger { get; set; }
        protected float TimeoutInSec = 6f;

        public void Send(TInput input, string url)
        {
            // Make byte array from input data
            var postDataJsonStr = JsonMapper.ToJson(input);
#if AESGCMENCRYPT
            //---加密开始--//
            var encryptStr = AesGcm.Encrypt(postDataJsonStr, PlatformAPISetting.ClientSecret);
            var timestamps = DateTimeUtilities.CurrentUnixMs().ToString();
            var sign = Sign.CreateSing_SHA256(PlatformAPISetting.ClientSecret + encryptStr + timestamps);
            var bodydata = $"{{\"param\":\"{encryptStr}\"}}";
            //---加密和之后需要参数处理完成--//
            var data = Encoding.UTF8.GetBytes(bodydata);
#else
            var data = Encoding.UTF8.GetBytes(postDataJsonStr);
#endif

            // Create request object
            var request = new HTTPRequest(new Uri(url), HTTPMethods.Post, OnRequestFinished);
            request.SetHeader("Content-Type", "application/json;charset=utf-8");
#if AESGCMENCRYPT
            //--传参header新增参数--//
            request.SetHeader("clientId", PlatformAPISetting.ClientId);
            request.SetHeader("timestamps", timestamps);
            request.SetHeader("sign", sign);
            //--传参header新增参数END--//
#endif
            request.UseAlternateSSL = true;
            request.CustomCertificateVerifyer = new AlwaysValidVerifyer();
            request.RawData = data;
            request.Timeout = TimeSpan.FromSeconds(TimeoutInSec);

            Log($"Post:{postDataJsonStr} to {url}");

            request.Send();
        }

        protected virtual void OnWebAPIRespond(TOutput output)
        {
        }

        protected virtual void OnWebAPIFailed(string info)
        {
        }

        protected virtual string LogTag()
        {
            return "";
        }

        private void OnReceiveData(string data, string from)
        {
            Log($"Received:{data} from {@from}");

            try
            {
#if AESGCMENCRYPT
                var response = Newtonsoft.Json.Linq.JObject.Parse(data).GetValue("response").ToString();
                var decryptStr = AesGcm.Decrypt(response, PlatformAPISetting.ClientSecret);
                Log($"hot AesGcm.Decrypt:{decryptStr}");
                var output = JsonMapper.ToObject<TOutput>(decryptStr);
#else
                var output = JsonMapper.ToObject<TOutput>(data);
#endif
                OnWebAPIRespond(output);
            }
            catch (Exception e)
            {
                var info = $"Json Parse Exception: {e} \n data:{data}";
                Log(info);

                OnWebAPIFailed(info);
            }
        }

        private void OnRequestFinished(HTTPRequest request, HTTPResponse response)
        {
            // Handle result
            if (request.Response == null || request.Response.StatusCode != 200)
            {
                var info =
                    $"WebAPI Request Failed[{request.State}] {GetDesc(request)} from {request.CurrentUri}";

                Log(info);

                OnWebAPIFailed(info);
            }
            else
            {
                OnReceiveData(request.Response.DataAsText, request.CurrentUri.ToString());
            }

            request.Dispose();
        }


        private string GetDesc(HTTPRequest request)
        {
            var str = "";
            if (request.Response != null)
            {
                str += $"status: {request.Response.StatusCode}";
            }

            if (request.Exception != null)
            {
                str += $"Exception: {request.Exception}";
            }

            return str;
        }

        private void Log(string info)
        {
            Logger?.Log(info, LogTag());
        }
    }
}