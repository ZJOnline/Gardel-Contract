#if !FightLogic
using ETModel;
using GameClass;
using UnityEngine;

public class UnityJsonDataLoader : IJsonDataLoader
{
    private ResourcesComponent m_resourceManager;

    public UnityJsonDataLoader()
    {
        m_resourceManager = ETModel.Game.Scene.GetComponent<ResourcesComponent>();
    }
    public string[] GetConfigFileNames()
    {
        return m_resourceManager.GetBundleAssetsName(ProjectStringConfig.BUNDLE_NAME_JSON_CONFIG);
    }

    public string GetJsonContent(string jsonName)
    {
        var asset = m_resourceManager.GetAsset(ProjectStringConfig.BUNDLE_NAME_JSON_CONFIG, jsonName);
        if (asset != null && asset is TextAsset configJson)
        {
            return configJson.text;
        }
        else
        {
            return null;
        }
    }

    public void LoadJsonDataBundle()
    {
        m_resourceManager.LoadBundle(ProjectStringConfig.BUNDLE_NAME_JSON_CONFIG);
    }

    public void UnloadJsonDataBundle()
    {
        m_resourceManager.UnloadBundle(ProjectStringConfig.BUNDLE_NAME_JSON_CONFIG);
    }
}
#endif