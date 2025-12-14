#if !FightLogic
using System;
using ETModel;
using ExcelModel;
using ExcelModelBase;
using GameClass;
using UnityEngine;

public class UnityConfigDataLoader : IConfigDataLoader
{
    private ResourcesComponent m_resourceManager;
    public UnityConfigDataLoader()
    {
        m_resourceManager = ETModel.Game.Scene.GetComponent<ResourcesComponent>();
    }

    public MultiKeyDictionary<object> CreateExcelObjectForHotfix(ExcelMetaData meta, Type type)
    {
        return meta.CreateExcelObject(
                        Game.Hotfix.GetHoftixRelType(type.FullName),
                        () =>
                        {
                            return Game.Hotfix.CreateHotfixInstance(type);
                        });
    }

    public string[] GetConfigFileNames()
    {
        return m_resourceManager.GetBundleAssetsName(ProjectStringConfig.BUNDLE_NAME_CONFIG);
    }

    public string GetExcelContent(string excelName)
    {
        var asset = m_resourceManager.GetAsset(ProjectStringConfig.BUNDLE_NAME_CONFIG, excelName);
        if (asset is TextAsset configJson)
        {
            return configJson.text;
        }
        else
        {
            return null;
        }
    }

    public void LoadConfigDataBundle()
    {
        m_resourceManager.LoadBundle(ProjectStringConfig.BUNDLE_NAME_CONFIG);
    }

    public void UnloadConfigDataBundle()
    {
        m_resourceManager.UnloadBundle(ProjectStringConfig.BUNDLE_NAME_CONFIG);
    }
}
#endif
