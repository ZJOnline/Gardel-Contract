using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

namespace GPCommon
{
    public enum VersionCompareResult
    {
        Success,
        OptionalPatch,
        ForcePatch,
        ForceUpdate,
        UninstallPatch,
    }

    public class LocalVersionInfo
    {
        public VersionObject Obj;
        public bool IsFromPatch;
    }

    public static class VersionFlow
    {
        public class AssetBundleLoader : DefaultAssetBundleLoader
        {
            private readonly HashSet<string> _patched = new HashSet<string>();

            public AssetBundleLoader() : base()
            {
                var local = GetLocalVersion(false);
                if (local.IsFromPatch)
                {
                    try
                    {
                        var patch = ReadLocalPatchList().Items;
                        var bundles = patch.Where(x => x.IsBundle)
                            .Select(x => Path.GetFileNameWithoutExtension(x.FileName));
                        _patched.UnionWith(bundles);
                    }
                    catch (Exception e)
                    {
                        Debug.Log("Load Patch info failed " + e.Message);
                        // ignore
                    }
                }

                Debug.Log($"VersionFlowLoader:{_patched.ToDebuggingStr().Colored()}");
            }

            public override string GetLoadingPath(string bundleName)
            {
                if (_patched.Contains(bundleName))
                    return $"{PatchBundleLocalFolder}/{bundleName}{AssetBundleManager.AssetBundleFileExtension}";

                return base.GetLoadingPath(bundleName);
            }
        }

        public static string AssetBundleFileExtension = ".bundle";
        public static string PatchJsonFileName = "Patch.json";
        public static string PatchBundleLocalFolder => $"{Application.persistentDataPath}/AssetBundle";

        public static string LocalPatchPath => $"{PatchBundleLocalFolder}/{PatchJsonFileName}";

        public static IVersionFlowConfig FlowConfig { get; private set; }
        public static bool IsPendingRelease { get; private set; }

        public static string PlatformKeyword
        {
            get
            {
                if (ApplicationUtils.Platform == RuntimePlatform.Android)
                    return "android";

                if (ApplicationUtils.Platform == RuntimePlatform.IPhonePlayer)
                    return "ios";

                throw new NotSupportedException("PlatformKeyword:" + Application.platform);
            }
        }

        private static string PackageUrl(this (string androidWebSite, string iosWebSite) urlConf)
        {
            if (ApplicationUtils.Platform == RuntimePlatform.Android)
            {
                return urlConf.androidWebSite;
            }

            if (ApplicationUtils.Platform == RuntimePlatform.IPhonePlayer)
            {
                return urlConf.iosWebSite;
            }

            throw new NotSupportedException("PackageUrl:" + ApplicationUtils.Platform);
        }

        public static string GetPendingVersionFileUrl(this IVersionFlowConfig flowConfig)
        {
            return
                $"{flowConfig.VersionUrlPrefix}/{flowConfig.ConfigName}/{PlatformKeyword}/{flowConfig.PendingVersionFileName}";
        }

        public static string GetVersionFileUrl(this IVersionFlowConfig flowConfig)
        {
            return
                $"{flowConfig.VersionUrlPrefix}/{flowConfig.ConfigName}/{PlatformKeyword}/{flowConfig.VersionFileName}";
        }

        private static string GetPatchUrl(this VersionObject versionObject)
        {
            var result = $"{FlowConfig.ResourceUrlPrefix}/{FlowConfig.ConfigName}/{PlatformKeyword}/{versionObject}";
            return result;
        }

        public static string GetPackageFileUrl(this IVersionFlowConfig flowConfig, string channelTag)
        {
            return
                $"{flowConfig.VersionUrlPrefix}/{flowConfig.ConfigName}/{PlatformKeyword}/{channelTag}/{flowConfig.PackageUrlFileName}";
        }

