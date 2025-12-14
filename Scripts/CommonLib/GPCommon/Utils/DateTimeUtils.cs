using System;

namespace GPCommon
{
    /// <summary>
    /// Note that DateTime.Now is designed to be used when you want to display the current date and time on a machine.
    /// or store such a value in local log files where you want the local time to be used
    /// https://dzone.com/articles/darkness-behind-datetimenow
    /// </summary>
    public static class DateTimeUtils
    {
        public static readonly DateTime BaseTime = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public static string DefaultNowDateTimeStr => DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");

        public static double NowDateTimestampInSec => (DateTime.UtcNow - BaseTime).TotalSeconds;

        public static double NowDateTimestampInMilli => (DateTime.UtcNow - BaseTime).TotalMilliseconds;

        public static string ToMilliDateTimeStrFormat(this long timestampInMilli, string format = "yy/MM/dd HH:mm:ss")
        {
            var dateTime = TimeZone.CurrentTimeZone.ToLocalTime(BaseTime).AddMilliseconds(timestampInMilli);
            return dateTime.ToString(format);
        }

        public static string ToSecDateTimeStrFormat(this long timestampInSec, string format = "yy/MM/dd HH:mm:ss")
        {
            var dateTime = TimeZone.CurrentTimeZone.ToLocalTime(BaseTime).AddSeconds(timestampInSec);
            return dateTime.ToString(format);
        }

        public static bool InTheTimeSpan(this long timestampInSec, string startTime, string endTime)
        {
            //判断当前时间是否在时间段内
            var time1 = DateTime.Parse(startTime).TimeOfDay;
            var time2 = DateTime.Parse(endTime).TimeOfDay;
            var curTime = TimeZone.CurrentTimeZone.ToLocalTime(BaseTime).AddMilliseconds(timestampInSec).TimeOfDay;

            return curTime > time1 && curTime < time2;
        }
    }
}