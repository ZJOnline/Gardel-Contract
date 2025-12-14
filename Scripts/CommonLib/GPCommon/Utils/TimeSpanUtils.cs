using System;

namespace GPCommon
{
    public static class TimeSpanUtils
    {
        public class TimeSpanFormat
        {
            public Func<TimeSpan, string> Day;
            public Func<TimeSpan, string> Hour;
            public Func<TimeSpan, string> Minute;
            public Func<TimeSpan, string> Second;

            public string Format(TimeSpan time)
            {
                var dayPart = "";
                var hourPart = "";
                var minutePart = "";
                var secondPart = "";

                if (Day != null)
                    dayPart = Day(time);

                if (Hour != null)
                    hourPart = Hour(time);

                if (Minute != null)
                    minutePart = Minute(time);

                if (Second != null)
                    secondPart = Second(time);

                return $"{dayPart}{hourPart}{minutePart}{secondPart}";
            }
        }

        public static readonly TimeSpanFormat DefaultTimeSpanFormat = new TimeSpanFormat()
        {
            Day = (n) => n.Days > 0 ? $"{n.Days}d" : "",
            Hour = (n) => n.Hours > 0 ? $"{n.Hours}h" : "",
            Minute = (n) => n.Minutes > 0 ? $"{n.Minutes}m" : "",
            Second = (n) => $"{n.Seconds}s"
        };

        public static string ToSecTimespanStrFormat(this int sec, TimeSpanFormat format)
        {
            var time = TimeSpan.FromSeconds(sec);
            return format.Format(time);
        }

        public static string ToMilliTimespanStrFormat(this int milli, TimeSpanFormat format)
        {
            var time = TimeSpan.FromMilliseconds(milli);
            return format.Format(time);
        }
    }
}