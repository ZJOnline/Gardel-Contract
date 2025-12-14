using ETModel;
using UnityEngine;

public interface IAssetBundleLoader
{
    (AssetBundle, UnityEngine.Object[]) Load(string path);
    ETTask<(AssetBundle, UnityEngine.Object[])> LoadAsync(string path);
}