        /// <summary>
        /// 负责检测新版本，并维护本地补丁
        /// </summary>
        /// <param name="config">version flow 配置，指定各种路径</param>
        /// <param name="view">反馈界面</param>
        /// <param name="isPendingRelease">是否为灰度发布，如果为true则拉取pending_version</param>
        /// <param name="translator">多语言转换，不填则使用默认的文本</param>
        /// <returns></returns>
        public static async Task<bool> Start(IVersionFlowConfig config, string channelTag, IVersionFlowView view, bool isPendingRelease,
              IVersionFlowTranslator translator = null, Action<string, long> newuserreportCall = null)
        {
            Debug.Log($"VersionFlow Start, config:{config.ConfigName} isPendingRelease:{isPendingRelease}");

            // Prepare patch folder first.
            if (!Directory.Exists(PatchBundleLocalFolder))
                Directory.CreateDirectory(PatchBundleLocalFolder);

            FlowConfig = config;
            IsPendingRelease = isPendingRelease;

            var internalTranslator = translator ?? new VersionFlowDefaultTranslator();

            // Reset display info.
            view.SetProgress(0);
            view.SetTextInfo(internalTranslator.Translate(VersionFlowTextEnum.FetchingVersion));

            DateTime dt_start = DateTime.Now;
            var newestVersion = await FetchNewestVersionObj();
            if (newestVersion == null)
            {
                await view.OnShowDialog($"version文件解析失败 pending:{IsPendingRelease}", false);
                Application.Quit();
                return false;
            }
            newuserreportCall?.Invoke("1", Convert.ToInt64((DateTime.Now - dt_start).TotalMilliseconds));

            // Attempt to check a maximum of 3 times
            for (var i = 0; i < 3; i++)
            {
                var decision = VersionCompareDecision(newestVersion, true);
                Debug.Log($"VersionCompareDecision:<color=cyan>{decision}</color> {i}");

                switch (decision)
                {
                    case VersionCompareResult.Success:
                        return true;
                    case VersionCompareResult.ForceUpdate:
                        var text = internalTranslator.Translate(VersionFlowTextEnum.VersionOutOfDate, newestVersion);
                        string url = await GetPackageUrl(channelTag);
                        await view.OnShowDialog(text, false);
                        if (!url.IsNullOrEmpty())
                            Application.OpenURL(url);
                        else
                            Application.Quit();
                        await Awaiters.Until(() => false);
                        break;
                    case VersionCompareResult.OptionalPatch:
                    case VersionCompareResult.ForcePatch:
                        dt_start = DateTime.Now;
                        await UpdatePatch(newestVersion, view, internalTranslator);
                        newuserreportCall?.Invoke("2", Convert.ToInt64((DateTime.Now - dt_start).TotalMilliseconds));
                        break;
                    case VersionCompareResult.UninstallPatch:
                        UninstallPatch();
                        break;
                }
            }

            Debug.LogError("VersionFlow failed!\n" + DeviceEnvironment.GetSummary());

            var text2 = internalTranslator.Translate(VersionFlowTextEnum.VersionFailed, newestVersion);
            await view.OnShowDialog(text2, false);
            Application.Quit();
            return false;
        }

        private static async Task<string> GetPackageUrl(string channelTag)
        {
            var pkgFileUrl = FlowConfig.GetPackageFileUrl(channelTag);
            Debug.Log($"get pkgUrl: {pkgFileUrl}");
            var t = (await WebUtils.DownloadFromUrl(pkgFileUrl)).ToText();
            Debug.Log($"remote pkgUrl:{t}");

            try
            {
                return t;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return null;
            }
        }

        public static async Task<VersionCompareResult> CheckVersionStatusInGame()
        {
            var newestVersion = await FetchNewestVersionObj();
            if (newestVersion == null)
                throw new Exception("CheckVersionStatusInGame failed, see console for detail");

            return VersionCompareDecision(newestVersion, false);
        }

        private static async Task<VersionObject> FetchNewestVersionObj()
        {
            var versionUrl = IsPendingRelease ? FlowConfig.GetPendingVersionFileUrl() : FlowConfig.GetVersionFileUrl();
            Debug.Log($"fetch version: {versionUrl}");
            var t = (await WebUtils.DownloadFromUrl(versionUrl)).ToText();
            Debug.Log($"remote version:{t}");

            try
            {
                var newestVersion = new VersionObject(t);
                return newestVersion;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return null;
            }
        }

        private static void UninstallPatch()
        {
            if (Directory.Exists(PatchBundleLocalFolder))
                Directory.Delete(PatchBundleLocalFolder, true);
        }

