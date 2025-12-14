using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using ETHotfix.GameManager;
using GameClass;
using GPCommon;
using GPPlatform;
using LitJson;
using Newtonsoft.Json;
using UnityEngine;

namespace ETHotfix.HttpPlatform
{
    public static class HttpPlatformInterface
    {
        public static bool IsSuccess(this IHttpPlatformOutput output)
        {
            return output.RetCode == PlatformAPISetting.SuccessRetCode;
        }

        public static bool HasNetworkIssue(this IHttpPlatformOutput output)
        {
            return output.RetCode == PlatformAPISetting.NetworkIssueRetCode;
        }

        public static Action<IPlatformAPI, bool> OnApiRequesting;

        public const int MaxLanguageTypeNum = 5;
        public static Func<int> GetLanguageType; // 0 简体 1 英文 2 繁体 3 日文 4 韩文

        public static string ParsePlatformText(this string content)
        {
            try
            {
                var list = JsonMapper.ToObject<string[]>(content);
                if (list.Length != MaxLanguageTypeNum)
                {
                    Debug.LogError($"GPPlatform::返回多语言字符串数组长度不为{MaxLanguageTypeNum}, {content}");
                    return "";
                }

                return list[GetLanguageType == null ? 0 : GetLanguageType.Invoke()];
            }
            catch (Exception e)
            {
                Debug.LogWarning("解析平台服务器返回的json文本出错，需要开启平台服务器的多语言支持");
                return content;
            }
        }

        private static string SafeString(string src)
        {
            return src ?? "";
        }

        private static async Task APISend(IPlatformAPI api)
        {
            OnApiRequesting?.Invoke(api, true);

            if (PlatformAPISetting.SpinRequestMode)
            {
                while (true)
                {
                    api.Send();

                    while (api.Waiting)
                        await Awaiters.NextFrame;

                    if (api.PlatformOutput.HasNetworkIssue())
                        await new WaitForSeconds(PlatformAPISetting.SpinRetryInterval);
                    else
                        break;
                }
            }
            else
            {
                api.Send();

                while (api.Waiting)
                    await Awaiters.NextFrame;
            }

            OnApiRequesting?.Invoke(api, false);
        }


        public static async Task<ReportServer.Output> ReportServer(
            string userId,
            string operationName,
            int serverIndex,
            long duration)
        {
            var api = new ReportServer(new ReportServer.Input()
            {
                userId = userId,
                deviceModel = SystemInfo.deviceModel,
                deviceUniqueIdentifier = SystemInfo.deviceUniqueIdentifier,
                isWify = (int)Application.internetReachability,
                clientVersion = VersionManager.FinalVersion,
                clientVersionType = $"{VersionManager.VersionPlatformKeyword}:{VersionManager.BuildConfig.VersionFlowConfig}",
                sourceId = SDKManager.SourceId,
                duration = duration,
                serverIndex = serverIndex,
                operationName = operationName,
                osVersion = SystemInfo.operatingSystem
            });

            await APISend(api);

            return api.RequestOutput;
        }

        //测试热更层使用
        public static async Task<Login.Output> Login(
            string passportId,
            string password,
            string channelID,
            string thirdUserId,
            string thirdToken)
        {
            var api = new Login(new Login.Input()
            {
                passportId = SafeString(passportId),
                password = SafeString(password),
                channelID = SafeString(channelID),
                thirdUserId = SafeString(thirdUserId),
                thirdToken = SafeString(thirdToken),
            });

            await APISend(api);

            return api.RequestOutput;
        }

        /// <summary>
        /// 观看动画（cg、四格漫画）埋点
        /// </summary>
        /// <param name="type"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static async Task<ReportAnimation.Output> ReportAnimation(
            string animation,
            bool skip,
            long watchTime)
        {
            var api = new ReportAnimation(new ReportAnimation.Input()
            {
                sourceId = SDKManager.SourceId,
                mac = SafeString(SystemInfo.deviceUniqueIdentifier),
                uid = GameDocument.Instance.LoginManager.accountInfo.UserId,
                roleId = SafeString(GameDocument.Instance.PlayerManager.PlayerId),
                roleName = SafeString(GameDocument.Instance.PlayerManager.PlayerName),
                deviceModel = SafeString(SystemInfo.deviceModel),
                deviceUniqueIdentifier = SafeString(SystemInfo.deviceUniqueIdentifier),
                clientVersion = SafeString(VersionManager.FinalVersion),
                clientVersionType = SafeString($"{VersionManager.VersionPlatformKeyword}:{VersionManager.BuildConfig.VersionFlowConfig}"),
                animation = SafeString(animation),
                skip = skip,
                watchTime = watchTime,
                osVersion = SafeString(SystemInfo.operatingSystem),
                serverIndex = SafeString(LoginManager.ServerIndex),
            });

            await APISend(api);

            return api.RequestOutput;
        }


        public enum ReportPlotEnum
        {
            Dialogue = 1,
            Newbie,
        }
        /// <summary>
        /// 剧情埋点
        /// </summary>
        /// <param name="configId"></param>
        /// <param name="type"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static async Task<ReportDialogue.Output> ReportPlot(
            ReportPlotEnum plotType,
            List<int> watchList,
            List<int> skipList)
        {
            if (watchList.Count == 0 && skipList.Count == 0)
                return null;
            var api = new ReportDialogue(new ReportDialogue.Input()
            {
                sourceId = SDKManager.SourceId,
                mac = SafeString(SystemInfo.deviceUniqueIdentifier),
                uid = GameDocument.Instance.LoginManager.accountInfo.UserId,
                roleId = SafeString(GameDocument.Instance.PlayerManager.PlayerId),
                roleName = SafeString(GameDocument.Instance.PlayerManager.PlayerName),
                deviceModel = SafeString(SystemInfo.deviceModel),
                deviceUniqueIdentifier = SafeString(SystemInfo.deviceUniqueIdentifier),
                clientVersion = SafeString(VersionManager.FinalVersion),
                clientVersionType = SafeString($"{VersionManager.VersionPlatformKeyword}:{VersionManager.BuildConfig.VersionFlowConfig}"),
                plotType = (int)plotType,
                watchList = watchList,
                skipList = skipList,
                osVersion = SafeString(SystemInfo.operatingSystem),
                serverIndex = SafeString(LoginManager.ServerIndex),
            });

            await APISend(api);

            return api.RequestOutput;
        }
    }
}