using System;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UnityEditor;
using UnityEngine;

namespace GPCommon
{
    public static class VersionFlowEditor
    {
        public static string LocalAssetBundleFolder => AssetBundleManager.AssetBundlesPath;
        public static string CurrentPlatformPatchFolder => $"PatchBundles/{GetCurrentFlowConfig().ConfigName}/{VersionFlow.PlatformKeyword}";

        public static IVersionFlowConfigFactory VersionFlowConfigFactory;

        [MenuItem("VersionFlow/调试工具/InspectVersionFile(检查version文件)")]
        public static void InspectVersionFile()
        {
            var bat = EditorHelper.QuickSearchFile("inspect_url.bat");
            var config = GetCurrentFlowConfig();
            EditorHelper.ProcessCmdCommand(bat, config.GetVersionFileUrl(), false);
        }

        [MenuItem("VersionFlow/调试工具/InspectPkgUrl(检查URL文件)")]
        public static void InspectPkgUrlFile()
        {
            var bat = EditorHelper.QuickSearchFile("inspect_url.bat");
            var config = GetCurrentFlowConfig();
            var channelTag = VersionFlowConfigFactory.CurrentChannelTag();
            EditorHelper.ProcessCmdCommand(bat, config.GetPackageFileUrl(channelTag), false);
        }

        [MenuItem("VersionFlow/调试工具/InspectPendingVersionFile(检查pendingVersion文件)")]
        public static void InspectPendingVersionFile()
        {
            var bat = EditorHelper.QuickSearchFile("inspect_url.bat");

            var config = GetCurrentFlowConfig();
            EditorHelper.ProcessCmdCommand(bat, config.GetPendingVersionFileUrl(), false);
        }

        [MenuItem("VersionFlow/调试工具/OpenPatchFolder(打开归档补丁文件夹)")]
        public static void OpenPatchFolder()
        {
            EditorUtility.RevealInFinder(CurrentPlatformPatchFolder);
        }

        [MenuItem("VersionFlow/调试工具/OpenDevicePatchFolder(打开设备补丁文件夹)")]
        public static void OpenDevicePatchFolder()
        {
            if (Directory.Exists(VersionFlow.PatchBundleLocalFolder))
                EditorUtility.RevealInFinder(VersionFlow.PatchBundleLocalFolder);
            else
                EditorHelper.SimpleTipsDialog($"{VersionFlow.PatchBundleLocalFolder} 文件夹不存在");
        }

        [MenuItem("VersionFlow/调试工具/InspectLocalVersionFlag(查看当前版本标记)")]
        public static void InspectLocalVersionFlag()
        {
            VersionFlow.GetLocalVersion(true).Obj.LogSelf();
        }

        [MenuItem("VersionFlow/调试工具/PreviewPatchBundle(预览本地和基础资源变动)")]
        public static void PreviewPatchBundle()
        {
            var versionObject = new VersionObject(VersionFlowConfigFactory.CurrentVersionCode());

            var baseFolder = versionObject.BasePatchFolder();
            if (!Directory.Exists(baseFolder))
            {
                EditorHelper.SimpleTipsDialog("PreviewPatchBundle", $"基础资源包 {baseFolder} 不存在！无法进行对比");
                return;
            }

            var bundlePatch = CalculateBundlePatch(baseFolder, LocalAssetBundleFolder, versionObject);

            Debug.Log(
                string.Format("total count:{0} size:{1} delta:{2}", bundlePatch.Items.Count,
                    bundlePatch.Items.Sum(x => x.SizeInByte).ToSizeSuffix(),
                    bundlePatch.Items.Sum(x => x.SizeDeltaInByte).ToSizeSuffix()));

            //            bundlePatch.Items.Sort((x, y) => y.SizeInByte.CompareTo(x.SizeInByte));
            bundlePatch.Items.Select(JsonConvert.SerializeObject).ToList().ForEach(Debug.Log);
        }