        private static async Task UpdatePatch(VersionObject newestVersion, IVersionFlowView view,
            IVersionFlowTranslator translator)
        {
            var text = translator.Translate(VersionFlowTextEnum.FetchingPatch, newestVersion);
            view.SetTextInfo(text);

            var patchJsonFileUrl = $"{newestVersion.GetPatchUrl()}/{PatchJsonFileName}";
            Debug.Log($"download patch info {patchJsonFileUrl}");

            var contentStr = (await WebUtils.DownloadFromUrl(patchJsonFileUrl)).ToText();

            var text1 = translator.Translate(VersionFlowTextEnum.ParsingPatch);
            view.SetTextInfo(text1);

            BundlePatch remotePatch = null;
            try
            {
                remotePatch = JsonConvert.DeserializeObject<BundlePatch>(contentStr);
            }
            catch (Exception e)
            {
                var text2 = translator.Translate(VersionFlowTextEnum.PatchFileProblem, patchJsonFileUrl, contentStr);
                await view.OnShowDialog(text2, false);
                Application.Quit();
                return;
            }

            await DownloadPatch(newestVersion, remotePatch.Items, view, translator);

            var text3 = translator.Translate(VersionFlowTextEnum.WritingPatchInfo);
            view.SetTextInfo(text3);
            File.WriteAllText(LocalPatchPath, contentStr);
        }

        private static async Task DownloadPatch(VersionObject newestVersion, List<BundleFileItem> bundleFileItems,
            IVersionFlowView view, IVersionFlowTranslator translator)
        {
            try
            {
                var t = CalculateMismatchedBundle(bundleFileItems);

                if (t.Count == 0)
                    return; // No need to download

                var totalSize = t.Sum(x => x.SizeInByte);

                if (Application.internetReachability != NetworkReachability.ReachableViaLocalAreaNetwork)
                {
                    var text = translator.Translate(VersionFlowTextEnum.NeedToDownloadTipNoWifi,
                        totalSize.ToSizeSuffix());
                    var b = await view.OnShowDialog(text, true);

                    if (!b)
                        Application.Quit();
                }


                var downloaded = 0f;
                foreach (var x in t)
                {
                    var u = $"{newestVersion.GetPatchUrl()}/{x.FileName}";
                    Debug.Log($"download:" + u);

                    var text1 = translator.Translate(VersionFlowTextEnum.Downloading,
                        $"{downloaded.ToSizeSuffix()} / {totalSize.ToSizeSuffix()}");
                    view.SetTextInfo(text1);

                    var bundle = await WebUtils.DownloadFromUrl(u, (r) =>
                    {
                        var percentFile = Mathf.Clamp01(r.webRequest.downloadedBytes / (float)x.SizeInByte);
                        view.SetProgress(percentFile);

                        var percentTotal =
                            Mathf.Clamp01((downloaded + r.webRequest.downloadedBytes) / (float)totalSize);
                        view.SetTotalProgress(percentTotal);

                        text1 = translator.Translate(VersionFlowTextEnum.Downloading,
                        $"{((long)(totalSize * percentTotal)).ToSizeSuffix()} / {totalSize.ToSizeSuffix()}");
                        view.SetTextInfo(text1);
                    });

                    downloaded += x.SizeInByte;
                    File.WriteAllBytes($"{PatchBundleLocalFolder}/{x.FileName}", bundle);
                }
            }
            catch (Exception e)
            {
                var text1 = translator.Translate(VersionFlowTextEnum.DownloadFailedRetry, e);
                var r = await view.OnShowDialog(text1, true);
                if (r)
                {
                    await DownloadPatch(newestVersion, bundleFileItems, view, translator);
                }
                else
                {
                    Application.Quit();
                    throw;
                }
            }
        }

