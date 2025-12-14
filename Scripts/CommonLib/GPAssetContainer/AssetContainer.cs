using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.U2D;
using Object = UnityEngine.Object;

namespace GPCommon
{
    [Serializable]
    public class PreloadRequestConfig
    {
        public string ContainerName;
        public List<string> AssetList;
    }

    public class PreloadRequest
    {
        public AssetContainer Container;
        public List<string> AssetNames;

        public PreloadRequest()
        {
        }

        public PreloadRequest(PreloadRequestConfig config)
        {
            Container = AssetContainer.GetContainerByName(config.ContainerName);
            AssetNames = config.AssetList;
        }

        public override string ToString()
        {
            var count = AssetNames != null ? AssetNames.Count : 0;
            return $"PreloadRequest {Container} {count}";
        }
    }

    public abstract class AssetContainer
    {
        public const string ConfigBundleNamePrefix = "assetcontainer";
        public const string ConfigFolderPath = "Assets/Etc/AssetContainer_Auto";

        #region Injected by AssetContainerCollector.cs at runtime

        public static Func<string, AssetContainer> GetContainerByName;
        public static Func<List<AssetContainer>> GetAllContainers;
        public static Func<List<Type>> GetAllContainerTypes;

        #endregion

        #region Asset Preload Utils

        public static async Task PreLoadContainers(Action<float, string> onProgress, params PreloadRequest[] requests)
        {
            var total = requests.Sum(x => x.AssetNames.Count);
            var current = 0;

            foreach (var r in requests)
            {
                if (r == null) continue;

                await r.Container.CacheAssetsAsync(r.AssetNames,
                    (p, s) => { onProgress(current++ / (float) total, s); });
            }
        }

        public static List<PreloadRequest> CreateRequestsByBundleList(List<string> bundleList,
            params AssetContainer[] containers)
        {
            var requests = new List<PreloadRequest>();
            var bundleSet = new HashSet<string>(bundleList.Select(x => x.ToLower()));

            foreach (var x in containers)
            {
                requests.Add(new PreloadRequest()
                {
                    Container = x,
                    AssetNames = x.BundleAssets.Keys.Where(bundleSet.Contains).SelectMany(y => x.BundleAssets[y])
                        .Select(z => z.ItemName).ToList()
                });
            }

            return requests;
        }

        #endregion

        public static string GetConfigAssetPath(string configName)
        {
            return $"{ConfigFolderPath}/{configName}.asset";
        }

        public static string GetConfigBundleName(string configName)
        {
            return $"{ConfigBundleNamePrefix}_{configName}".ToLower();
        }

        public Dictionary<string, AssetItem> AssetsDic { get; private set; }
        public List<string> AssetsList { get; private set; }
        public Dictionary<string, List<AssetItem>> BundleAssets { get; private set; }

        public GameObjectPool Pool => _pool;

        public GameObject Inspector;

        public readonly string ConfigName;

        protected readonly HashSet<string> LoadingAssets;

        private readonly Dictionary<Type, string> _defaultAssetTable;
        private readonly Dictionary<string, Object> _cachedAssets;

        private Action<Object, string, bool> _getAssetCallback;
        private GameObjectPool _pool;

#if UNITY_EDITOR
        public static Action<string> OnAssetConfigUpdated; // Called from AssetItemMaker
#endif

        protected AssetContainer(string configName)
        {
            ConfigName = configName;

            LoadingAssets = new HashSet<string>();

            _cachedAssets = new Dictionary<string, Object>();
            _defaultAssetTable = new Dictionary<Type, string>();

            LoadAssetConfig(ConfigName);

#if UNITY_EDITOR
            OnAssetConfigUpdated += LoadAssetConfig;
#endif
        }

        #region Setup Container

