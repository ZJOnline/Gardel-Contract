using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public static class MonoTimeUtils
{
    static StringBuilder sb = new StringBuilder();
    const string MSTimeZero = "00:00";
    /// <summary>
    /// 当小时为0时不显示小时{00:00:00} {00:00}
    /// </summary>
    /// <param name="time"></param>
    /// <returns></returns>
    public static string ToAutoHourMinuteSecondString(this TimeSpan time)
    {
        if (time.TotalSeconds <= 0)
        {
            return MSTimeZero;
        }
        sb.Length = 0;
        if (time.Hours > 0)
        {
            sb.Append(((int)time.TotalHours).ToString("00"));
            sb.Append(":");
        }
        sb.Append(time.Minutes.ToString("00"));
        sb.Append(":");
        sb.Append(time.Seconds.ToString("00"));
        return sb.ToString();
    }
}
