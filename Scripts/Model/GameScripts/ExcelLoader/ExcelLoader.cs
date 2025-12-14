using ETModel;
using ExcelModelBase;
using System;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEngine;
#endif

namespace GameClass
{
    public partial class ExcelLoader
    {
        private const string KeyString = "_key";
        private Dictionary<string, string> m_jsonCache = new Dictionary<string, string>();
        private Dictionary<string, List<string>> m_keyCache = new Dictionary<string, List<string>>();
        private Dictionary<string, object> m_excelCache = new Dictionary<string, object>();

        private IConfigDataLoader _configDataLoader;

        public ExcelLoader()
        {
#if FightLogic
            _configDataLoader = new LogicConfigDataLoader();
#elif FIGHT_CHECK
            if (string.IsNullOrEmpty(LogicConfigDataLoader.CONFIG_DATA_FOLDER_PATH))
            {
                _configDataLoader = new UnityConfigDataLoader();
            }
            else
            {
                _configDataLoader = new LogicConfigDataLoader();
            }
#elif UNITY_EDITOR
            if(Application.isPlaying)
            {
                _configDataLoader = new UnityConfigDataLoader();
            }
            else
            {
                _configDataLoader = new LogicConfigDataLoader();
            }
#else
            _configDataLoader = new UnityConfigDataLoader();
#endif
        }

        public void Clear()
        {
            m_jsonCache.Clear();
            m_keyCache.Clear();
            m_excelCache.Clear();
        }

        public async ETTask LoadAllExcelData(float startProgress, float endProgress, Action<float> setProgress)
        {
            m_jsonCache.Clear();
            m_keyCache.Clear();

            LoadConfigBundle();
            float totalProgress = endProgress - startProgress;
            string[] fileNames = _configDataLoader.GetConfigFileNames();
            if (fileNames != null && fileNames.Length > 0)
            {
                int totalCount = fileNames.Length;
                string excelName;
                for (var i = 0; i < totalCount; i++)
                {
                    excelName = fileNames[i];
                    if (excelName.Contains(KeyString))
                        continue;
                    if (m_excelCache.ContainsKey(excelName))
                        continue;
                    _addJsonCache(excelName);
#if !FightLogic
                    if (i % 10 == 0)
                    {
                        setProgress?.Invoke(startProgress + totalProgress * i / totalCount);
                        await Awaiters.NextFrame;
                    }
#endif
                }
            }
            setProgress?.Invoke(1);
            UnloadConfigBundle();
        }

        private string _addJsonCache(string excelName)
        {
            if (m_jsonCache.TryGetValue(excelName, out string json))
                return json;
            json = _configDataLoader.GetExcelContent(excelName);
            if (!string.IsNullOrEmpty(json))
            {
                m_jsonCache.Add(excelName, json);
                string keyJson = _configDataLoader.GetExcelContent(excelName + KeyString);
                List<string> keyList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<string>>(keyJson);
                m_keyCache.Add(excelName, keyList);
                //Log.Debug("<color=#00ff00>成功加载配置表数据:{0}</color>", excelName);
                return json;
            }
            else
            {
                Log.Error("<color=#00ff00>未能加载配置表数据:{0},没有找到对应的资源</color>", excelName);
                return null;
            }
        }

        public void LoadConfigBundle()
        {
            _configDataLoader.LoadConfigDataBundle();
        }

        public void UnloadConfigBundle()
        {
            _configDataLoader.UnloadConfigDataBundle();
        }

        /// <summary>
        /// 获取ExcelMetadata,未找到时尝试加载,否则返回null
        /// </summary>
        /// <param name="excelName"></param>
        /// <returns></returns>
        public string GetJsonCache(string excelName)
        {
            if (!m_jsonCache.TryGetValue(excelName, out string json))
            {
                LoadConfigBundle();
                json = _addJsonCache(excelName);
                UnloadConfigBundle();
            }
            return json;
        }

        public List<string> GetKeyCache(string excelName)
        {
            return m_keyCache[excelName];
        }

        public void RemoveJsonCache(string excelName)
        {
            if (m_jsonCache.ContainsKey(excelName))
            {
                m_jsonCache.Remove(excelName);
                m_keyCache.Remove(excelName);
            }
        }

        public MultiKeyDictionary<T> GetExcelData<T>() where T : ConfigBase
        {
            MultiKeyDictionary<T> dict = null;
            lock (m_excelCache)
            {
                var excelObjType = typeof(T);
                string excelName = excelObjType.Name;
                if (m_excelCache.ContainsKey(excelName))
                {
                    return (MultiKeyDictionary<T>)m_excelCache[excelName];
                }

                string json = GetJsonCache(excelName);
                if (string.IsNullOrEmpty(json))
                    return null;

                //CustomStopWatch.PairStart("解析配置:" + excelName);
                List<T> excelMeta = Newtonsoft.Json.JsonConvert.DeserializeObject<List<T>>(json);
                List<string> keyList = GetKeyCache(excelName);
                dict = new MultiKeyDictionary<T>(excelMeta, keyList);
                m_excelCache.Add(excelName, dict);
                RemoveJsonCache(excelName);
                //CustomStopWatch.PairStop("解析配置:" + excelName);
            }
            return dict;
        }

        public List<Dictionary<string, object>> GetHotfixExcelData(string excelName)
        {
            string json = GetJsonCache(excelName);
            if (string.IsNullOrEmpty(json))
                return null;

            Log.Debug("<color=#ffff00>解析热更层配置数据:{0}</color>", excelName);
            var excelMeta = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(json);
            return excelMeta;
        }
#if UNITY_EDITOR
        public Dictionary<string, object> ExcelCache => m_excelCache;
#endif



        //public MultiKeyDictionary<object> GetExcelDataForHotfixType(Type excelObjType)
        //{
        //if (m_excelCache.ContainsKey(excelObjType))
        //{
        //    return (MultiKeyDictionary<object>)m_excelCache[excelObjType];
        //}
        //var meta = _getJsonCache(excelObjType.Name);
        //if (meta != null)
        //{
        //    var dict = _configDataLoader.CreateExcelObjectForHotfix(meta, excelObjType);
        //    m_excelCache.Add(excelObjType, dict);
        //    if (!string.IsNullOrEmpty(meta.CreateExcelObjectDescribe))
        //    {
        //        Log.Warning(meta.CreateExcelObjectDescribe);
        //    }
        //    return dict;
        //}
        //else
        //{
        //    return default;
        //}
        //}
    }
}

