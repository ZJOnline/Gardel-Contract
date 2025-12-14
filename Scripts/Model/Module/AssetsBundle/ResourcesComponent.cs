using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ETModel
{
    public class ABInfo
    {
        private int refCount;
        public string Name { get; }

        public int RefCount
        {
            get
            {
                return this.refCount;
            }
            set
            {
                //Log.Debug($"{this.Name} refcount: {value}");
                this.refCount = value;
            }
        }

        public AssetBundle AssetBundle { get; set; }

        public bool IsLoading { get; set; }

        public ABInfo(string name, AssetBundle ab)
        {
            this.Name = name;
            this.AssetBundle = ab;
            this.RefCount = 1;
            //Log.Debug($"load assetbundle: {this.Name}");
        }

        public void Dispose()
        {
            if (this.AssetBundle != null)
            {
                this.AssetBundle.Unload(true);
                this.AssetBundle = null;
            }
        }

        //public override void Dispose()
        //{
        //    if (this.IsDisposed)
        //    {
        //        return;
        //    }

        //    base.Dispose();

        //    //Log.Debug($"desdroy assetbundle: {this.Name}");

        //    if (this.AssetBundle != null)
        //    {
        //        this.AssetBundle.Unload(true);
        //    }
        //}
    }

    // 用于字符串转换，减少GC
    public static class AssetBundleHelper
    {
        public static readonly Dictionary<int, string> IntToStringDict = new Dictionary<int, string>();

        public static readonly Dictionary<string, string> StringToABDict = new Dictionary<string, string>();

        public static readonly Dictionary<string, string> BundleNameToLowerDict = new Dictionary<string, string>()
        {
            { "AssetBundles", "AssetBundles" }
        };
        public static readonly Dictionary<string, string> PrefabNameToLowerDict = new Dictionary<string, string>();

        // 缓存包依赖，不用每次计算
        public static Dictionary<string, string[]> DependenciesCache = new Dictionary<string, string[]>();

        public static string IntToString(this int value)
        {
            string result;
            if (IntToStringDict.TryGetValue(value, out result))
            {
                return result;
            }

            result = value.ToString();
            IntToStringDict[value] = result;
            return result;
        }

        public static string StringToAB(this string value)
        {
            string result;
            if (StringToABDict.TryGetValue(value, out result))
            {
                return result;
            }

            result = value + ".unity3d";
            StringToABDict[value] = result;
            return result;
        }

        public static string IntToAB(this int value)
        {
            return value.IntToString().StringToAB();
        }

        public static string BundleNameToLower(this string value)
        {
            string result;
            if (BundleNameToLowerDict.TryGetValue(value, out result))
            {
                return result;
            }

            result = value.ToLower();
            BundleNameToLowerDict[value] = result;
            return result;
        }

        public static string PrefabNameToLower(this string value)
        {
            string result;
            if (PrefabNameToLowerDict.TryGetValue(value, out result))
            {
                return result;
            }

            result = value.ToLower();
            PrefabNameToLowerDict[value] = result;
            return result;
        }

        private static string[] GetDependencies(string assetBundleName)
        {
            string[] dependencies = new string[0];
            if (DependenciesCache.TryGetValue(assetBundleName, out dependencies))
            {
                return dependencies;
            }
            if (!Define.IsAsync)
            {
#if UNITY_EDITOR
                dependencies = AssetDatabase.GetAssetBundleDependencies(assetBundleName, true);
#endif
            }
            else
            {
                dependencies = ResourcesComponent.AssetBundleManifestObject.GetAllDependencies(assetBundleName);
            }
            DependenciesCache.Add(assetBundleName, dependencies);
            return dependencies;
        }

        public static Dictionary<string, string[]> _cacheBundleDependencies = new Dictionary<string, string[]>();
        public static string[] GetSortedDependencies(string assetBundleName)
        {
            if (_cacheBundleDependencies.TryGetValue(assetBundleName, out string[] dependencies))
                return dependencies;
            else
            {
                Dictionary<string, int> info = new Dictionary<string, int>();
                List<string> parents = new List<string>();
                CollectDependencies(parents, assetBundleName, info);
                string[] ss = info.OrderBy(x => x.Value).Select(x => x.Key).ToArray();
                _cacheBundleDependencies.Add(assetBundleName, ss);
                return ss;
            }

        }

        private static void CollectDependencies(List<string> parents, string assetBundleName, Dictionary<string, int> info)
        {
            parents.Add(assetBundleName);
            string[] deps = GetDependencies(assetBundleName);
            foreach (string parent in parents)
            {
                if (!info.TryGetValue(parent, out int value))
                {
                    info[parent] = 0;
                }
                info[parent] = value + deps.Length;
            }


            foreach (string dep in deps)
            {
                if (parents.Contains(dep))
                {
                    throw new Exception($"包有循环依赖，请重新标记: {assetBundleName} {dep}");
                }
                CollectDependencies(parents, dep, info);
            }
            parents.RemoveAt(parents.Count - 1);
        }
    }


    public class ResourcesComponent : Component
    {
        #region AssetBundleLoader
        public enum AssetBundleLoadEnum
        {
            FromFile,
            FromStream,
            FromMemory,
        }
        private IAssetBundleLoader _assetbundleLoader;
        public AssetBundleLoadEnum AssetBundleLoadType
        {
            set
            {
                switch (value)
                {
                    case AssetBundleLoadEnum.FromFile:
                        _assetbundleLoader = new AssetBundleLoader_FromFile();
                        break;
                    case AssetBundleLoadEnum.FromStream:
                        _assetbundleLoader = new AssetBundleLoader_FromStream();
                        break;
                    case AssetBundleLoadEnum.FromMemory:
                        _assetbundleLoader = new AssetBundleLoader_FromMemory();
                        break;
                }
            }
        }
        #endregion

        public static AssetBundleManifest AssetBundleManifestObject { get; set; }

        private readonly Dictionary<string, Dictionary<string, UnityEngine.Object>> resourceCache = new Dictionary<string, Dictionary<string, UnityEngine.Object>>();

        private readonly Dictionary<string, ABInfo> bundles = new Dictionary<string, ABInfo>();

        public ResourcesComponent()
        {
            AssetBundleLoadType = AssetBundleLoadEnum.FromFile;
        }

        public List<ABInfo> GetBundlesInfo()
        {
            return bundles.Values.ToList();
        }

        public override void Dispose()
        {
            if (this.IsDisposed)
            {
                return;
            }

            base.Dispose();

            foreach (var abInfo in this.bundles)
            {
                //abInfo.Value?.AssetBundle?.Unload(true);
                abInfo.Value?.Dispose();
            }

            this.bundles.Clear();
            this.resourceCache.Clear();
        }

        public UnityEngine.Object GetAsset(string bundleName, string prefab)
        {
            prefab = prefab.PrefabNameToLower();
            Dictionary<string, UnityEngine.Object> dict;
            if (!this.resourceCache.TryGetValue(bundleName.BundleNameToLower(), out dict))
            {
                //throw new Exception($"not found asset: {bundleName} {prefab}");
                Debug.LogError($"not found bundle: {bundleName} {prefab}");
                return null;
            }

            UnityEngine.Object resource = null;
            if (!dict.TryGetValue(prefab, out resource))
            {
                //throw new Exception($"not found asset: {bundleName} {prefab}");
                Debug.LogError($"not found asset: {bundleName} {prefab}");
                return null;
            }

            return resource;
        }

        public Dictionary<string, UnityEngine.Object> GetAssets(string bundleName)
        {
            return this.resourceCache[bundleName.BundleNameToLower()];
        }

        public async void UnloadBundle(string assetBundleName, int count = 1)
        {
            assetBundleName = assetBundleName.BundleNameToLower();

            string[] dependencies = AssetBundleHelper.GetSortedDependencies(assetBundleName);
      
            //Log.Debug($"-----------dep unload {assetBundleName} dep: {dependencies.ToList().ListToString()}");
            foreach (string dependency in dependencies)
            {
                await this.UnloadOneBundle(dependency, count);
            }
        }

        private async ETTask UnloadOneBundle(string assetBundleName, int count)
        {
            assetBundleName = assetBundleName.BundleNameToLower();
            //DebugString(assetBundleName, "UnloadOneBundle");
            ABInfo abInfo;
            if (!this.bundles.TryGetValue(assetBundleName, out abInfo))
            {
                Debug.LogError($"not found assetBundle: {assetBundleName}");
                return;
            }
            //Log.Debug($"start unload: {assetBundleName}");
            while (abInfo.IsLoading) await Awaiters.NextFrame;

            //Log.Debug($"---------- unload one bundle {assetBundleName} refcount: {abInfo.RefCount - count}");
            abInfo.RefCount -= count;

            if (abInfo.RefCount > 0)
            {
                return;
            }


            this.bundles.Remove(assetBundleName);
            abInfo.Dispose();
            //Log.Debug($"cache count: {this.cacheDictionary.Count}");
        }

        /// <summary>
        /// 同步加载assetbundle
        /// </summary>
        /// <param name="assetBundleName"></param>
        /// <returns></returns>
        public void LoadBundle(string assetBundleName)
        {
            assetBundleName = assetBundleName.BundleNameToLower();
            string[] dependencies = AssetBundleHelper.GetSortedDependencies(assetBundleName);
            //Log.Debug($"-----------dep load {assetBundleName} dep: {dependencies.ToList().ListToString()}");
            foreach (string dependency in dependencies)
            {
                if (string.IsNullOrEmpty(dependency))
                {
                    continue;
                }
                this.LoadOneBundle(dependency);
            }
        }

        public void AddResource(string bundleName, string assetName, UnityEngine.Object resource)
        {
            assetName = assetName.PrefabNameToLower();
            Dictionary<string, UnityEngine.Object> dict;
            if (!this.resourceCache.TryGetValue(bundleName.BundleNameToLower(), out dict))
            {
                dict = new Dictionary<string, UnityEngine.Object>();
                this.resourceCache[bundleName] = dict;
            }

            dict[assetName] = resource;
        }

        public string[] GetBundleAssetsName(string assetBundleName)
        {
            string[] result = null;

            if (this.bundles.TryGetValue(assetBundleName, out ABInfo abInfo))
            {
                if (Define.IsAsync)
                {
                    result = abInfo.AssetBundle.GetAllAssetNames();
                }
                else
                {
#if UNITY_EDITOR
                    result = AssetDatabase.GetAssetPathsFromAssetBundle(assetBundleName);
#endif
                }

                for (int i = 0; i < result.Length; i++)
                {
                    result[i] = Path.GetFileNameWithoutExtension(result[i]);
                }
            }

            return result == null ? new string[0] : result;
        }

        System.Diagnostics.Stopwatch st;
        public string LoadUIName = string.Empty;
        public void LoadOneBundle(string assetBundleName)
        {
            //Log.Debug($"---------------load one bundle {assetBundleName}");
            ABInfo abInfo;
            if (this.bundles.TryGetValue(assetBundleName, out abInfo))
            {
                ++abInfo.RefCount;
                return;
            }

#if UNITY_EDITOR && DEBUG_UI
            if (!string.IsNullOrEmpty(LoadUIName))
            {
                if (st == null) st = new System.Diagnostics.Stopwatch();
                st.Restart();
            }
#endif

            if (!Define.IsAsync)
            {
                string[] realPath = null;
#if UNITY_EDITOR
                realPath = AssetDatabase.GetAssetPathsFromAssetBundle(assetBundleName);
                foreach (string s in realPath)
                {
                    string assetName = Path.GetFileNameWithoutExtension(s);
                    UnityEngine.Object resource = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(s);
                    AddResource(assetBundleName, assetName, resource);
                }

                abInfo = new ABInfo(assetBundleName, null);
                //abInfo.Parent = this;
                this.bundles[assetBundleName] = abInfo;

#if UNITY_EDITOR && DEBUG_UI
                if (!string.IsNullOrEmpty(LoadUIName))
                {
                    st.Stop();
                    Debug.Log($"[UI调试] <color=#00ff00>{LoadUIName}</color> -> load bundle <color=#0000ff>{assetBundleName}</color> take time:<color=#ff0000>{st.ElapsedMilliseconds:0.0000}ms</color>");
                }
#endif
#endif
                return;
            }

            string p = Path.Combine(PathHelper.AppHotfixResPath, assetBundleName);
            if (!File.Exists(p))
            {
                p = Path.Combine(PathHelper.AppResPath, assetBundleName);
            }
            //DebugString(p, "LoadOneBundle");
            var loadResult = _assetbundleLoader.Load(p);
            AssetBundle assetBundle = loadResult.Item1;

            if (assetBundle == null)
            {
                throw new Exception($"assets bundle not found: {assetBundleName}");
            }

            UnityEngine.Object[] assets = loadResult.Item2;
            if (assets != null)
            {
                foreach (UnityEngine.Object asset in assets)
                {
                    AddResource(assetBundleName, asset.name, asset);
                }
            }

            abInfo = new ABInfo(assetBundleName, assetBundle);
            //abInfo.Parent = this;
            this.bundles[assetBundleName] = abInfo;

#if UNITY_EDITOR && DEBUG_UI
            if (!string.IsNullOrEmpty(LoadUIName))
            {
                st.Stop();
                Debug.Log($"[UI调试] <color=#00ff00>{LoadUIName}</color> -> load bundle <color=#0000ff>{assetBundleName}</color> take time:<color=#ff0000>{st.ElapsedMilliseconds:0.0000}ms</color>");
            }
#endif
        }

        /// <summary>
        /// 异步加载assetbundle
        /// </summary>
        /// <param name="assetBundleName"></param>
        /// <returns></returns>
        public async ETTask LoadBundleAsync(string assetBundleName)
        {

            assetBundleName = assetBundleName.BundleNameToLower();

            string[] dependencies = AssetBundleHelper.GetSortedDependencies(assetBundleName);

            // Log.Debug($"-----------dep load {assetBundleName} dep: {dependencies.ToList().ListToString()}");
            foreach (string dependency in dependencies)
            {
                if (string.IsNullOrEmpty(dependency))
                {
                    continue;
                }
                await this.LoadOneBundleAsync(dependency);
            }
        }

        public async ETTask LoadOneBundleAsync(string assetBundleName)
        {
            ABInfo abInfo;
            if (this.bundles.TryGetValue(assetBundleName, out abInfo))
            {
                while (abInfo.IsLoading) await Awaiters.NextFrame;

                ++abInfo.RefCount;
                return;
            }
            if (!Define.IsAsync)
            {
                string[] realPath = null;
#if UNITY_EDITOR
                realPath = AssetDatabase.GetAssetPathsFromAssetBundle(assetBundleName);
                foreach (string s in realPath)
                {
                    string assetName = Path.GetFileNameWithoutExtension(s);
                    UnityEngine.Object resource = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(s);
                    AddResource(assetBundleName, assetName, resource);
                }

                abInfo = new ABInfo(assetBundleName, null);
                //abInfo.Parent = this;
                this.bundles[assetBundleName] = abInfo;
#endif
                return;
            }

            string p = Path.Combine(PathHelper.AppHotfixResPath, assetBundleName);

            AssetBundle assetBundle = null;
            if (!File.Exists(p))
            {
                p = Path.Combine(PathHelper.AppResPath, assetBundleName);
            }
            abInfo = new ABInfo(assetBundleName, null);
            //abInfo.Parent = this;
            this.bundles[assetBundleName] = abInfo;
            abInfo.IsLoading = true;
            //DebugString(p, "LoadOneBundleAsync");
            var loadResult = await _assetbundleLoader.LoadAsync(p);

            assetBundle = loadResult.Item1;
            abInfo.AssetBundle = assetBundle;

            if (assetBundle == null)
            {
                throw new Exception($"assets bundle not found: {assetBundleName}");
            }

            UnityEngine.Object[] assets = loadResult.Item2;
            if (assets != null)
            {
                // 异步load资源到内存cache住
                foreach (UnityEngine.Object asset in assets)
                {
                    AddResource(assetBundleName, asset.name, asset);
                }
                abInfo.IsLoading = false;
            }
        }

        public void DebugString(string name, string type)
        {
            //if (name.Contains("mainlinecomics"))
            {
                Log.Debug($"---------------{type} ====  {name} ");
            }

        }

        public string DebugString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"当前加载的AB包个数:{bundles.Count}");
            foreach (ABInfo abInfo in this.bundles.Values)
            {
                sb.AppendLine($"{abInfo.Name}:{abInfo.RefCount}");
            }
            return sb.ToString();
        }
    }
}