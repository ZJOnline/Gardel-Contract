using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.VersionControl;
using UnityEngine;
using UnityEngine.U2D;

namespace GPCommon
{
    public static class AssetItemMaker
    {
        public enum ContainerType
        {
            Resources,
            BundledAsset,
        }

        public interface IAssetCodeTask
        {
            string SrcAbsolutePath { get; }
            string ConfigName { get; }
            string SearchPattern { get; }
            bool ForceCheckAssetBundle { get; }
            ContainerType Type { get; }

            string CodeClassName { get; }
            string EditorCodeClassName { get; }
            string GetLoadingPath(string itemFilePath);
        }

        public const string ConfigPath = "Assets/Etc/AssetItemTaskConfig.asset";

        public static AssetItemTaskConfig LoadConfig()
        {
            return EditorHelper.DoScriptableAsset<AssetItemTaskConfig>(ConfigPath);
        }

        [MenuItem("AssetContainer/AssetItemMaker(资源配置刷新)/All (全部)")]
        public static void UpdateAll()
        {
            UpdateAssetItem(null);
            UpdateAssetContainerCollector();
        }

        public static void UpdateAssetContainerCollector()
        {
            var configNames = LoadConfig().TaskList.Select(x => x.ConfigName).ToList();
            var path = Path.Combine(AssetContainer.ConfigFolderPath, "AssetContainerCollector.cs");
            File.WriteAllText(path, new CollectorCodeBuilder(configNames).ToString(),
                Encoding.UTF8);
        }

