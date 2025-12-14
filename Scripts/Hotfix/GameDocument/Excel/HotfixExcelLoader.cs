using ETHotfix;
using ExcelModelBase;
using System;
using System.Collections.Generic;

public class HotfixExcelLoader
{
    private Dictionary<Type, object> m_excelCache = new Dictionary<Type, object>();
    public MultiKeyDictionary<T> GetExcelData<T>() where T : HotfixConfigBase, new()
    {
        var excelObjType = typeof(T);
        if (m_excelCache.ContainsKey(excelObjType))
        {
            return (MultiKeyDictionary<T>)m_excelCache[excelObjType];
        }
        var hotfixExcelName = excelObjType.Name;
        var excelName = hotfixExcelName.Replace("Hotfix_", "");
        List<Dictionary<string, object>> excelDataList = GameDocument.Instance.ExcelLoader.GetHotfixExcelData(excelName);
        List<string> keyList = GameDocument.Instance.ExcelLoader.GetKeyCache(excelName);
        GameDocument.Instance.ExcelLoader.RemoveJsonCache(excelName);
        List<T> dataList = new List<T>();
        Dictionary<string, Dictionary<object, T>> dictionaryList = new Dictionary<string, Dictionary<object, T>>();
        foreach (var key in keyList)
        {
            dictionaryList.Add(key, new Dictionary<object, T>());
        }

        for (var i = 0; i < excelDataList.Count; i++)
        {
            T data = new T();
            HotfixConfigBase config = data as HotfixConfigBase;
            config.SetRawData(excelDataList[i]);
            dataList.Add(data);
            foreach (var key in keyList)
            {
                dictionaryList[key].Add(config.GetKey(key), data);
            }
        }

        var multiDic = new MultiKeyDictionary<T>(dictionaryList, dataList);
        m_excelCache.Add(excelObjType, multiDic);
        return multiDic;
    }
}