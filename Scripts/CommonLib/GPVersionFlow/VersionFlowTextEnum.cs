using System;
using UnityEngine;

namespace GPCommon
{
    public interface IVersionFlowTranslator
    {
        string Translate(VersionFlowTextEnum e, params object[] p);
    }

    /// <summary>
    /// Version Flow 反馈文本信息，参数信息见注释
    /// </summary>
    public enum VersionFlowTextEnum
    {
        FetchingVersion,
        VersionFileProblem, // version文件url，version
        VersionOutOfDate, // version
        VersionFailed,
        FetchingPatch, // 补丁version
        ParsingPatch,
        PatchFileProblem, // patch文件url，patch文件内容
        WritingPatchInfo,
        NeedToDownloadTipNoWifi, // 补丁大小
        NeedToDownloadTip, // 补丁大小
        Downloading, // 文件名, 文件大小
        DownloadFailedRetry, // 异常信息
    }

    public class VersionFlowDefaultTranslator : IVersionFlowTranslator
    {
        public string Translate(VersionFlowTextEnum e, object[] p)
        {
            try
            {
                string text;
                switch (e)
                {
                    case VersionFlowTextEnum.FetchingVersion:
                        text = "正在获取新版本信息...";
                        break;
                    case VersionFlowTextEnum.VersionFileProblem:
                        text = "version文件有问题 {0} {1}";
                        break;
                    case VersionFlowTextEnum.VersionOutOfDate:
                        text = "版本错误，请下载{0}";
                        break;
                    case VersionFlowTextEnum.VersionFailed:
                        text = "版本更新失败!";
                        break;
                    case VersionFlowTextEnum.FetchingPatch:
                        text = "正在拉取补丁信息 {0}";
                        break;
                    case VersionFlowTextEnum.ParsingPatch:
                        text = "正在解析补丁信息 ...";
                        break;
                    case VersionFlowTextEnum.PatchFileProblem:
                        text = "补丁文件有问题 {0} {1}";
                        break;
                    case VersionFlowTextEnum.WritingPatchInfo:
                        text = "正在写入补丁信息 ...";
                        break;
                    case VersionFlowTextEnum.NeedToDownloadTipNoWifi: // 审核不能出现WIFI，WLAN之类的英文
                        text = "需要下载{0}补丁, 推荐连接路由器下载，检测到您当前还未连接路由器，是否继续下载？";
                        break;
                    case VersionFlowTextEnum.NeedToDownloadTip:
                        text = "需要下载{0}补丁";
                        break;
                    case VersionFlowTextEnum.Downloading:
                        text = "正在下载 {0} {1}";
                        break;
                    case VersionFlowTextEnum.DownloadFailedRetry:
                        text = "下载补丁失败!，是否重试?\n{0}!";
                        break;
                    default:
                        throw new NotSupportedException();
                }

                return string.Format(text, p);
            }
            catch (Exception exception)
            {
                Debug.LogError(
                    $"VersionFlow DefaultTranslate:: {e} {p.ToDebuggingStr()} translate failed!\n{exception}");
                return "";
            }
        }
    }
}