using LitJson;
using System.Collections.Generic;

namespace FightLogic_Model.Scripts.Core.JsonConfig
{
    public static class JsonDataExtension
    {
        public static int toInt(this JsonData jsonData, int defaltValue = 0)
        {
            return jsonData == null ? defaltValue : (int)jsonData;
        }

        public static float toFloat(this JsonData jsonData)
        {
            return jsonData == null ? 0f : float.Parse(jsonData.ToString());
        }

        public static string toString(this JsonData jsonData)
        {
            return jsonData == null ? null : jsonData.ToString();
        }

        public static bool toBool(this JsonData jsonData, bool defaltValue = false)
        {
            return jsonData == null ? defaltValue : (bool)jsonData;
        }

        public static SimpleVector2 toSV2(this JsonData jsonData)
        {
            return jsonData == null ? new SimpleVector2(0, 0) : new SimpleVector2(jsonData["x"].toFloat(), jsonData["y"].toFloat());
        }

        public static List<int> toIntList(this JsonData jsonData)
        {
            if (jsonData == null)
            {
                return null;
            }
            else
            {
                List<int> list = new List<int>();
                for (var i = 0; i < jsonData.Count; i++)
                {
                    list.Add(jsonData[i].toInt());
                }
                return list;
            }
        }
    }
}
