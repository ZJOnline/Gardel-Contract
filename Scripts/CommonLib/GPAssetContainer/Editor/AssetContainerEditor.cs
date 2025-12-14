using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace GPCommon
{
    public static class AssetContainerEditor
    {
        private const string AaptOptionsTipUrl = "http://www.manew.com/blog-59758-44694.html";
        private const string GradleTempPath = "Assets/Plugins/Android/mainTemplate.gradle";

        private static string TempFolder => Path.Combine("AssetBundleEditorTemp",
            ApplicationUtils.Platform.ToString(), AssetBundleManager.AssetBundlesFolderName);
        private static string TempEncryptFolder => Path.Combine("AssetBundleEditorEncryptTemp",
            ApplicationUtils.Platform.ToString(), AssetBundleManager.AssetBundlesFolderName);

        public static bool IsBuildingAssetBundle
        {
            get { return EditorPrefs.GetInt("AssetContainerEditor_IsBuildingAssetBundle") == 1; }
            private set
            {
                EditorPrefs.SetInt("AssetContainerEditor_IsBuildingAssetBundle", value ? 1 : 0);
            }
        }

        [MenuItem("Tools/AssetItemMaker(资源配置刷新)/转移到AssetContainer菜单下啦~")]
        public static void Tips()
        {
        }

        [MenuItem("AssetContainer/ExportAssetPreloadConfig(运行时导出Asset预加载配置)")]
        public static void ExportAssetPreloadConfig()
        {
            if (!Application.isPlaying)
            {
                EditorHelper.SimpleTipsDialog("export at runtime");
                return;
            }

            var list = new List<PreloadRequestConfig>();

            AssetContainer.GetAllContainers().ForEach(x =>
            {
                var assets = x.GetAllCachedAssets();
                if (assets.Count > 0)
                {
                    list.Add(new PreloadRequestConfig()
                    {
                        ContainerName = x.ConfigName,
                        AssetList = assets
                    });
                }
            });

            var outputFolder = EditorUtility.OpenFolderPanel("Output path", "", "");
            if (outputFolder.IsNullOrEmpty())
                return;

            var path = Path.Combine(outputFolder, "preloadConfig.json");
            File.WriteAllText(path, JsonConvert.SerializeObject(list, Formatting.Indented));
            Debug.Log($"导出成功！{path}");
            EditorUtility.RevealInFinder(path);
        }

        [MenuItem("AssetContainer/ExportRuntimeABInfo(运行时导出所有ab包状态)")]
        public static void ExportRuntimeBundleInfo()
        {
            if (!Application.isPlaying)
            {
                EditorHelper.SimpleTipsDialog("export at runtime");
                return;
            }

            var outputFolder = EditorUtility.OpenFolderPanel("Output path", "", "");
            if (outputFolder.IsNullOrEmpty())
                return;

            var path = Path.Combine(outputFolder, $"runtimeBundleInfo_{DateTimeUtils.DefaultNowDateTimeStr}.txt");

            var sb = new StringBuilder();
            AssetBundleManager.GetKnownBundleList().ToList().GroupBy(x => x.BundleState).Reverse()
                .SelectMany(x => x.ToList()).ToList().ForEach(x =>
                {
                    sb.AppendLine(x.ReportInfo);
                    sb.AppendLine();
                });

            File.WriteAllText(path, sb.ToString());
            Debug.Log($"导出成功！{path}");

            EditorUtility.RevealInFinder(path);
        }

        [MenuItem("AssetContainer/UpdateLocal(更新本地资源包)")]
        public static void UpdateLocal()
        {
            _Update(false);
        }

        [MenuItem("AssetContainer/FullyUpdateLocal(全量更新本地资源包)")]
        public static void FullyUpdateLocal()
        {
            _Update(true);
        }

        [MenuItem("AssetContainer/CopyAssetBundlesFromTemp")]
        public static void CopyAssetBundlesFromTemp()
        {
            if (!EditorUtility.DisplayDialog("Tips",
                $"准备从{TempFolder} copy 到本地 {AssetBundleManager.AssetBundlesPath}，确定覆盖? (这个步骤在刷新资源包的时候会自动执行)", "ok",
                "cancel"))
                return;
            _Copy();
        }
       
        private static void _Copy(bool isEncrypt = false)
        { 
            if (isEncrypt)
            {
                _Encrypt();
            }
            var srcFolder = isEncrypt ? TempEncryptFolder : TempFolder;
            EditorHelper.ResetFolder(AssetBundleManager.AssetBundlesPath, true);
            EditorHelper.DirectoryCopy(srcFolder, AssetBundleManager.AssetBundlesPath, true);

            // Add Extension
            //var files = Directory.GetFiles(AssetBundleManager.AssetBundlesPath);
            //foreach (var a in files)
            //{
            //    if (!a.Contains("."))
            //    {
            //        File.Move(a, $"{a}{AssetBundleManager.AssetBundleFileExtension}");
            //    }
            //}

            AssetDatabase.Refresh();
        }

        private static void _Update(bool isFully)
        {
            if (!File.Exists(GradleTempPath))
            {
                if (!EditorUtility.DisplayDialog("AssetBundleEditor",
                    $"检测到你尚未配置{GradleTempPath}，使用gradle模式打包可能会出现AaptOptions长度越界的问题，是否继续?", "continue", "cancel"))
                {
                    Application.OpenURL(AaptOptionsTipUrl);
                    return;
                }
            }

            // Make sure all asset has been saved
            AssetDatabase.SaveAssets();

            try
            {
                IsBuildingAssetBundle = true;

                EditorUtility.DisplayProgressBar("Tip", $"BuildAssetBundles... {TempFolder}", 0f);
                if (isFully)
                    EditorHelper.ResetFolder(TempFolder);
                else
                    EditorHelper.PreparePath(TempFolder, true);

                var options = BuildAssetBundleOptions.ChunkBasedCompression |
                              BuildAssetBundleOptions.StrictMode |
                              BuildAssetBundleOptions.DeterministicAssetBundle;

                if (isFully)
                    options |= BuildAssetBundleOptions.ForceRebuildAssetBundle;

                Debug.Log(options);
                var info =
                    BuildPipeline.BuildAssetBundles(
                        TempFolder, options,
                        EditorUserBuildSettings.activeBuildTarget);

                Debug.Log("BuildAssetBundles return result: " + info);

                if (info == null)
                    throw new Exception("资源包创建失败，请查看Console报错");
            }
            catch (Exception e)
            {
                EditorUtility.ClearProgressBar();
                EditorUtility.DisplayDialog("AssetBundleEditor", e.ToString(), "ok");
                IsBuildingAssetBundle = false;
                throw;
            }

            IsBuildingAssetBundle = false;
       
            _Copy();
            EditorUtility.ClearProgressBar();
        }

        private static void _Encrypt()
        {
            EditorHelper.ResetFolder(TempEncryptFolder);

            // Get the subdirectories for the specified directory.
            var dir = new DirectoryInfo(TempFolder);
            if (!dir.Exists)
            {
                throw new DirectoryNotFoundException(
                    "Source directory does not exist or could not be found: "
                    + TempFolder);
            }

            var files = dir.GetFiles();
            for (var i = 0; i < files.Length; i++)
            {
                var file = files[i];
                var fileName = file.Name;
                if (fileName.EndsWith(".manifest"))
                    continue;

                var encryptFileName = Path.Combine(TempEncryptFolder, fileName);
                EditorUtility.DisplayProgressBar("DirectoryCopy...", encryptFileName, files.PercentByIndex(i));

                var data = File.ReadAllBytes(file.FullName);
                using (var stream = new AssetBundleStream(encryptFileName, FileMode.Create, FileAccess.Write, FileShare.None, 4 * 1024, false))
                {
                    stream.Write(data, 0, data.Length);
                }
            }

            EditorUtility.ClearProgressBar();
        }
    }
}