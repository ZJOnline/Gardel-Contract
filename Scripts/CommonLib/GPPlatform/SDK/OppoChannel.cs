using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web;
using UnityEngine;

namespace GPPlatform
{
    public class OppoChannel : BaseChannel
    {
        public static string appSecret;

        public override async Task<Tuple<bool, string>> Init()
        {
            if (string.IsNullOrEmpty(appSecret))
            {
                throw new Exception("appSecret is empty");
            }

            return await _Init(() =>
            {
                CurrentActivityObj.Call("doInit", appSecret);
            });
        }

        public override async Task<AccountInfo> Login()
        {
            Tuple<bool, string> result = await _Login(() =>
            {
                CurrentActivityObj.Call("doLogin");
            });

            if (result.Item1)
            {
                JsonData json = JsonMapper.ToObject(result.Item2);
                string token = (string)json["token"];
                string ssoid = (string)json["ssoid"];

                //token = HttpUtility.UrlEncode(token);//要对token进行 url 编码
                //Debug.Log($"token经urlencode处理后：{token}");

                return new AccountInfo()
                {
                    Token = token,
                    UserId = ssoid
                };
            }

            return null;
        }

        public override void OnInitCallback(string ret)
        {
            _OnInit((t) =>
            {
                if (ret.Equals("-1"))
                {
                    Debug.Log("sdk初始化失败" + ret);
                    t.TrySetResult(new Tuple<bool, string>(false, ""));
                }
                else
                {
                    Debug.Log("sdk初始化成功");
                    t.TrySetResult(new Tuple<bool, string>(true, ret));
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

        public override void SubmitSDKData(CommonSDKSubmitData data)
        {
            if (data == null)
            {
                throw new Exception("CommonSDKSubmitData is empty");
            }

            Debug.Log("上报SDK信息");
            CurrentActivityObj.Call("doReportUserData", data.UserId, data.PlayerName, data.PlayerLevel, data.ServerId, data.ServerName);
        }

        public override void CreateRole(CommonSDKSubmitData data)
        {
            if (data == null)
            {
                throw new Exception("CommonSDKSubmitData is empty");
            }

            Debug.Log("上报SDK信息");
            CurrentActivityObj.Call("doReportUserData", data.UserId, data.PlayerName, data.PlayerLevel, data.ServerId, data.ServerName);
        }

        public override void DoQuite()
        {
            CurrentActivityObj.Call("doExit");
        }

        public override async Task<bool> Pay(params string[] paramList)
        {
            if (paramList.Length == 5)
            {
                string orderId = paramList[0];
                int amount = int.Parse(paramList[1]);
                string productName = paramList[2];
                string productDesc = paramList[3];
                string notifyUrl = paramList[4];

                return await _Pay(() => { CurrentActivityObj.Call("doPay", orderId, amount, productName, productDesc, notifyUrl); });
            }
            else
            {
                return false;
            }
        }

        public override void OnPayCallback(string ret)
        {
            _OnPay(t =>
            {
                Debug.Log(ret);
                if (ret.StartsWith("支付成功"))
                {
                    t.TrySetResult(true);
                }
                else if (ret.StartsWith("支付失败"))
                {
                    t.TrySetResult(false);
                }
            });
        }

        public override ChannelType Channel => ChannelType.Oppo;
    }

}
