using ETModel;
using UnityEngine;

public class AssetBundleLoader_FromFile : AssetBundleLoader_Base
{
    public override (AssetBundle, UnityEngine.Object[]) Load(string path)
    {
        CustomStopWatch.PairStart("FromFile:" + path);
        var assetBundle = AssetBundle.LoadFromFile(path);
        var assets = LoadAssets(assetBundle);
        CustomStopWatch.PairStop("FromFile:" + path);
        return (assetBundle, assets);
    }

    public override async ETTask<(AssetBundle, UnityEngine.Object[])> LoadAsync(string path)
    {
        CustomStopWatch.PairStart("FromFile Async:" + path);
        AssetBundle assetBundle = null;
        UnityEngine.Object[] assets = null;
        //using (AssetsBundleLoaderAsync assetsBundleLoaderAsync = ComponentFactory.Create<AssetsBundleLoaderAsync>())
        //{
        //    assetBundle = await assetsBundleLoaderAsync.LoadAsync(path);
        //    assets = await LoadAssetsAsync(assetBundle);
        //}

        var request = AssetBundle.LoadFromFileAsync(path);
        await new WaitUntil(() => request.isDone);
        assetBundle = request.assetBundle;
        assets = await LoadAssetsAsync(assetBundle);
        CustomStopWatch.PairStop("FromFile Async:" + path);
        return (assetBundle, assets);
    }
}