        private static VersionCompareResult VersionCompareDecision(VersionObject newestObject, bool recheckLocal)
        {
            var local = GetLocalVersion(true);
            var localDefine = local.Obj;

            if (localDefine.MainCode > newestObject.MainCode)
                return VersionCompareResult.Success;
            if (localDefine.MainCode == newestObject.MainCode && localDefine.SubCode > newestObject.SubCode)
                return VersionCompareResult.Success;

            if (localDefine.MainCode != newestObject.MainCode || localDefine.SubCode != newestObject.SubCode)
                return VersionCompareResult.ForceUpdate; // Main version doesn't match, need to download whole package

            if (localDefine.MainPatchCode != newestObject.MainPatchCode ||
                localDefine.SubPatchCode != newestObject.SubPatchCode)
            {
                if (newestObject.IsBaseVersion)
                {
                    return VersionCompareResult.UninstallPatch; // Revert to base version.
                }

                if (localDefine.MainPatchCode != newestObject.MainPatchCode)
                    return VersionCompareResult.ForcePatch; // Patch version doesn't match.
                return VersionCompareResult.OptionalPatch;
            }

            if (recheckLocal && local.IsFromPatch) // If current at a patch version, recheck local patch file.
            {
                try
                {
                    var patch = ReadLocalPatchList();
                    if (patch.Version != newestObject.ToString())
                        throw new Exception("patch file version mismatched");

                    var needDownload = CalculateMismatchedBundle(patch.Items);
                    if (needDownload.Count != 0)
                        throw new Exception("local patch check failed");
                }
                catch (Exception e) // If patch doesn't match
                {
                    Debug.Log($"Exception ForcePatch {e}");
                    return VersionCompareResult.ForcePatch;
                }
            }

            return VersionCompareResult.Success;
        }

        private static List<BundleFileItem> CalculateMismatchedBundle(List<BundleFileItem> targetPatch)
        {
            var localPatch = LoadBundleListItem(PatchBundleLocalFolder);
            return targetPatch.Except(localPatch, new BundleFileItemComparer()).ToList();
        }

        private static BundlePatch ReadLocalPatchList()
        {
            var contentStr = File.ReadAllText(LocalPatchPath);
            var patch = JsonConvert.DeserializeObject<BundlePatch>(contentStr);
            return patch;
        }

        public static List<BundleFileItem> LoadBundleListItem(string folder, Action<string, float> onProgress = null)
        {
            var result = new List<BundleFileItem>();

            var fileList = folder.SearchFiles("*")
                .Where(x => Path.GetExtension(x) != ".meta")
                .Select(x => new FileInfo(x)).ToList();

            for (var i = 0; i < fileList.Count; i++)
            {
                var f = fileList[i];
                onProgress?.Invoke(f.Name, (float)i / (fileList.Count - 1));

                result.Add(new BundleFileItem()
                {
                    FileName = f.Name,
                    Hash = CommonUtils.ComputeHash(f.FullName), // FullName is file path.
                    SizeInByte = f.Length,
                    IsBundle = f.Extension != ".manifest"
                });
            }

            return result;
        }

        public static LocalVersionInfo GetLocalVersion(bool log = false)
        {
            var buildinVersionObj = new VersionObject(BuildConfig.LoadCurrentBuildConfig().BundleVersion);

            try
            {
                var patchVersionObj =
                    new VersionObject(JsonConvert.DeserializeObject<BundlePatch>(File.ReadAllText(LocalPatchPath))
                        .Version);

                if (buildinVersionObj.BaseVersionStr != patchVersionObj.BaseVersionStr)
                {
                    UninstallPatch();
                    var errorTip = $"patch exist, but base version doesn't match {patchVersionObj}";
                    Debug.LogError(errorTip);
                    throw new Exception(errorTip);
                }

                if (buildinVersionObj.MainPatchCode > patchVersionObj.MainPatchCode ||
                    (buildinVersionObj.MainPatchCode == patchVersionObj.MainPatchCode && buildinVersionObj.SubPatchCode > patchVersionObj.SubPatchCode))
                {
                    UninstallPatch();
                    var errorTip = $"patch file expire {patchVersionObj}";
                    Debug.LogError(errorTip);
                    throw new Exception(errorTip);
                }

                if (log)
                    Debug.Log($"GetLocalVersion:{patchVersionObj}, from {LocalPatchPath}");

                return new LocalVersionInfo() { Obj = patchVersionObj, IsFromPatch = true };
            }
            catch (Exception e)
            {
                if (log)
                    Debug.Log($"GetLocalVersion:{buildinVersionObj}, from BuildConfig. {e.Message}");

                return new LocalVersionInfo() { Obj = buildinVersionObj, IsFromPatch = false };
            }
        }
    }
}