        [MenuItem("VersionFlow/调试工具/LoadCurrentArchive(加载当前归档的资源包)")]
        public static void LoadCurrentArchive()
        {
            var versionObject = new VersionObject(VersionFlowConfigFactory.CurrentVersionCode());
            var baseFolder = versionObject.BasePatchFolder();

            if (!Directory.Exists(baseFolder))
            {
                EditorHelper.SimpleTipsDialog("LoadCurrentArchive", $"基础资源包 {baseFolder} 不存在！无法进行对比");
                return;
            }

            var targetFolder = versionObject.TargetPatchFolder();
            if (!versionObject.IsBaseVersion)
            {
                if (!Directory.Exists(targetFolder))
                {
                    EditorHelper.SimpleTipsDialog("LoadCurrentArchive", $"目标版本资源档案 {versionObject} 不存在!");
                    return;
                }
            }

            if (!EditorUtility.DisplayDialog("LoadCurrentArchive",
                $"是否确定覆盖本地资源包为{versionObject}?", "ok", "cancel"))
                return;

            EditorHelper.ResetFolder(AssetBundleManager.AssetBundlesPath);
            EditorHelper.DirectoryCopy(baseFolder, LocalAssetBundleFolder, true);

            if (!versionObject.IsBaseVersion)
                EditorHelper.DirectoryCopy(targetFolder, LocalAssetBundleFolder, true);

            EditorUtility.DisplayDialog("LoadCurrentArchive", $"Done! {versionObject}", "ok");
        }

        [MenuItem("VersionFlow/ArchiveBundles(归档资源包)")]
        public static void ArchiveBundles()
        {
            var versionObject = new VersionObject(VersionFlowConfigFactory.CurrentVersionCode());
            var baseFolder = versionObject.BasePatchFolder();
            var targetFolder = "";

            if (versionObject.IsBaseVersion)
            {
                if (!Application.isBatchMode && Directory.Exists(baseFolder))
                {
                    EditorHelper.SimpleTipsDialog(
                        $"基础资源包 {baseFolder} 已经存在! 不敢随便覆盖，如果是要制作补丁资源包，请修改版本号(VersionFlowConfigFactory.CurrentVersionCode())");
                    return;
                }

                targetFolder = baseFolder;

                EditorHelper.ResetFolder(baseFolder);
                EditorHelper.DirectoryCopy(LocalAssetBundleFolder, targetFolder, true);
            }
            else
            {
                if (!Directory.Exists(baseFolder))
                {
                    var s = $"基础资源包 {baseFolder} 不存在！无法进行对比";
                    EditorHelper.SimpleTipsDialog(s);
                    throw new Exception(s);
                }

                targetFolder = versionObject.TargetPatchFolder();

                if (Directory.Exists(targetFolder))
                {
                    if (!Application.isBatchMode && !EditorHelper.SimpleEnsureDialog($"补丁资源包 {versionObject} 已经存在! 是否覆盖?"))
                        return;

                    EditorHelper.ResetFolder(targetFolder, false);
                }

                EditorHelper.PreparePath(targetFolder, true);

                var bundlePatch = CalculateBundlePatch(baseFolder, LocalAssetBundleFolder, versionObject);
                for (var i = 0; i < bundlePatch.Items.Count; i++)
                {
                    var p = bundlePatch.Items[i];
                    var fromFilePath = $"{LocalAssetBundleFolder}/{p.FileName}";
                    var toFilePath = $"{targetFolder}/{p.FileName}";

                    File.Copy(fromFilePath, toFilePath, true);
                }

                var patchFilePath = $"{targetFolder}/{VersionFlow.PatchJsonFileName}";
                File.WriteAllText(patchFilePath, JsonConvert.SerializeObject(bundlePatch, Formatting.Indented));
            }

            EditorHelper.SimpleTipsDialog("ArchiveBundles", $"Done! {versionObject}");
            EditorUtility.RevealInFinder(targetFolder);
        }