        public static void UpdateAssetItem(string configName) // null means all
        {
            Debug.Log("AssetItemMaker-start " + configName);

            var config = LoadConfig();
            var pendingTask = config.TaskList.Where(x => configName == null || x.ConfigName == configName).ToList();

            if (pendingTask.Count == 0)
                return;

            var allBundles = new List<string>();
            for (var i = 0; i < pendingTask.Count; i++)
            {
                var task = pendingTask[i];

                var time =
                    DebugUtils.TimeMeasure(() =>
                    {
                        try
                        {
                            EditorUtility.DisplayProgressBar("AssetCodeMaker", task.AssetPath,
                                pendingTask.PercentByIndex(i));

                            if (task.SrcAbsolutePath.IsNullOrEmpty())
                                throw new Exception("task.AbsolutePath.IsNullOrEmpty()");

                            var itemList = FindAllAssetItems(task);

                            // Check if name legal and duplicated
                            var bundles = ValidateItemList(task, itemList);
                            allBundles.AddRange(bundles);

                            var codePath = (Path.Combine(AssetContainer.ConfigFolderPath, task.CodeClassName) + ".cs")
                                .ToAbsolutePath();
                            var editorCodePath =
                                (Path.Combine(AssetContainer.ConfigFolderPath, "Editor", task.EditorCodeClassName) +
                                 ".cs").ToAbsolutePath();

                            EditorHelper.PreparePath(codePath);
                            EditorHelper.PreparePath(editorCodePath);

                            // Create or update config
                            MakeConfig(task, itemList);

                            // Write code ..
                            File.WriteAllText(codePath, new AssetCodeBuilder(task, itemList).ToString(),
                                Encoding.UTF8);

                            foreach (var apiTask in config.APIClassTaskList)
                            {
                                var apiCodePath =
                                    (Path.Combine(apiTask.OutputPath, $"{task.CodeClassName}_API") + ".cs")
                                    .ToAbsolutePath();

                                Debug.Log($"API class to {apiCodePath}");

                                EditorHelper.PreparePath(apiCodePath);

                                File.WriteAllText(apiCodePath,
                                    new AssetAPICodeBuilder(task, itemList, apiTask.NameSpace).ToString(),
                                    Encoding.UTF8);
                            }

                            File.WriteAllText(editorCodePath, new EditorAssetCodeBuilder(task).ToString(),
                                Encoding.UTF8);
                        }
                        catch (Exception e)
                        {
                            EditorUtility.ClearProgressBar();
                            EditorUtility.DisplayDialog("AssetCodeMaker", e.ToString(), "ok");
                            throw;
                        }
                    });

                Debug.LogFormat("from {0} make {1} updated, time {2}s", task.AssetPath, task.CodeClassName,
                    time / 1000.0);
            }

            var d = allBundles.GetDuplicatedItems();
            if (d.Count > 0)
            {
                EditorHelper.SimpleTipsDialog($"{d.ToDebuggingStr()} 这些bundle在多个container里面复用，不利于内存管理");
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.ClearProgressBar();

            AssetContainer.OnAssetConfigUpdated?.Invoke(configName);

            Debug.Log("AssetItemMaker-complete " + configName);
        }

        private static List<AssetItem> FindAllAssetItems(IAssetCodeTask task)
        {
            // Search all files
            var pattern = task.SearchPattern;
            var itemFilePathList = task.SrcAbsolutePath.SearchFiles(pattern, SearchOption.AllDirectories)
                .ToList();

            var itemList = new List<AssetItem>();

            // Find all sprite atlas
            var allSpriteAtlas =
                EditorHelper.SearchAssets<SpriteAtlas>(task.SrcAbsolutePath, SearchOption.AllDirectories);

            foreach (var filePath in itemFilePathList)
            {
                var itemName = Path.GetFileNameWithoutExtension(filePath);
                var assetPath = filePath.ToUnityAssetsPath();
                var importer = AssetImporter.GetAtPath(assetPath);
                var mainAssetType = AssetDatabase.GetMainAssetTypeAtPath(assetPath);

//                Debug.Log(assetPath);

                if (mainAssetType == null)
                    Debug.LogError($"{assetPath} mainAssetType is null!");

                var item = new AssetItem()
                {
                    ItemName = itemName,
                    AssetPath = assetPath,
                    AssetBundleName = importer.assetBundleName,
                    AssetTypeName = mainAssetType != null ? mainAssetType.Name : null,
                };

                if (importer is TextureImporter)
                {
                    var atlas = allSpriteAtlas.Find(x => x.GetSprite(itemName) != null);
                    if (atlas != null)
                        item.SpriteAtlasName = atlas.name;
                }

                itemList.Add(item);
            }

            return itemList;
        }

        private static void MakeConfig(IAssetCodeTask task, List<AssetItem> itemList)
        {
            var assetPath = AssetContainer.GetConfigAssetPath(task.ConfigName);
            var bundleName = AssetContainer.GetConfigBundleName(task.ConfigName);

            EditorHelper.DoScriptableAsset<AssetItemConfig>(assetPath, (t) => { t.Items = itemList; }, false);

            EditorHelper.ChangeAssetBundleName(assetPath, bundleName);
        }

        private static HashSet<string> ValidateItemList(AssetItemTaskConfig.CreatorTask task, List<AssetItem> itemList)
        {
            var duplicatedItem =
                itemList.GetDuplicatedItems(x => x.ItemName);

            if (duplicatedItem.Count > 0)
                throw new Exception(duplicatedItem.ToDebuggingStr("\n") + " \n资源名字重复了！\n" + task.ConfigName);

            var illegals = new List<AssetItem>();
            var notInBundles = new List<AssetItem>();
            var extensionBundles = new List<AssetItem>();

            var bundles = new HashSet<string>();

            for (int i = 0; i < itemList.Count; i++)
            {
                var item = itemList[i];

                if (!EditorHelper.IsLegalVariableName(item.ItemName))
                    illegals.Add(item);

                if (task.Type == ContainerType.BundledAsset && task.ForceCheckAssetBundle)
                {
                    if (item.AssetBundleName.IsNullOrEmpty())
                    {
                        notInBundles.Add(item);
                    }
                    else if (!Path.GetExtension(item.AssetBundleName).IsNullOrEmpty())
                    {
                        extensionBundles.Add(item);
                    }
                    else
                    {
                        bundles.Add(item.AssetBundleName);
                    }
                }
            }

            if (illegals.Count > 0)
                throw new Exception(illegals.ToDebuggingStr("\n") + " \n资源名字不合法！(只能使用字母数字下划线)" + task.ConfigName);

            if (notInBundles.Count > 0)
                throw new Exception(notInBundles.ToDebuggingStr("\n") + "没有指定AssetBundle！\n" + task.ConfigName);

            if (extensionBundles.Count > 0)
                throw new Exception(extensionBundles.ToDebuggingStr("\n") + "AssetBundle名字不能带后缀名，我们会在后期统一处理后缀名！\n" +
                                    task.ConfigName);

            return bundles;
        }
    }
}