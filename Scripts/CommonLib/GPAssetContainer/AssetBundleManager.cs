using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Assertions;
using Debug = UnityEngine.Debug;

namespace GPCommon
{
    public interface IAssetBundleLoader
    {
        AssetBundle Load(string bundleName);
        Task<AssetBundle> LoadAsync(string bundleName);
    }

    public class DefaultAssetBundleLoader : IAssetBundleLoader
    {
        public AssetBundle Load(string bundleName)
        {
            var path = GetLoadingPath(bundleName);
            Log(bundleName, path, false);
            var ab = AssetBundle.LoadFromFile(path);
            return ab;
        }

        public async Task<AssetBundle> LoadAsync(string bundleName)
        {
            var path = GetLoadingPath(bundleName);
            Log(bundleName, path, true);
            var request = AssetBundle.LoadFromFileAsync(path);
            await request;
            return request.assetBundle;
        }

        public virtual string GetLoadingPath(string bundleName)
        {
            return $"{AssetBundleManager.AssetBundlesPath}/{bundleName}{AssetBundleManager.AssetBundleFileExtension}";
        }

        [Conditional("LOAD_BUNDLE_LOG")]
        private void Log(string bundleName, string path, bool isAsync)
        {
            var async = isAsync ? "async" : "";
            Debug.Log($"AssetBundle load {async} {bundleName.Colored()}\nfrom:{path}");
        }
    }

    public class AssetBundleWrapper
    {
        public enum State
        {
            Unloaded,
            Loading,
            Loaded
        }

        public string BundleName { get; private set; }
        public AssetBundle Content { get; private set; }

        public HashSet<AssetBundleWrapper> DependentWrappers { get; }
        public HashSet<AssetBundleWrapper> BeDependedWrappers { get; }

        private bool _isLoading;

        public State BundleState
        {
            get
            {
                if (Content != null)
                    return State.Loaded;

                if (_isLoading)
                    return State.Loading;

                return State.Unloaded;
            }
        }

        public string ReportInfo =>
            $"{BundleName}: {BundleState} \n--->{DependentWrappers.ToDebuggingStr()}\n<---{BeDependedWrappers.ToDebuggingStr()}";

        public AssetBundleWrapper(string bundleName)
        {
            BundleName = bundleName;
            DependentWrappers = new HashSet<AssetBundleWrapper>();
            BeDependedWrappers = new HashSet<AssetBundleWrapper>();
        }

        public void InitDependencies(AssetBundleManifest manifest)
        {
            var dependent = manifest.GetAllDependencies(BundleName)
                .Select(AssetBundleManager.GetAssetBundleWrapper);

            foreach (var ab in dependent)
            {
                DependentWrappers.Add(ab);

#if CHECK_ASSETBUNDLE_REF
                if (AssetBundleManager.AssetBundleRefCheck != null)
                {
                    if (!AssetBundleManager.AssetBundleRefCheck(BundleName, ab.BundleName))
                    {
                        Debug.LogError($"检测到资源包非法引用 {BundleName} -> {ab.BundleName}, 请截图上报！");
                    }
                }
#endif

                ab.BeDependedWrappers.Add(this);
            }
        }

        public void UnLoad(bool unloadAllLoadedObjects)
        {
#if LOAD_ASSET_IN_EDITOR && UNITY_EDITOR
            return;
#endif
            if (BundleState == State.Loaded)
            {
                Content.Unload(unloadAllLoadedObjects);
                Content = null;
                _isLoading = false;
            }
            else if (BundleState == State.Loading)
            {
                throw new Exception($"AssetBundleWrapper::UnLoad failed, {BundleName}, {BundleState}");
            }
        }

        public void Load()
        {
            if (BundleState == State.Loaded)
            {
                return;
            }
            else if (BundleState == State.Unloaded)
            {
                Content = AssetBundleManager.AssetBundleLoader.Load(BundleName);
                HandleDependBundles();
            }
            else
            {
                throw new Exception($"AssetBundleWrapper::Load failed, {BundleName}, {BundleState}");
            }
        }

        public async Task LoadAsync()
        {
            while (BundleState == State.Loading)
            {
                await Awaiters.NextFrame;
            }

            if (BundleState == State.Loaded)
            {
                return;
            }

            if (BundleState == State.Unloaded)
            {
                Content = await LoadAsync(BundleName);
                await HandleDependBundlesAsync();
            }
        }