        private static BundlePatch CalculateBundlePatch(string baseFolder, string patchFolder,
            VersionObject versionObject)
        {
            var bundlePatch = new BundlePatch { Version = versionObject.ToString() };

            var baseList = VersionFlow.LoadBundleListItem(baseFolder,
                (s, p) => OnCalculateBundleProgress("base:" + s, p * 0.5f));

            var patchList = VersionFlow.LoadBundleListItem(patchFolder,
                (s, p) => OnCalculateBundleProgress("patch:" + s, 0.5f + p * 0.5f));

            foreach (var p in patchList)
            {
                var previous = baseList.Find(x => x.FileName == p.FileName);
                if (previous == null)
                {
                    p.SizeDeltaInByte = p.SizeInByte;
                    p.Info = "Add";
                    bundlePatch.Items.Add(p);
                }
                else if (previous.Hash != p.Hash)
                {
                    p.SizeDeltaInByte = p.SizeInByte - previous.SizeInByte;
                    p.Info = "Mod";
                    bundlePatch.Items.Add(p);
                }
            }

            bundlePatch.Items.Sort((x, y) => y.SizeDeltaInByte.CompareTo(x.SizeDeltaInByte));

            EditorUtility.ClearProgressBar();
            return bundlePatch;
        }

        [MenuItem("VersionFlow/Upload/PendingVersion(灰度发布)")]
        public static void UploadPendingVersion()
        {
            var config = GetCurrentFlowConfig();

            var info = $"version:{VersionFlowConfigFactory.CurrentVersionCode()}\n{config.GetFlowConfigSummery()}";

            if (!Application.isBatchMode && !EditorUtility.DisplayDialog("灰度发布", info, "ok", "cancel"))
                return;

            var tempFilePath = Path.Combine(Environment.CurrentDirectory, config.PendingVersionFileName);

            File.WriteAllText(tempFilePath, VersionFlowConfigFactory.CurrentVersionCode());

            VersionFlowUploader.Upload(config, tempFilePath);

            File.Delete(tempFilePath);
        }

        [MenuItem("VersionFlow/Upload/TrialVersion(提审发布)")]
        public static void UploadTrialVersion()
        {
            var config = GetCurrentFlowConfig();

            var info = $"version:{VersionFlowConfigFactory.CurrentVersionCode()}\n{config.GetFlowConfigSummery()}";

            if (!Application.isBatchMode && !EditorUtility.DisplayDialog("提审发布", info, "ok", "cancel"))
                return;

            var tempFilePath = Path.Combine(Environment.CurrentDirectory, config.TrialVersionFileName);

            File.WriteAllText(tempFilePath, VersionFlowConfigFactory.CurrentVersionCode());

            VersionFlowUploader.Upload(config, tempFilePath);

            File.Delete(tempFilePath);
        }

        [MenuItem("VersionFlow/Upload/PkgUrl(上传Package URL)")]
        public static void UploadPkgURL()
        {
            var config = GetCurrentFlowConfig();
            var info = $"URL:{VersionFlowConfigFactory.CurrentPkgDownloadUrl()}\n渠道标识:{VersionFlowConfigFactory.CurrentChannelTag()}\n{config.GetFlowConfigSummery()}";

            if (!Application.isBatchMode &&
                !EditorUtility.DisplayDialog("上传PkgURL", $"将会上传Package URL\n{info}", "ok", "cancel"))
                return;

            if (!Application.isBatchMode &&
                !EditorUtility.DisplayDialog("正式发布", $"请再次确认，将会上传Package URL\n{info}", "ok", "cancel")
            )
                return;

            var tempFilePath = Path.Combine(Environment.CurrentDirectory, config.PackageUrlFileName);

            File.WriteAllText(tempFilePath, VersionFlowConfigFactory.CurrentPkgDownloadUrl());

            VersionFlowUploader.Upload(config, tempFilePath, false, VersionFlowConfigFactory.CurrentChannelTag());

            File.Delete(tempFilePath);
        }

