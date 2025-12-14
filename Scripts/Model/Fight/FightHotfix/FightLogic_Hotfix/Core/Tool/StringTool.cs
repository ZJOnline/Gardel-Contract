using System.Collections.Generic;
using System.Text;

public static class StringTool
{
    private static StringBuilder sb = new StringBuilder();
    private const char SplitSymbol = ',';
    public static List<int> String2IntList(string str)
    {
        List<int> list = new List<int>();
        if (!string.IsNullOrEmpty(str))
        {
            string[] stateArr = str.Split(SplitSymbol);
            for (var i = 0; i < stateArr.Length; i++)
            {
                if (int.TryParse(stateArr[i], out int result))
                {
                    list.Add(result);
                }
            }
        }
        return list;
    }

    public static string IntList2String(List<int> list)
    {
        sb.Length = 0;
        if (list != null)
        {
            int count = list.Count;
            int last = count - 1;
            for (var i = 0; i < list.Count; i++)
            {
                sb.Append(list[i].ToString());
                if(i != last)
                {
                    sb.Append(SplitSymbol);
                }
            }
        }
        return sb.ToString();
    }

    public static List<float> String2FloatList(string str)
    {
        List<float> list = new List<float>();
        if (!string.IsNullOrEmpty(str))
        {
            string[] stateArr = str.Split(SplitSymbol);
            for (var i = 0; i < stateArr.Length; i++)
            {
                if (float.TryParse(stateArr[i], out float result))
                {
                    list.Add(result);
                }
            }
        }
        return list;
    }

    public static string FloatList2String(List<float> list)
    {
        sb.Length = 0;
        if (list != null)
        {
            for (var i = 0; i < list.Count; i++)
            {
                sb.Append(list[i].ToString());
            }
        }
        return sb.ToString();
    }
}
