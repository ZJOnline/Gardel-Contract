using System;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace GPCommon
{
    public class ResourcesContainer : AssetContainer
    {
        public ResourcesContainer(string configName) : base(configName)
        {
        }

        public override async Task CacheAssetAsync(string assetName)
        {
            while (LoadingAssets.Contains(assetName))
                await Awaiters.NextFrame;

            if (!HasCached(assetName))
            {
                LoadingAssets.Add(assetName);

                var resPath = GetLoadingPath(assetName);
                var asset = await Resources.LoadAsync(resPath);

                LoadingAssets.Remove(assetName);

                AddToCache(assetName, asset);
            }
        }

        public override void CacheAsset(string assetName)
        {
            if (HasCached(assetName))
                return;

            if (LoadingAssets.Contains(assetName))
                throw new Exception("ResourcesContainer::CacheAsset when loading asset -> " + assetName);

            var resPath = GetLoadingPath(assetName);
            var loadedAsset = Resources.Load(resPath);

            AddToCache(assetName, loadedAsset);
        }

        public override string GetLoadingPath(string assetName)
        {
            // Todo: Optimization pending...
            return AssetsDic[assetName].AssetPath.ToUnityResPath();
        }
    }
}