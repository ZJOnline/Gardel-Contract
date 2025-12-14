using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using System.Linq;
#if UNITY_EDITOR
using UnityEditor;

#endif

[Serializable]
public class ReferenceCollectorData
{
    public string key;
    public Object gameObject;
    public List<Object> gameObjectList;
    public bool IsList;
}

public class ReferenceCollectorDataComparer : IComparer<ReferenceCollectorData>
{
    public int Compare(ReferenceCollectorData x, ReferenceCollectorData y)
    {
        return string.Compare(x.key, y.key, StringComparison.Ordinal);
    }
}

public class ReferenceCollector : MonoBehaviour, ISerializationCallbackReceiver, IIgnoreUIGenCode
{
    public List<ReferenceCollectorData> data = new List<ReferenceCollectorData>();

    private readonly Dictionary<string, Object> dict = new Dictionary<string, Object>();
    private readonly Dictionary<string, List<Object>> dictList = new Dictionary<string, List<Object>>();

#if UNITY_EDITOR
    public void Add(string key, Object obj)
    {
        SerializedObject serializedObject = new SerializedObject(this);
        SerializedProperty dataProperty = serializedObject.FindProperty("data");
        int i;
        for (i = 0; i < data.Count; i++)
        {
            if (data[i].key == key)
            {
                break;
            }
        }
        if (i != data.Count)
        {
            SerializedProperty element = dataProperty.GetArrayElementAtIndex(i);
            element.FindPropertyRelative("gameObject").objectReferenceValue = obj;
        }
        else
        {
            dataProperty.InsertArrayElementAtIndex(i);
            SerializedProperty element = dataProperty.GetArrayElementAtIndex(i);
            element.FindPropertyRelative("key").stringValue = key;
            element.FindPropertyRelative("gameObject").objectReferenceValue = obj;
        }
        EditorUtility.SetDirty(this);
        serializedObject.ApplyModifiedProperties();
        serializedObject.UpdateIfRequiredOrScript();
    }

    public void Remove(string key)
    {
        SerializedObject serializedObject = new SerializedObject(this);
        SerializedProperty dataProperty = serializedObject.FindProperty("data");
        int i;
        for (i = 0; i < data.Count; i++)
        {
            if (data[i].key == key)
            {
                break;
            }
        }
        if (i != data.Count)
        {
            dataProperty.DeleteArrayElementAtIndex(i);
        }
        EditorUtility.SetDirty(this);
        serializedObject.ApplyModifiedProperties();
        serializedObject.UpdateIfRequiredOrScript();
    }

    public void Clear()
    {
        SerializedObject serializedObject = new SerializedObject(this);
        var dataProperty = serializedObject.FindProperty("data");
        dataProperty.ClearArray();
        EditorUtility.SetDirty(this);
        serializedObject.ApplyModifiedProperties();
        serializedObject.UpdateIfRequiredOrScript();
    }

    public void Sort()
    {
        SerializedObject serializedObject = new SerializedObject(this);
        data.Sort(new ReferenceCollectorDataComparer());
        EditorUtility.SetDirty(this);
        serializedObject.ApplyModifiedProperties();
        serializedObject.UpdateIfRequiredOrScript();
    }
#endif

    public bool IsList(string key)
    {
        if (dictList.ContainsKey(key)) return true;

        return false;
    }

    public T Get<T>(string key) where T : class
    {
        Object dictGo;
        if (!dict.TryGetValue(key, out dictGo))
        {
            return null;
        }
        return dictGo as T;
    }

    public List<T> GetList<T>(string key) where T : Object
    {
        List<Object> dictGo;
        if (!dictList.TryGetValue(key, out dictGo))
        {
            return null;
        }
        List<T> res = new List<T>();
        foreach (var go in dictGo)
        {
            res.Add(go as T);
        }
        return res;
    }

    public Object GetObject(string key)
    {
        Object dictGo;
        if (!dict.TryGetValue(key, out dictGo))
        {
            return null;
        }
        return dictGo;
    }

    public void OnBeforeSerialize()
    {
    }

    public void OnAfterDeserialize()
    {
        dict.Clear();
        dictList.Clear();
        foreach (ReferenceCollectorData referenceCollectorData in data)
        {
            if (!referenceCollectorData.IsList)
            {
                if (!dict.ContainsKey(referenceCollectorData.key))
                {
                    dict.Add(referenceCollectorData.key, referenceCollectorData.gameObject);
                }
            }
            else
            {
                if (!dictList.ContainsKey(referenceCollectorData.key))
                {
                    dictList.Add(referenceCollectorData.key, new List<Object>(referenceCollectorData.gameObjectList));
                }
            }
        }
    }
}