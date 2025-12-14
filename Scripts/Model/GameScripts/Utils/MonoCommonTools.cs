using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public static class MonoCommonTools
{
    /// <summary> 1970-1-1的时间 </summary>
    public static DateTime BaseTime = new DateTime(1970, 1, 1);

    /// <summary>
    /// 计算target是否包含于在rect的区域内
    /// </summary>
    /// <param name="rect"></param>
    /// <param name="target"></param>
    /// <returns></returns>
    public static bool IsContain(RectTransform rect, Transform target, float widthFactor = 1, float heightFactor = 1)
    {
        var tempRect = rect.rect;
        tempRect.width *= widthFactor;
        tempRect.height *= heightFactor;

        Vector3 localPotion = rect.InverseTransformPoint(target.position);
        if (tempRect.Contains(localPotion))
        {
            return true;
        }

        return false;
    }

    public static bool IsContain(RectTransform rect, Vector3 worldPos, float widthFactor = 1, float heightFactor = 1)
    {
        var tempRect = rect.rect;
        tempRect.width *= widthFactor;
        tempRect.height *= heightFactor;
        Vector3 locallPosition = rect.InverseTransformPoint(worldPos);
        if (tempRect.Contains(locallPosition))
        {
            return true;
        }

        return false;        
    }

    /// <summary>
    /// 超出限制值就加K表示
    /// </summary>
    /// <param name="number"></param>
    /// <param name="limitKNumber"></param>
    /// <returns></returns>
    public static string ToKMStringMono(this int number, int limitKNumber = 10000, int limitMNumber = 10000000)
    {
        if (number >= limitMNumber)
        {
            return (number / 1000000).ToString("f0") + "M";
        }
        else if (number >= limitKNumber)
        {
            return (number / 1000).ToString("f0") + "K";
        }
        else
        {
            return number.ToString();
        }
    }

    static public Color Hex2Color(this uint val)
    {
        float inv = 1f / 255f;
        Color c = Color.black;
        c.r = inv * ((val >> 24) & 0xFF);
        c.g = inv * ((val >> 16) & 0xFF);
        c.b = inv * ((val >> 8) & 0xFF);
        c.a = inv * (val & 0xFF);
        return c;
    }

    /// <summary>
    /// 计算target与rect是否有相交
    /// </summary>
    /// <returns></returns>
    public static bool IsIntersect(RectTransform rect, RectTransform target, float widthFactor = 1, float heightFactor = 1)
    {
        var tempBounds = new Bounds(Vector3.zero, new Vector2(rect.rect.width * widthFactor, rect.rect.height * heightFactor));

        Vector3 localPotion = rect.InverseTransformPoint(target.position);
        localPotion -= new Vector3(target.rect.width * (target.pivot.x - 0.5f), target.rect.height * (target.pivot.y - 0.5f));
        var targetBounds = new Bounds(localPotion, target.rect.size);
        if (tempBounds.Intersects(targetBounds))
        {
            return true;
        }

        return false;
    }

    public static Vector2 GetSpriteUVCenterInAtlas(this Sprite sprite)
    {
        var w = sprite.texture.width;
        var h = sprite.texture.height;
        var sx = sprite.textureRect.x * 1.0f / w;
        var sy = sprite.textureRect.y * 1.0f / h;
        var wr = sprite.textureRect.width / w;
        var hr = sprite.textureRect.height / h;
        var wr_2 = wr / 2;
        var hr_2 = hr / 2;

        Vector2 uvCenter = new Vector2(sx + wr_2, (sy + hr_2));
        return uvCenter;
    }

    public static DateTime SecTimestampToDateTimeMono(long timeStamp)
    {
        return BaseTime.AddMilliseconds(timeStamp);
    }


    public static long DateTimeToTimestampMono(this DateTime dateTime)
    {
        return (long)(dateTime - BaseTime).TotalMilliseconds;
    }

    public static object GetValue(this MistTipsParma param)
    {
        switch (param.PramType)
        {
            case 0:
                return int.Parse(param.ParamVal);
            case 1:
                return param.ParamVal;
            case 2:
                return long.Parse(param.ParamVal);
            case 3:
                return long.Parse(param.ParamVal).NetLong2Float();
        }

        return default;
    }

    public static System.Random rand = new System.Random();

    public static T GetRandomItem<T>(this List<T> random)
    {
        var target = rand.Next(0, random.Count);
        if (target <= random.Count - 1)
            return random[target];
        else
            return default(T);
    }

    public static List<T> ArrayMove<T>(this List<T> list, int fromIndex, int toIndex)
    {
        if (
        fromIndex > list.Count - 1 ||
        toIndex > list.Count - 1 ||
        fromIndex == toIndex
        ) return list;

        T[] tempArray = new T[list.Count];
        if (fromIndex > toIndex)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (i == toIndex)
                {
                    tempArray[i] = list[fromIndex];
                }
                else
                {
                    if (i > fromIndex || i < toIndex)
                    {
                        tempArray[i] = list[i];
                    }
                    else
                    {
                        tempArray[i] = list[i - 1];
                    }
                }
            }
        }
        else if (fromIndex < toIndex)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (i == toIndex)
                {
                    tempArray[i] = list[fromIndex];
                }
                else
                {
                    if (i < fromIndex || i > toIndex)
                    {
                        tempArray[i] = list[i];
                    }
                    else
                    {
                        tempArray[i] = list[i + 1];
                    }
                }
            }
        }
        return tempArray.ToList();
    }

    public static List<T> GetRandomItem<T>(this List<T> random, int randomCount)
    {
        if (randomCount > random.Count) randomCount = random.Count;

        List<T> res = new List<T>();
        while (res.Count < randomCount)
        {
            var rIndex = rand.Next(0, random.Count);
            var target = random[rIndex];
            if (!res.Contains(target))
            {
                res.Add(target);
            }
        }

        return res;
    }

    public static T GetWeightRandomItem<T>(this List<T> randomList) where T : class, IWeightRamdomItem
    {
        //计算权重总和
        int totalWeights = 0;
        var random = randomList.Where(t => t.Weight > 0).ToList();

        for (int i = 0; i < random.Count; i++)
        {
            totalWeights += random[i].Weight + 1;
        }

        //随机赋值权重
        System.Random ran = rand;
        List<KeyValuePair<int, int>> wlist = new List<KeyValuePair<int, int>>();    //第一个int为list下标索引、第一个int为权重排序值
        for (int i = 0; i < random.Count; i++)
        {
            if (random[i].Weight <= 0) continue;

            int w = (random[i].Weight + 1) + ran.Next(0, totalWeights);   // （权重+1） + 从0到（总权重-1）的随机数
            wlist.Add(new KeyValuePair<int, int>(i, w));
        }

        if (wlist.Count == 0) return null;

        //排序
        wlist.Sort(
          delegate (KeyValuePair<int, int> kvp1, KeyValuePair<int, int> kvp2)
          {
              return kvp2.Value - kvp1.Value;
          });

        //根据实际情况取排在最前面的几个
        T entiy = random[wlist[0].Key];
        return entiy;
    }

    public static List<T> GetChildrens<T>(this Transform transform)
    {
        List<T> result = new List<T>();
        int childCount = transform.childCount;
        for (int i = 0; i < childCount; i++)
        {
            Transform t = transform.GetChild(i);

            // Add self
            T controller = t.GetComponent<T>();
            if (controller != null)
                result.Add(controller);

            // Find in children
            if (t.childCount != 0)
                result.AddRange(GetChildrens<T>(t));
        }

        return result;
    }

    /// <summary>
    /// 权重随机Item接口,实现了此接口的类，可以使用List的扩展方法GetWeightRandomItem来根据权重随机获取Item
    /// </summary>
    public interface IWeightRamdomItem
    {
        int Weight { get; }
    }
}
