using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Assertions;
using Debug = UnityEngine.Debug;
using Object = UnityEngine.Object;

namespace GPCommon
{
    public class BundleAssetContainer : AssetContainer
    {
        public bool IsBusy => _curAsyncTask > 0;
        private int _curAsyncTask = 0;

        public BundleAssetContainer(string configName) : base(configName)
        {
            _bundleRefTable = new Dictionary<string, List<string>>();
            _whiteList = new HashSet<string>();
        }

        public override async Task CacheAssetAsync(string assetName)
        {
            if (HasCached(assetName))
                return;

#if LOAD_ASSET_IN_EDITOR && UNITY_EDITOR
            CacheAssetInEditor(assetName);
            return;
#endif
            var bundleName = GetBundleName(assetName);
            var bundleWrapper = AssetBundleManager.GetAssetBundleWrapper(bundleName);

            _curAsyncTask++;
            while (true)
            {
                if (bundleWrapper.BundleState == AssetBundleWrapper.State.Loading ||
                    LoadingAssets.Contains(assetName))
                {
                    await Awaiters.NextFrame;
                    continue;
                }

                if (bundleWrapper.BundleState == AssetBundleWrapper.State.Unloaded)
                {
                    await bundleWrapper.LoadAsync();
                    continue;
                }

                if (!HasCached(assetName))
                {
                    LoadingAssets.Add(assetName);
                    var assetPath = GetLoadingPath(assetName);
                    var asset = await bundleWrapper.Content.LoadAssetAsync(assetPath);
                    LoadingAssets.Remove(assetName);
                    AddToCache(assetName, asset);
                    continue;
                }

                _curAsyncTask--;
                break;
            }
        }

        public override void CacheAsset(string assetName)
        {
            if (HasCached(assetName))
                return;

            if (LoadingAssets.Contains(assetName))
                throw new Exception(
                    $"{ConfigName} BundledAssetContainer::CacheAsset when loading asset -> {assetName}");

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                CacheAssetInEditor(assetName);
                return;
            }

#if LOAD_ASSET_IN_EDITOR
            CacheAssetInEditor(assetName);
            return;
#endif

#endif

            var bundleName = GetBundleName(assetName);
            var bundleWrapper = AssetBundleManager.GetAssetBundleWrapper(bundleName);

            if (bundleWrapper.BundleState == AssetBundleWrapper.State.Loading)
                throw new Exception(
                    $"{ConfigName} BundledAssetContainer::CacheAsset when loading bundle -> {bundleName}");

            if (bundleWrapper.BundleState == AssetBundleWrapper.State.Unloaded)
                bundleWrapper.Load();

            var assetPath = GetLoadingPath(assetName);
            var asset = bundleWrapper.Content.LoadAsset(assetPath);

            AddToCache(assetName, asset);
        }

        private void CacheAssetInEditor(string assetName)
        {
#if UNITY_EDITOR
            var editorAsset = UnityEditor.AssetDatabase.LoadMainAssetAtPath(GetLoadingPath(assetName));
            if (editorAsset is Texture2D) // Special case, Both have texture 2d and sprite, choose sprite.
            {
                var spr = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(GetLoadingPath(assetName));
                if (spr != null)
                    editorAsset = spr;
            }

            AddToCache(assetName, editorAsset);
#endif
        }

        public string GetBundleName(string assetName)
        {
            AssetItem item;
            AssetsDic.TryGetValue(assetName, out item);

            if (item == null)
                throw new Exception($"{ConfigName} GetBundleName:{assetName} item not found!");

            if (item.AssetBundleName.IsNullOrEmpty())
                throw new Exception($"{ConfigName} GetBundleName:{assetName} asset bundle not found!");

            return item.AssetBundleName;
        }

        public override string GetLoadingPath(string assetName)
        {
            if (!AssetsDic.ContainsKey(assetName))
                throw new Exception($"{ConfigName} GetLoadingPath::{assetName} 资源路径找不到，可能是忘了刷新资源配置");

            return AssetsDic[assetName].AssetPath;
        }

        public void KillBundle(string bundleName, bool unloadAllLoadedObjects)
        {
#if LOAD_ASSET_IN_EDITOR && UNITY_EDITOR
            return;
#endif
            KillBundle(AssetBundleManager.GetAssetBundleWrapper(bundleName), unloadAllLoadedObjects);
        }

