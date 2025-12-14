using UnityEngine;
using System.Collections;
using System;
namespace ETHotfix
{

    public enum ShowTimeType
    {
        /// <summary>
        /// 大于24小时显示 天 小时 分 主要用于活动（长时间）
        /// </summary>
        AutoDHMS,
        /// <summary>
        /// 不管是否小于一小时任然显示小时
        /// </summary>
        FullHourMinuteSecond,
        /// <summary>
        /// 当小于一小时不显示小时
        /// </summary>
        AutoHourMinuteSecond,
        /// <summary>
        /// 显示小时分
        /// </summary>
        AutoHourMinute,
        /// <summary>
        /// 显示秒
        /// </summary>
        Second,
        /// <summary>
        /// 大于24小时只显示 天，否则显示 小时 分
        /// </summary>
        AutoDayOrHMS,
        /// <summary>
        /// 不显示秒
        /// </summary>
        NotShowSeceond,
        /// <summary>
        /// 一直显示小时分钟秒 71:59:59
        /// </summary>
        AutoHMS,
    }
    public static class TimeUtils
    {

        const string HMSTimeZero = "00:00:00";
        const string HMTimeZero = "00:00";
        const string MSTimeZero = "00:00";
        const string MTimeZero = "00";
        public static string ToStr(this TimeSpan span, ShowTimeType type = ShowTimeType.AutoDHMS)
        {
            switch (type)
            {
                case ShowTimeType.AutoDHMS:
                    return span.ToAutoDHMS();
                case ShowTimeType.AutoHourMinute:
                    return span.ToAutoHourMinuteString();
                case ShowTimeType.AutoHourMinuteSecond:
                    return span.ToAutoHourMinuteSecondString();
                case ShowTimeType.FullHourMinuteSecond:
                    return span.ToFullHourMinuteSecondString();
                case ShowTimeType.Second:
                    return span.ToSecondString();
                case ShowTimeType.AutoDayOrHMS:
                    return span.ToAutoDayOrHMS();
                case ShowTimeType.NotShowSeceond:
                    return span.ToNotShowSeceond();
                case ShowTimeType.AutoHMS:
                    return span.ToAutoHMS();
            }
            return span.ToAutoHourMinuteString();
        }
        /// <summary>
        /// {0}天 or {0:00}:{1:00}:{2:00}
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToAutoDayOrHMS(this TimeSpan time)
        {
            if (time.TotalSeconds < 0)
            {
                return HMSTimeZero;
            }
            else
            {
                if (time.Days > 0)
                {
                    return string.Format(GameDocument.Instance.StrLib[2185], time.Days);
                }
                else
                {
                    return time.ToFullHourMinuteSecondString();
                }
            }
        }
        /// <summary>
        /// {0}天/{1}小时{2}分 不足小时时，不显示小时时，只显示分钟
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToNotShowSeceond(this TimeSpan time)
        {
            if (time.Days > 0)
            {
                return string.Format(GameDocument.Instance.StrLib[1662], time.Days);
            }
            if (time.Hours > 0)
            {
                return string.Format(GameDocument.Instance.StrLib[1613], time.Hours, time.Minutes.ToString("00"));
            }
            return string.Format(GameDocument.Instance.StrLib[3491], (int)time.TotalMinutes);
        }
        /// <summary>
        /// {0}天/{1:00}:{2:00}:{3:00}
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToAutoDHMS(this TimeSpan time)
        {
            if (time.TotalSeconds < 0)
            {
                return HMSTimeZero;
            }
            if (time.Days > 0)
            {
                return string.Format(GameDocument.Instance.StrLib[2099], time.Days, time.Hours, time.Minutes, time.Seconds);
            }
            return time.Hours.ToString("00") + ":" + time.Minutes.ToString("00") + ":" + time.Seconds.ToString("00");
        }

        public static string ToAutoHMS(this TimeSpan time)
        {
            if (time.TotalSeconds < 0)
            {
                return HMSTimeZero;
            }

            return
                $"{(time.Hours + time.Days * 24).ToString("00")}:{time.Minutes.ToString("00")}:{time.Seconds.ToString("00")}";
        }

        /// <summary>
        /// 当小时为0时仍然显示小时
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToFullHourMinuteSecondString(this TimeSpan time)
        {
            if (time.TotalSeconds < 0)
            {
                return HMSTimeZero;
            }
            string secondStr = time.Seconds.ToString("00");
            int hours = (int)time.TotalHours;
            string hoursStr = hours.ToString();
            if (hours <= 10)
            {
                hoursStr = hours.ToString("00");
            }
            return hoursStr + ":" + time.Minutes.ToString("00") + ":" + secondStr;
        }
        /// <summary>
        /// 只显示分钟和秒
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToMinuteSecondString(this TimeSpan time)
        {
            if (time.TotalSeconds < 0)
            {
                return HMTimeZero;
            }
            string secondStr = time.Seconds.ToString("00");
            return ((int)time.TotalMinutes).ToString("00") + ":" + secondStr;
        }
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
            string hourStr = "";
            if (time.Hours > 0)
                hourStr = ((int)time.TotalHours).ToString("00") + ":";
            string secondStr = time.Seconds.ToString("00");
            return hourStr + time.Minutes.ToString("00") + ":" + secondStr;
        }
        /// <summary>
        /// 省略秒,当小时为0时不显示小时 {00:00:00} {00:00}
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToAutoHourMinuteString(this TimeSpan time)
        {
            if (time.TotalSeconds < 0)
            {
                return MTimeZero;
            }
            string hourStr = "";
            if (time.Hours > 0)
                hourStr = ((int)time.TotalHours).ToString() + ":";
            return hourStr + time.Minutes.ToString("00");
        }

        /// <summary>
        /// <para>TotalHours>0 ------> n小时  </para>
        /// <para>TotalMinites>0 ------> n分钟  </para>
        /// <para>TotalSeconds>0 ------> n秒  </para>
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static string ToAutoHourMinSecString(this TimeSpan time)
        {
            if (time.TotalHours > 0) return string.Format(GameDocument.Instance.StrLib[3490], (int)time.TotalHours);
            else if (time.TotalMinutes > 0) return string.Format(GameDocument.Instance.StrLib[3491], (int)time.TotalMinutes);
            else return string.Format(GameDocument.Instance.StrLib[3492], (int)time.TotalSeconds);
        }

        public static string ToSecondString(this TimeSpan time)
        {
            return Mathf.CeilToInt((float)time.TotalSeconds).ToString();
        }
        /// <summary>
        ///  ex:"2017年11月14日 10:46:56"
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static string ToYYMMDDString(this DateTime dateTime)
        {
            return dateTime.ToString(GameDocument.Instance.StrLib[712]);
        }
        /// <summary>
        ///  ex:"2017年11月14日 10:46:56"
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static string ToYYMMDDHHMMSSString(this DateTime dateTime)
        {
            return dateTime.ToString(GameDocument.Instance.StrLib[80031]);
        }
        /// <summary>
        /// 周几hh：mm
        /// </summary>
        /// <param name="dateTime"></param>
        /// <returns></returns>
        public static string ToWHHMMString(this DateTime dateTime)
        {
            int dayOfWeek = (int)dateTime.DayOfWeek;
            string weekStr = GameDocument.Instance.StrLib[940000 + dayOfWeek] + ColorStringUtil.Space;
            return weekStr + dateTime.ToString(GameDocument.Instance.StrLib[80033]);
        }
    }

}