        public AssetContainer InitInspector()
        {
            if (Inspector != null)
                return this;

            Inspector = new GameObject($"[AssetContainer: {ConfigName}]");
            Inspector.AddComponent<AssetContainerComponent>().Container = this;

            Object.DontDestroyOnLoad(Inspector);

            return this;
        }

        public AssetContainer SetDefaultAsset<T>(string assetName) where T : Object
        {
            var t = typeof(T);

            if (!_defaultAssetTable.ContainsKey(t))
                _defaultAssetTable.Add(t, assetName);
            else
                throw new Exception($"Default {t} asset is already exist: {_defaultAssetTable[t]}");

            return this;
        }

        public AssetContainer EnableGameObjectPool(ICacheProcessor cacheProcessor = null)
        {
            if (Inspector == null)
                InitInspector();

            if (cacheProcessor == null)
            {
                _pool = GameObjectPool.CreateSetActivePool(ConfigName, Inspector.transform);
            }
            else
            {
                _pool = GameObjectPool.CreateRaw(ConfigName, Inspector.transform);
                _pool.CacheProcessor = cacheProcessor;
            }

            return this;
        }

        public AssetContainer SetGetAssetCallback(Action<Object, string, bool> getAssetCallback)
        {
            _getAssetCallback = getAssetCallback;
            return this;
        }

        #endregion

        #region User Interface

        public bool IsInContainer(string assetName)
        {
            return !assetName.IsNullOrEmpty() && AssetsDic.ContainsKey(assetName);
        }
        
        public async Task<T> GetAssetAsync<T>(string assetName, Transform trans = null, bool dontInstantiate = false)
            where T : Object
        {
            if (assetName.IsNullOrEmpty())
                return default(T);

            HandleDefaultAsset<T>(ref assetName);

            await CacheAssetAsync(assetName);

            var obj = _GetAssetFromCache<T>(assetName, trans, dontInstantiate);

            _getAssetCallback?.Invoke(obj, assetName, dontInstantiate);

            return obj;
        }

        public T GetAsset<T>(string assetName, Transform trans = null, bool dontInstantiate = false) where T : Object
        {
            if (assetName.IsNullOrEmpty())
                return default(T);

            HandleDefaultAsset<T>(ref assetName);
            
            CacheAsset(assetName);

            var obj = _GetAssetFromCache<T>(assetName, trans, dontInstantiate);

            _getAssetCallback?.Invoke(obj, assetName, dontInstantiate);

            return obj;
        }

        public void ClearGameObjectPool()
        {
            if (_pool != null)
                _pool.ClearAll();
        }

        public void ReleaseToGameObjectPool(GameObject instance)
        {
            if (instance == null)
                return;

            if (_pool != null)
            {
                _pool.Release(instance);
            }
            else
            {
                Object.Destroy(instance);

                Debug.LogError(
                    $"AssetContainer:Release {instance.name} in {this} but GameObject pool not found, please call 'EnableGameObjectPool' first");
            }
        }

        public async Task CacheAssetsAsync(List<string> assetNames, Action<float, string> onProgress = null)
        {
            for (var i = 0; i < assetNames.Count; i++)
            {
                var res = assetNames[i];
                onProgress?.Invoke((float) i / assetNames.Count, res);

                try
                {
                    await CacheAssetAsync(res);
                }
                catch (Exception e)
                {
                    Debug.LogError($"preload {res} failed\n{e}");
                }
            }
        }

        public void RemoveCachedAsset(string assetName)
        {
            if (!HasCached(assetName)) return;

            var t = _cachedAssets[assetName];
            if (t is GameObject && _pool != null)
            {
                _pool.ClearOnePrefab((GameObject) t);
            }

            _cachedAssets.Remove(assetName);
        }

        public List<string> GetAllCachedAssets()
        {
            return _cachedAssets.Keys.ToList();
        }

        public virtual async Task CacheAssetAsync(string assetName)
        {
            throw new NotImplementedException();
        }

        public virtual void CacheAsset(string assetName)
        {
            throw new NotImplementedException();
        }

