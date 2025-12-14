using ETModel;
using UnityEngine;

public abstract class AssetBundleLoader_Base : IAssetBundleLoader
{
    public abstract (AssetBundle, UnityEngine.Object[]) Load(string path);

    public abstract ETTask<(AssetBundle, UnityEngine.Object[])> LoadAsync(string path);

    protected UnityEngine.Object[] LoadAssets(AssetBundle assetBundle)
    {
        if (!assetBundle.isStreamedSceneAssetBundle)
        {
            UnityEngine.Object[] assets = assetBundle.LoadAllAssets();
            return assets;
        }
        return null;
    }

    protected async ETTask<UnityEngine.Object[]> LoadAssetsAsync(AssetBundle assetBundle)
    {
        if (!assetBundle.isStreamedSceneAssetBundle)
        {
            // 异步load资源到内存cache住
            UnityEngine.Object[] assets;
            using (AssetsLoaderAsync assetsLoaderAsync = ComponentFactory.Create<AssetsLoaderAsync, AssetBundle>(assetBundle))
            {
                assets = await assetsLoaderAsync.LoadAllAssetsAsync();
                return assets;
            }
        }
        return null;
    }
}