        [MenuItem("VersionFlow/Upload/Version(正式发布)")]
        public static void UploadVersion()
        {
            var config = GetCurrentFlowConfig();
            var info = $"version:{VersionFlowConfigFactory.CurrentVersionCode()}\n{config.GetFlowConfigSummery()}";

            if (!Application.isBatchMode &&
                !EditorUtility.DisplayDialog("正式发布", $"此为正式发布，执行之前需要自行确保上传Package或Patch\n{info}", "ok", "cancel"))
                return;

            if (!Application.isBatchMode &&
                !EditorUtility.DisplayDialog("正式发布", $"请再次确认，执行之前需要自行确保上传Package或Patch\n{info}", "ok", "cancel")
            )
                return;

            var tempFilePath = Path.Combine(Environment.CurrentDirectory, config.VersionFileName);

            File.WriteAllText(tempFilePath, VersionFlowConfigFactory.CurrentVersionCode());

            VersionFlowUploader.Upload(config, tempFilePath);

            File.Delete(tempFilePath);
        }

        [MenuItem("VersionFlow/Upload/Patch(上传补丁)")]
        public static void UploadPatch()
        {
            var config = GetCurrentFlowConfig();
            var versionObj = new VersionObject(VersionFlowConfigFactory.CurrentVersionCode());
            if (versionObj.IsBaseVersion)
            {
                var t = $"{versionObj} 是一个基础版本";
                EditorHelper.SimpleTipsDialog(t);
                throw new Exception(t);
            }

            var targetFolder = versionObj.TargetPatchFolder();

            if (!Directory.Exists(targetFolder))
            {
                var t = $"{targetFolder} 不存在";
                EditorHelper.SimpleTipsDialog(t);
                throw new Exception(t);
            }

            var info =
                $"version:{VersionFlowConfigFactory.CurrentVersionCode()}\n{config.GetFlowConfigSummery()}\n{targetFolder}";

            if (!Application.isBatchMode && !EditorUtility.DisplayDialog("发布补丁", info, "ok", "cancel"))
                return;

            VersionFlowUploader.Upload(config, targetFolder);
        }

        [MenuItem("VersionFlow/Upload/File(任意文件，一般是测试包)")]
        public static void UploadFile()
        {
            var config = GetCurrentFlowConfig();
            UploadFile(config);
        }

        public static void UploadFile(IVersionFlowConfig config)
        {
            var filters = new[] { "file", "*", "All files", "*" };
            var file = EditorUtility.OpenFilePanelWithFilters("选择文件", "", filters);
            if (!File.Exists(file))
                return;

            VersionFlowUploader.Upload(config, file);
        }

        public static IVersionFlowConfig GetCurrentFlowConfig()
        {
            if (VersionFlowConfigFactory == null)
            {
                EditorHelper.SimpleTipsDialog(
                    "VersionFlowEditor.cs里面的VersionFlowConfigFactory未设置，需要外部实现。推荐在InitializeOnLoad的时候对其赋值");

                return null;
            }

            var config = VersionFlowConfigFactory.CurrentFlowConfigForEditor();
            Debug.Log($"GetCurrentFlowConfig:{config.ConfigName}");
            return config;
        }

        private static string GetFlowConfigSummery(this IVersionFlowConfig config)
        {
            var uploaderConfig = "";
            try
            {
                uploaderConfig = File.ReadAllText(config.UploaderConfigFilePath);
            }
            catch (Exception e)
            {
                // Ignore
                e.LogSelf();
            }

            return
                $"ConfigName:{config.ConfigName}\nuploader:{config.UploaderType}->{config.UploaderConfigFilePath}\n{uploaderConfig}";
        }

        private static void OnCalculateBundleProgress(string name, float p)
        {
            EditorUtility.DisplayProgressBar("CalculateBundlePatch...", name, p);
        }

        private static string BasePatchFolder(this VersionObject versionObject)
        {
            return $"{CurrentPlatformPatchFolder}/{versionObject.BaseVersionStr}";
        }

        private static string TargetPatchFolder(this VersionObject versionObject)
        {
            return $"{CurrentPlatformPatchFolder}/{versionObject}";
        }
    }
}