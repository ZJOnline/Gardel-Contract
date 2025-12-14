using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using Newtonsoft.Json;
using System.Collections.Generic;

public abstract class HotfixConfigBase
{
    private Dictionary<string, object> _rawData;

    public abstract object GetKey(string keyName);
    public void SetRawData(Dictionary<string, object> rawData)
    {
        _rawData = rawData;
    }

    public int GetInt(string fieldName)
    {
        return int.Parse(_rawData[fieldName].ToString());
    }

    public List<int> GetIntList(string fieldName)
    {
        return JsonConvert.DeserializeObject<List<int>>(_rawData[fieldName].ToString());
    }

    public List<List<int>> GetIntList2(string fieldName)
    {
        return JsonConvert.DeserializeObject<List<List<int>>>(_rawData[fieldName].ToString());
    }

    public float GetFloat(string fieldName)
    {
        return (float)_rawData[fieldName];
    }

    public List<float> GetFloatList(string fieldName)
    {
        return JsonConvert.DeserializeObject<List<float>>(_rawData[fieldName].ToString());
    }

    public List<List<float>> GetFloatList2(string fieldName)
    {
        return JsonConvert.DeserializeObject<List<List<float>>>(_rawData[fieldName].ToString());
    }

    public string GetString(string fieldName)
    {
        return _rawData[fieldName].ToString();
    }

    public List<string> GetStringList(string fieldName)
    {
        return JsonConvert.DeserializeObject<List<string>>(_rawData[fieldName].ToString());
    }

    public List<List<string>> GetStringList2(string fieldName)
    {
        return JsonConvert.DeserializeObject<List<List<string>>>(_rawData[fieldName].ToString());
    }

    public bool GetBool(string fieldName)
    {
        return bool.Parse(_rawData[fieldName].ToString());
    }

    public List<bool> GetBoolList(string fieldName)
    {
        return JsonConvert.DeserializeObject<List<bool>>(_rawData[fieldName].ToString());
    }

    public List<List<bool>> GetBoolList2(string fieldName)
    {
        return JsonConvert.DeserializeObject<List<List<bool>>>(_rawData[fieldName].ToString());
    }

    public long GetLong(string fieldName)
    {
        return JsonConvert.DeserializeObject<long>(_rawData[fieldName].ToString());
    }

    public List<long> GetLongList(string fieldName)
    {
        return JsonConvert.DeserializeObject<List<long>>(_rawData[fieldName].ToString());
    }

    public List<List<long>> GetLongList2(string fieldName)
    {
        return JsonConvert.DeserializeObject<List<List<long>>>(_rawData[fieldName].ToString());
    }

    public Fix64 GetFix64(string fieldName)
    {
        return JsonConvert.DeserializeObject<Fix64>(_rawData[fieldName].ToString());
    }
}
