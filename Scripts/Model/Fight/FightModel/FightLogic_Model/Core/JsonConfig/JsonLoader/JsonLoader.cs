using ETModel;
using LitJson;
using System;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEngine;
#endif

public class JsonLoader
{
    private Dictionary<string, string> m_jsonContentDic = new Dictionary<string, string>();
    private Dictionary<string, object> m_jsonDataDic = new Dictionary<string, object>();
    private IJsonDataLoader _jsonDataLoader;

    public JsonLoader()
    {
#if FightLogic
        _jsonDataLoader = new LogicJsonDataLoader();
#elif FIGHT_CHECK
        if (string.IsNullOrEmpty(LogicJsonDataLoader.JSON_DATA_FOLDER_PATH))
        {
            _jsonDataLoader = new UnityJsonDataLoader();
        }
        else
        {
            _jsonDataLoader = new LogicJsonDataLoader();
        }
#elif UNITY_EDITOR
        if (Application.isPlaying)
        {
            _jsonDataLoader = new UnityJsonDataLoader();
        }
        else
        {
            _jsonDataLoader = new LogicJsonDataLoader();
        }
#else
        _jsonDataLoader = new UnityJsonDataLoader();
#endif
    }

    public void Clear()
    {
        m_jsonContentDic.Clear();
        m_jsonDataDic.Clear();
    }

    public async ETTask LoadAllJsonData(float startProgress, float endProgress, Action<float> setProgress)
    {
        m_jsonContentDic.Clear();
        _jsonDataLoader.LoadJsonDataBundle();
        float totalProgress = endProgress - startProgress;
        string[] fileNames = _jsonDataLoader.GetConfigFileNames();
        if (fileNames != null && fileNames.Length > 0)
        {
            int totalCount = fileNames.Length;
            string excelName;
            for (var i = 0; i < totalCount; i++)
            {
                excelName = fileNames[i];
                _addJsonContent(excelName);
#if !FightLogic
                if (i % 20 == 0)
                {
                    setProgress?.Invoke(startProgress + totalProgress * i / totalCount);
                    await Awaiters.NextFrame;
                }
#endif
            }
        }
        setProgress?.Invoke(1);
        _jsonDataLoader.UnloadJsonDataBundle();
    }

    private string _addJsonContent(string jsonName)
    {
        string content = _jsonDataLoader.GetJsonContent(jsonName);
        if (!string.IsNullOrEmpty(content))
        {
            if (m_jsonContentDic.ContainsKey(jsonName))
            {
                m_jsonContentDic[jsonName] = content;
            }
            else
            {
                m_jsonContentDic.Add(jsonName, content);
            }
        }
        return content;
    }

    private string _getJsonContent(string jsonName, bool loadCache)
    {
        if (!loadCache || !m_jsonContentDic.TryGetValue(jsonName, out string jsonContent))
        {
            _jsonDataLoader.LoadJsonDataBundle();
            jsonContent = _addJsonContent(jsonName);
            _jsonDataLoader.UnloadJsonDataBundle();
        }
        return jsonContent;
    }

    private T _getJsonData<T>(string jsonName, bool loadCache)
    {
        T jsonData;
        lock (m_jsonContentDic)
        {
            if (!loadCache || !m_jsonDataDic.TryGetValue(jsonName, out object data))
            {

                string jsonContent = _getJsonContent(jsonName, loadCache);
                if (string.IsNullOrEmpty(jsonContent))
                {
                    return default;
                }
                else
                {
                    jsonData = JsonMapper.ToObject<T>(jsonContent);
                    if (m_jsonDataDic.ContainsKey(jsonName))
                    {
                        m_jsonDataDic[jsonName] = jsonData;
                    }
                    else
                    {
                        m_jsonDataDic.Add(jsonName, jsonData);
                    }
                }
            }


            else
            {
                jsonData = (T)data;
            }
        }
        return jsonData;
    }

    public T GetConfig<T>()
    {
        string jsonName = typeof(T).Name;
        return _getJsonData<T>(jsonName, true);
    }


    public T GetConfig<T>(int id, bool loadCache = true)
    {
        string typeName = typeof(T).Name;
        string jsonName = $"{typeName}_{id}";
        return _getJsonData<T>(jsonName, loadCache);
    }

    public JsonData GetJsonData(string typeName, int id)
    {
        string jsonName = $"{typeName}_{id}";
        string jsonContent = _getJsonContent(jsonName, true);
        if (string.IsNullOrEmpty(jsonContent))
        {
            return null;
        }
        else
        {
            return JsonMapper.ToObject(jsonContent);
        }
    }
}
