using LitJson;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace GPPlatform
{
    public class VivoChannel : BaseChannel
    {
        public static string appId;

        public static string userName;
        public static string openId;
        public static string authToken;

        public override async Task<Tuple<bool, string>> Init()
        {
            Debug.Log("VivoChannel Init");
            if (String.IsNullOrEmpty(appId))
            {
                throw new Exception("appId is empty");
            }

            return await _Init(() =>
            {
                CurrentActivityObj.Call("doInit", appId);
            });
        }

        public override async Task<AccountInfo> Login()
        {
            Debug.Log("VivoChannel Login");
            Tuple<bool, string> result = await _Login(() =>
            {
                CurrentActivityObj.Call("doLogin");
            });

            if (result.Item1)
            {
                JsonData json = JsonMapper.ToObject(result.Item2);
                userName = (string)json["userName"];
                openId = (string)json["openId"];
                authToken = (string)json["authToken"];

                Debug.Log($"userName {userName}; openId {openId}; authToken {authToken}");

                return new AccountInfo()
                {
                    Token = authToken,
                    UserId = openId
                };
            }
            return null;
        }

        public override void OnInitCallback(string ret)
        {
            Debug.Log("VivoChannel OnInitCallback");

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
            Debug.Log("VivoChannel OnLoginCallback");
            _OnLogin((t) =>
            {
                if (!ret.Equals("-1") && !ret.Equals("-2"))
                {
                    Debug.Log("sdk登录成功" + ret);
                    t.SetResult(new Tuple<bool, string>(true, ret));
                }
                else
                {
                    Debug.Log("sdk登录失败" + ret);
                    t.SetResult(new Tuple<bool, string>(false, ret)); // -1 登陆失败 -2 取消登录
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
            CurrentActivityObj.Call("doReportRoleInfo", data.UserId, data.PlayerLevel, data.PlayerName, data.ServerId, data.ServerName);
        }

        public override void CreateRole(CommonSDKSubmitData data)
        {
            if (data == null)
            {
                throw new Exception("CommonSDKSubmitData is empty");
            }

            Debug.Log("创角上报SDK信息");
            CurrentActivityObj.Call("doReportRoleInfo", data.UserId, data.PlayerLevel, data.PlayerName, data.ServerId, data.ServerName);
        }

        public override void DoQuite()
        {
            CurrentActivityObj.Call("doExit");
        }

        public override async Task<bool> Pay(params string[] paramList)
        {
            if (paramList.Length == 8)
            {
                string appId = paramList[0];
                string cpOrderNumber = paramList[1];
                string productName = paramList[2];
                string productDesc = paramList[3];
                string orderAmount = paramList[4];
                string notifyUrl = paramList[5];
                string signature = paramList[6];
                string signMethod = paramList[7];

                return await _Pay(() => {
                    CurrentActivityObj.Call("doPay", appId, cpOrderNumber, productName, productDesc, orderAmount,
                        notifyUrl, signature, openId); });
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
                switch (ret)
                {
                    case "1":
                        Debug.Log("支付成功");
                        t.TrySetResult(true);
                        break;
                    case "-1":
                        Debug.Log("取消支付");
                        t.TrySetResult(false);
                        break;
                    case "-2":
                        Debug.Log("未知状态，请查询订单");
                        t.TrySetResult(false);
                        break;
                    default:
                        Debug.Log("支付失败");
                        t.TrySetResult(false);
                        break;
                }
            });
        }

        public void OnPayComplete(string orderNumber)
        {
            Debug.Log($"上报VivoSDK核销支付订单，订单号 【{orderNumber}】");

            CurrentActivityObj.Call("OnPayComplete", orderNumber);
        }

        /// <summary>
        /// 补单
        /// </summary>
        /// <param name="orderNo">平台订单编号</param>
        /// <param name="orderNo">vivo订单编号</param>
        public async void ResendOrder(string orderNo,string tansNo)
        {
            VivoResendOrder.OutPut res = await PlatformInterface.VivoResendOrderI(orderNo);
            if (res.IsSuccess())
            {
                CurrentActivityObj.Call("ResendOrder", orderNo, tansNo);
            }
            else
            {
                Debug.Log($"补单失败，错误代码{res.RetCode}，错误原因{res.RetDesc}");
            }
        }

        public override ChannelType Channel => ChannelType.Vivo;
    }

}
