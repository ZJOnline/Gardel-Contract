using ETModel;
using System.IO;
using UnityEngine;

public class AssetBundleLoader_FromStream : AssetBundleLoader_Base
{
    private const int BufferSize = 1024 * 4;
    public override (AssetBundle, UnityEngine.Object[]) Load(string path)
    {
        CustomStopWatch.PairStart("FromStream:" + path);
        AssetBundle assetBundle = null;
        UnityEngine.Object[] assets = null;
        using (var fileStream = new AssetBundleStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize, false))
        {
            assetBundle = AssetBundle.LoadFromStream(fileStream);
            assets = LoadAssets(assetBundle);
        }
        CustomStopWatch.PairStop("FromStream:" + path);
        return (assetBundle, assets);
    }

    public override async ETTask<(AssetBundle, UnityEngine.Object[])> LoadAsync(string path)
    {
        CustomStopWatch.PairStart("FromStream Async:" + path);
        AssetBundle assetBundle = null;
        UnityEngine.Object[] assets = null;
        using (var fileStream = new AssetBundleStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, BufferSize, true))
        {
            var request = AssetBundle.LoadFromStreamAsync(fileStream);
            await new WaitUntil(() => request.isDone);
            assetBundle = request.assetBundle;
            assets = await LoadAssetsAsync(assetBundle);
        }
        CustomStopWatch.PairStop("FromStream Async:" + path);
        return (assetBundle, assets);
    }
}