        public virtual string GetLoadingPath(string assetName)
        {
            throw new NotImplementedException();
        }

        public virtual string ReportDetailInfo()
        {
            throw new NotImplementedException();
        }

        #endregion

        private void LoadAssetConfig(string config)
        {
            if (config != null && config != ConfigName)
                return;

            var assetPath = GetConfigAssetPath(ConfigName);
            var bundleName = GetConfigBundleName(ConfigName);

            var configAsset = AssetBundleManager
                .LoadAssetInAssetBundle<AssetItemConfig>(assetPath, bundleName, true);

            if (configAsset == null)
                throw new Exception($"{assetPath} not found, bundle:{bundleName}!");

            AssetsList = new List<string>();
            AssetsDic = new Dictionary<string, AssetItem>();
            BundleAssets = new Dictionary<string, List<AssetItem>>();

            foreach (var item in configAsset.Items)
            {
                AssetsList.Add(item.ItemName);
                AssetsDic.Add(item.ItemName, item);

                if (!item.AssetBundleName.IsNullOrEmpty())
                {
                    if (!BundleAssets.ContainsKey(item.AssetBundleName))
                    {
                        BundleAssets.Add(item.AssetBundleName, new List<AssetItem>());
                    }

                    BundleAssets[item.AssetBundleName].Add(item);
                }
            }

#if UNITY_EDITOR
            Debug.Log($"LoadAssetConfig Success! {ConfigName}");
#endif
        }

        private T _GetAssetFromCache<T>(string assetName, Transform trans, bool dontInstantiate)
            where T : Object
        {
            var cachedAsset = _cachedAssets[assetName];

#if UNITY_EDITOR
            if (!Application.isPlaying) // Handle editor use
            {
                if (typeof(T).IsSubclassOf(typeof(Component)) && (cachedAsset is GameObject))
                {
                    return ((GameObject) cachedAsset).GetComponent<T>();
                }

                return cachedAsset as T;
            }
#endif

            if (typeof(T).IsSubclassOf(typeof(Component)))
            {
                return _GetAssetFromCache<GameObject>(assetName, trans, dontInstantiate).GetComponent<T>();
            }
            else if (!dontInstantiate && cachedAsset is GameObject)
            {
                if (typeof(T) == (typeof(GameObject)))
                {
                    if (_pool != null)
                        return _pool.Get(cachedAsset as GameObject, trans) as T;
                    else
                        return Object.Instantiate(cachedAsset as GameObject, trans) as T;
                }

                throw new Exception($"fetching {typeof(T)} from a GameObject prefab {assetName} is not allowed");
            }
            else
            {
                return cachedAsset as T;
            }
        }

        private string HandleDefaultAsset<T>(ref string assetName) where T : Object
        {
            if (AssetsDic.ContainsKey(assetName))
                return assetName;

            var t = typeof(T);

            string defaultAsset;
            _defaultAssetTable.TryGetValue(t, out defaultAsset);

            if (string.IsNullOrEmpty(defaultAsset))
            {
                throw new Exception(
                    $"{assetName} not found in {ConfigName}, and haven't set default asset for {t} yet.");
            }

            Debug.LogWarning(
                $"AssetContainer {assetName} not found in {ConfigName}, use default asset {_defaultAssetTable} instead!");

            return defaultAsset;
        }

        protected bool HasCached(string assetName)
        {
            return _cachedAssets.ContainsKey(assetName);
        }

        protected void AddToCache(string assetName, Object loadedAsset)
        {
            if (loadedAsset == null)
            {
                throw new Exception(
                    $"AddToCache: {assetName}资源找不到。是因为资源配置的路径和实际路径不一致，建议重新刷新资源配置");
            }

            _cachedAssets.Add(assetName, loadedAsset);
        }

        public override string ToString()
        {
            return ConfigName;
        }
    }
}