        public async void KillBundle(AssetBundleWrapper bundleWrapper, bool unloadAllLoadedObjects)
        {
#if LOAD_ASSET_IN_EDITOR && UNITY_EDITOR
            return;
#endif
            while (IsBusy)
                await Awaiters.NextFrame;

            BundleAssets[bundleWrapper.BundleName].Select(y => y.ItemName).ToList().ForEach(RemoveCachedAsset);
            bundleWrapper.UnLoad(unloadAllLoadedObjects);
        }

        #region Assetbundle GC

        private readonly Dictionary<string, List<string>> _bundleRefTable;
        private bool _autoGC;
        private HashSet<string> _whiteList;

        public BundleAssetContainer SetAutoGC(bool autoGC)
        {
            _autoGC = autoGC;
            return this;
        }

        public BundleAssetContainer SetGCWhiteList(HashSet<string> whiteList)
        {
            _whiteList = whiteList;
            return this;
        }

        public void SetGameObjectBundleRef(GameObject target, string bundleName, string keyInfo = null)
        {
            if (target.GetComponent<GameObjectBundleRef>() == null)
                target.AddComponent<GameObjectBundleRef>().Set(bundleName, ConfigName, keyInfo);
        }

        public void RetainAssetBundle(string bundleName, string keyInfo = null)
        {
            if (!_bundleRefTable.ContainsKey(bundleName))
                _bundleRefTable.Add(bundleName, new List<string>());

            _bundleRefTable[bundleName].Add(keyInfo);
        }

        public void ReleaseAssetBundle(string bundleName, string keyInfo = null)
        {
            if (!_bundleRefTable.ContainsKey(bundleName))
            {
                Debug.LogError($"ReleaseAssetBundle:: bundleName not found! {bundleName} {keyInfo}");
                return;
            }

            var retainList = _bundleRefTable[bundleName];

            if (!retainList.Contains(keyInfo))
            {
                Debug.LogError($"ReleaseAssetBundle:: keyInfo not found! {bundleName} {keyInfo}");
                return;
            }

            retainList.Remove(keyInfo);

            if (_autoGC && retainList.Count == 0)
            {
                ExecuteAssetBundleGC();
            }
        }

        public override string ReportDetailInfo()
        {
            var sb = new StringBuilder();

            var bundleList = AssetBundleManager.GetLoadedBundleList().Where(x => BundleAssets.ContainsKey(x.BundleName))
                .Select(x => x.BundleName);

            Action action = null;
            foreach (var name in bundleList)
            {
                if (_bundleRefTable.ContainsKey(name))
                {
                    var list = _bundleRefTable[name];
                    sb.AppendLine($"{name}:{list.Count}:{list.ToDebuggingStr()}\n");
                }
                else
                {
                    action += () => { sb.AppendLine($"-> {name} <-\n"); };
                }
            }

            sb.AppendLine();

            action?.Invoke();

            sb.AppendLine($"IsBusy:{IsBusy}");

            return sb.ToString();
        }

        public async void ExecuteAssetBundleGC()
        {
#if LOAD_ASSET_IN_EDITOR && UNITY_EDITOR
            Debug.Log("ExecuteAssetBundleGC");
            return;
#endif
            while (IsBusy)
                await Awaiters.NextFrame;

            var pendingKill = _bundleRefTable.Keys.Where(x => !_whiteList.Contains(x) && _bundleRefTable[x].Count == 0)
                .Select(AssetBundleManager.GetAssetBundleWrapper);

            var killSet = new HashSet<AssetBundleWrapper>(pendingKill);
            var lookup = killSet.ToLookup(x => CanUnload(x, killSet));

            var canUnload = lookup[true].ToList();
            var others = lookup[false];

            foreach (var x in canUnload)
            {
                _bundleRefTable.Remove(x.BundleName);
                KillBundle(x, true);
            }

#if LOAD_BUNDLE_LOG
            Debug.Log(
                $"AssetBundleGC:{canUnload.ToDebuggingStr().Colored()} {others.ToDebuggingStr().Colored("red")}");
#endif
        }

        private bool CanUnload(AssetBundleWrapper target, HashSet<AssetBundleWrapper> pendingKill)
        {
            if (target.BundleState != AssetBundleWrapper.State.Loaded)
                return false;

            var open = new HashSet<AssetBundleWrapper>();
            var close = new HashSet<AssetBundleWrapper>();

            open.Add(target);
            while (open.Count > 0)
            {
                var t = open.First();
                if (!pendingKill.Contains(t))
                    return false;

                open.Remove(t);
                close.Add(t);

                open.UnionWith(t.BeDependedWrappers.Where(x =>
                    x.BundleState == AssetBundleWrapper.State.Loaded && !open.Contains(x) && !close.Contains(x)));
            }

            return true;
        }

        #endregion
    }
}