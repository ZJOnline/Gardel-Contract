using ETModel;
using UnityEngine;

public class AssetBundleLoader_FromMemory : AssetBundleLoader_Base
{
    public override (AssetBundle, UnityEngine.Object[]) Load(string path)
    {
        var bytes = FileUtil.FileToBytes(path);
        var assetBundle = AssetBundle.LoadFromMemory(bytes);
        var assets = LoadAssets(assetBundle);
        return (assetBundle, assets);
    }

    public async override ETTask<(AssetBundle, UnityEngine.Object[])> LoadAsync(string path)
    {
        var bytes = await FileUtil.FileToBytesAsync(path);
        var request = AssetBundle.LoadFromMemoryAsync(bytes);
        await new WaitUntil(() => request.isDone);
        var assetBundle = request.assetBundle;
        var assets = await LoadAssetsAsync(assetBundle);
        return (assetBundle, assets);
    }
}
