using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using GameClass;

public static class EnumLabelEx
{
    public static string[] GetEnumText<T>()
    {
        var type = typeof(T);

        return GetEnumText(type);
    }

    public static string[] GetEnumText(Type enumType)
    {
        var names=Enum.GetNames(enumType);
        string[] values = new string[names.Length];
        // 获取枚举所对应的名称
        for (int i = 0; i < names.Length; i++)
        {
            FieldInfo info = enumType.GetField(names[i]);
            var atts = info.GetCustomAttributes(typeof(EnumLabelAttribute), false);
            values[i] = atts.Length > 0 ? (atts[0] as EnumLabelAttribute).name : info.Name;
        }

        return values;
    }
}



