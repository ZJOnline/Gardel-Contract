using GameClass;
using System.Collections.Generic;

namespace ETModel
{
    public enum AssetType
    {
        Model,
        Effect,
        FightMap,
        Camera,
        Misc,
    }

    public static class ResourcesHelper
    {
        private static string WrapAbName(string abNameWithoutSuffix, AssetType assetType)
        {
            string preSuffix = "";
            switch (assetType)
            {
                case AssetType.Effect:
                    preSuffix = ProjectStringConfig.PRE_SUFFIX_EFFECT_BUNDLE;
                    break;
                case AssetType.Model:
                    preSuffix = ProjectStringConfig.PRE_SUFFIX_MODEL_BUNDLE;
                    break;
                case AssetType.FightMap:
                    preSuffix = ProjectStringConfig.PRE_SUFFIX_FIGHT_MAP_BUNDLE;
                    break;
                case AssetType.Camera:
                    preSuffix = ProjectStringConfig.PRE_SUFFIX_CAMERA_BUNDLE;
                    break;
                case AssetType.Misc:
                    preSuffix = ProjectStringConfig.PRE_SUFFIX_MISC_BUNDLE;
                    break;
            }
            return preSuffix + abNameWithoutSuffix;

        }



        private static ResourcesComponent _resourceComponent => Game.Scene.GetComponent<ResourcesComponent>();
        //缓存拼接后的bundle名，减少GC
        private static Dictionary<AssetType, Dictionary<string, string>> _bundleNameDic = new Dictionary<AssetType, Dictionary<string, string>>();

        /// <summary>
        /// 获取已加载的资源
        /// </summary>
        /// <param name="abNameWithoutSuffix"></param>
        /// <param name="assetType"></param>
        /// <param name="prefab"></param>
        /// <returns></returns>
        public static UnityEngine.Object GetAsset(string abNameWithoutSuffix, AssetType assetType, string prefab)
        {
            string abName = GetAbName(abNameWithoutSuffix, assetType);
            return _resourceComponent.GetAsset(abName, prefab);
        }

        /// <summary>
        /// 同步加载ab
        /// </summary>
        /// <param name="abNameWithoutSuffix"></param>
        /// <param name="assetType"></param>
        public static void LoadBundle(string abNameWithoutSuffix, AssetType assetType)
        {
            string abName = GetAbName(abNameWithoutSuffix, assetType);
            _resourceComponent.LoadBundle(abName);
        }
        /// <summary>
        /// 同步加载ab，并获取ab中的资源
        /// </summary>
        /// <param name="abNameWithoutSuffix"></param>
        /// <param name="assetType"></param>
        /// <param name="prefab"></param>
        /// <returns></returns>
        public static UnityEngine.Object LoadAsset(string abNameWithoutSuffix, AssetType assetType, string prefab)
        {
            LoadBundle(abNameWithoutSuffix, assetType);
            return GetAsset(abNameWithoutSuffix, assetType, prefab);
        }
        /// <summary>
        /// 同步加载ab，并获取ab中的同名资源（一般用于单个资源打成ab）
        /// </summary>
        /// <param name="abNameWithoutSuffix"></param>
        /// <param name="assetType"></param>
        /// <returns></returns>
        public static UnityEngine.Object LoadSingleAsset(string abNameWithoutSuffix, AssetType assetType)
        {
            return LoadAsset(abNameWithoutSuffix, assetType, abNameWithoutSuffix);
        }

        /// <summary>
        /// 异步加载ab
        /// </summary>
        /// <param name="abNameWithoutSuffix"></param>
        /// <param name="assetType"></param>
        /// <returns></returns>
        public static async ETTask LoadBundleAsync(string abNameWithoutSuffix, AssetType assetType)
        {
            string abName = GetAbName(abNameWithoutSuffix, assetType);
            await _resourceComponent.LoadBundleAsync(abName);
        }

        /// <summary>
        /// 异步加载ab，并获取ab中的资源
        /// </summary>
        /// <param name="abNameWithoutSuffix"></param>
        /// <param name="assetType"></param>
        /// <param name="prefab"></param>
        /// <returns></returns>
        public static async ETTask<UnityEngine.Object> LoadAssetAsync(string abNameWithoutSuffix, AssetType assetType, string prefab)
        {
            await LoadBundleAsync(abNameWithoutSuffix, assetType);
            UnityEngine.Object obj = GetAsset(abNameWithoutSuffix, assetType, prefab);
            return obj;
        }

        /// <summary>
        /// 异步加载ab，并获取ab中的同名资源（一般用于单个资源打成ab）
        /// </summary>
        /// <param name="abNameWithoutSuffix"></param>
        /// <param name="assetType"></param>
        /// <returns></returns>
        public static async ETTask<UnityEngine.Object> LoadSingleAssetAsync(string abNameWithoutSuffix, AssetType assetType)
        {
            await LoadBundleAsync(abNameWithoutSuffix, assetType);
            UnityEngine.Object obj = GetAsset(abNameWithoutSuffix, assetType, abNameWithoutSuffix);
            return obj;
        }

        /// <summary>
        /// 卸载ab
        /// </summary>
        /// <param name="abNameWithoutSuffix"></param>
        /// <param name="assetType"></param>
        public static void UnloadBundle(string abNameWithoutSuffix, AssetType assetType, int count = 1)
        {
            if(count > 0)
            {
                string abName = GetAbName(abNameWithoutSuffix, assetType);
                _resourceComponent.UnloadBundle(abName, count);
            }
        }


        public static string GetAbName(string abNameWithoutSuffix, AssetType assetType)
        {
            string abName = TryGetAbNameFromCach(abNameWithoutSuffix, assetType);
            if (string.IsNullOrEmpty(abName))
            {
                abName = WrapAbName(abNameWithoutSuffix, assetType);
                SaveAbNameToCach(abNameWithoutSuffix, assetType, abName);
            }
            return abName;

        }

        private static string TryGetAbNameFromCach(string abNameWithoutSuffix, AssetType assetType)
        {
            if (_bundleNameDic.TryGetValue(assetType, out Dictionary<string, string> dic))
            {
                if (dic.TryGetValue(abNameWithoutSuffix, out string abName))
                {
                    return abName;
                }
            }
            return null;
        }

        private static void SaveAbNameToCach(string abNameWithoutSuffix, AssetType assetType, string abName)
        {
            if (!_bundleNameDic.TryGetValue(assetType, out Dictionary<string, string> dic))
            {
                dic = new Dictionary<string, string>();
            }
            dic[abNameWithoutSuffix] = abName;
        }
    }


}