        private async Task<AssetBundle> LoadAsync(string bundleName)
        {
            _isLoading = true;
            var bundle = await AssetBundleManager.AssetBundleLoader.LoadAsync(bundleName);
            _isLoading = false;
            return bundle;
        }

        private void HandleDependBundles()
        {
            foreach (var ab in DependentWrappers)
            {
                if (ab.BundleState == State.Unloaded)
                {
                    ab.Load();
                }
            }
        }

        private async Task HandleDependBundlesAsync()
        {
            foreach (var ab in DependentWrappers)
            {
                if (ab.BundleState == State.Unloaded)
                {
                    await ab.LoadAsync();
                }
            }
        }

        public override string ToString()
        {
            return BundleName;
        }
    }

    public static class AssetBundleManager
    {
        public static readonly string AssetBundlesFolderName = "AssetBundles";
        public static readonly string AssetBundleFileExtension = ".bundle";

        public static Func<string, string, bool> AssetBundleRefCheck;

        public static string AssetBundlesPath => $"{ApplicationUtils.StreamingAssetsPath}/{AssetBundlesFolderName}";

        internal static IAssetBundleLoader AssetBundleLoader = new DefaultAssetBundleLoader();

        private static readonly Dictionary<string, AssetBundleWrapper> _bundleWrappersMap =
            new Dictionary<string, AssetBundleWrapper>();

        private static AssetBundleManifest _manifest;

        public static void SetupLoader(IAssetBundleLoader assetBundleLoader)
        {
            AssetBundleLoader = assetBundleLoader;
        }

        public static void LoadManifest()
        {
            _manifest = LoadAssetInAssetBundle<AssetBundleManifest>("AssetBundleManifest",
                AssetBundlesFolderName, true);
        }

        /// <summary>
        /// 直接抓取assetBundle里面的资源，一般限于内部使用，使用不当容易造成内存泄露
        /// 如果打算常驻内存，disposeBundle选true，但每一次调用都会占内存
        /// </summary>
        public static T LoadAssetInAssetBundle<T>(string assetPath, string bundleName, bool disposeBundle = true)
            where T : UnityEngine.Object
        {
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                return UnityEditor.AssetDatabase.LoadAssetAtPath<T>(assetPath);
            }

#if LOAD_ASSET_IN_EDITOR
                return UnityEditor.AssetDatabase.LoadAssetAtPath<T>(assetPath);
#endif

#endif

            var bundleWrapper = GetAssetBundleWrapper(bundleName);

            if (bundleWrapper.BundleState == AssetBundleWrapper.State.Unloaded)
                bundleWrapper.Load();

            var asset = bundleWrapper.Content.LoadAsset<T>(assetPath);

            if (disposeBundle)
                bundleWrapper.UnLoad(false);

            return asset;
        }

        public static List<AssetBundleWrapper> GetLoadedBundleList()
        {
            return _bundleWrappersMap.Values.ToList().FindAll(x => x.BundleState == AssetBundleWrapper.State.Loaded);
        }

        public static List<AssetBundleWrapper> GetKnownBundleList()
        {
            return _bundleWrappersMap.Values.ToList();
        }

        public static AssetBundleWrapper.State GetAssetBundleState(string bundleName)
        {
            return GetAssetBundleWrapper(bundleName).BundleState;
        }

        public static AssetBundleWrapper GetAssetBundleWrapper(string bundleName)
        {
            if (bundleName.IsNullOrEmpty())
                throw new ArgumentException("GetAssetBundleWrapper:: bundleName null");

            if (!_bundleWrappersMap.ContainsKey(bundleName))
            {
                var ab = new AssetBundleWrapper(bundleName);
                _bundleWrappersMap.Add(bundleName, ab);

                if (bundleName != AssetBundlesFolderName)
                {
                    if (_manifest != null)
                        ab.InitDependencies(_manifest);
                    else
                        throw new Exception("Call LoadManifest before use it.");
                }
            }

            return _bundleWrappersMap[bundleName];
        }

        public static async Task CacheAssetBundleAsync(string bundleName)
        {
            var bundleWrapper = GetAssetBundleWrapper(bundleName);
            await bundleWrapper.LoadAsync();
        }

        public static void CacheAssetBundle(string bundleName)
        {
            var bundleWrapper = GetAssetBundleWrapper(bundleName);
            bundleWrapper.Load();
        }
    }
}