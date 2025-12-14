using ETHotfix;
using ETHotfix.GameManager;
using ETHotfix.GameManager.MistRule;
using ETHotfix.PetUtils;
using ETHotfix.Proto;
using ETModel.Proto;
using Excel;
using FightLogic_Hotfix.Scripts.Data;
using GameClass;
using GameClass.UI;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static ETHotfix.UIObject;

public static class CommonTools
{
    public static readonly string schineseExt = "_CN";
    public static readonly string tchineseExt = "_TW";
    public static readonly string englishExt = "_EN";
    public static readonly string sexExt0 = "Sex_0";
    public static readonly string sexExt1 = "Sex_1";
    /// <summary>
    /// 截取的最大宽度
    /// </summary>
    private const int MAX_WIDTH = 100;
    public static int RetCodeBase = 1000000;
    public static int MistCodeBase = 20000000;
    public static int TheWarCodeBase = 30000000;
    /// <summary>
    /// 截取省略点
    /// </summary>
    public const string StrSuffix = "...";

    /// <summary> 1970-1-1的时间 </summary>
    public static DateTime BaseTime = new DateTime(1970, 1, 1);

    private static DateTime s_TimeStart;
    private static int _serverTimeZone;

    public static string MinuteTimeStr
    {
        get { return DateTime.Now.ToString("yy-MM-dd_HH_mm"); }
    }

    public static string SecTimeStr
    {
        get { return DateTime.Now.ToString("yy-MM-dd_HH_mm_ss"); }
    }

    public static string MilliTimeStr
    {
        get { return DateTime.Now.ToString("yy-MM-dd_HH_mm_ss fff"); }
    }

    public static DateTime SecTimestampToDateTime(int secTimestamp)
    {
        return BaseTime.AddSeconds(secTimestamp);
    }

    public static DateTime TimestampToDateTime(long timestamp)
    {
        return BaseTime.AddMilliseconds(timestamp);
    }

    public static DateTime SecTimestampToServerZoneDateTime(int secTimestamp)
    {
        return SecTimestampToDateTime(secTimestamp).ToServerTimeZone();
    }

    public static DateTime TimestampToServerZoneDateTime(long timestamp)
    {
        return TimestampToDateTime(timestamp).ToServerTimeZone();
    }

    /// <summary>
    /// 转时间戳
    /// </summary>
    /// <param name="dateTime"></param>
    /// <param name="isServerTimeZone">是：服务器时区。 否：0时区</param>
    /// <returns></returns>
    public static long DateTimeToTimestamp(this DateTime dateTime, bool isServerTimeZone = false)
    {
        if (isServerTimeZone)
        {
            return (long)(dateTime.ToZeroTimeZone() - BaseTime).TotalMilliseconds;
        }
        else
        {
            return (long)(dateTime - BaseTime).TotalMilliseconds;
        }
    }

    /// <summary>
    /// 0时区转服务器时区
    /// </summary>
    /// <param name="dateTime"></param>
    /// <returns></returns>
    public static DateTime ToServerTimeZone(this DateTime dateTime)
    {
        return dateTime.AddHours(_serverTimeZone);
    }

    /// <summary>
    /// 服务器时区转0时区
    /// </summary>
    /// <param name="dateTime"></param>
    /// <returns></returns>
    public static DateTime ToZeroTimeZone(this DateTime dateTime)
    {
        return dateTime.AddHours(-_serverTimeZone);
    }


    /// <summary>
    /// 服务器时间（0时区）
    /// </summary>
    public static DateTime ServerTime => s_TimeStart.AddSeconds(UnityEngine.Time.realtimeSinceStartup);

    /// <summary>
    /// 服务器时间（服务器时区：_serverTimeZone)
    /// </summary>
    public static DateTime ServerTimeByTimeZone => ServerTime.ToServerTimeZone();

    /// <summary>
    /// 当前时间戳
    /// </summary>
    public static double CurrentTimestamp => (ServerTime - BaseTime).TotalMilliseconds;

    /// <summary>
    /// 当天的刷新时间（服务器时区）
    /// </summary>
    public static DateTime CurrentRefreshTimeByTimeZone => new DateTime(ServerTimeByTimeZone.Year, ServerTimeByTimeZone.Month, ServerTimeByTimeZone.Day).AddHours(GameDocument.Instance.GameConfig.resettime);


    /// <summary>
    /// 下一次刷新时间（服务器时区）
    /// </summary>
    public static DateTime NextRefreshTimeByTimeZone => CurrentRefreshTimeByTimeZone < ServerTimeByTimeZone ? CurrentRefreshTimeByTimeZone.AddHours(24) : CurrentRefreshTimeByTimeZone;

    /// <summary>
    /// 下一次刷新时间（0时区）
    /// </summary>
    public static DateTime NextRefreshTime => NextRefreshTimeByTimeZone.ToZeroTimeZone();


    /// <summary>
    /// 每周的刷新时间（服务器时区）
    /// </summary>
    public static DateTime WeeklyRefreshTimeByTimeZone => GetWeekDayByCurrentTime(ServerTimeByTimeZone, DayOfWeek.Sunday, GameDocument.Instance.GameConfig.resettime, 0, 0);

    /// <summary>
    /// 每周的刷新时间(0时区)
    /// </summary>
    public static DateTime WeeklyRefreshTime => WeeklyRefreshTimeByTimeZone.ToZeroTimeZone();

    /// <summary>
    /// 通过开始时间戳算当前是第几天
    /// </summary>
    /// <returns></returns>
    public static int GetDaysByStartTimestamp(long startTime)
    {
        var firstDayTime = TimestampToServerZoneDateTime(startTime);
        DateTime firstDayeRefresh = new DateTime(firstDayTime.Year, firstDayTime.Month, firstDayTime.Day).AddHours(GameDocument.Instance.GameConfig.resettime);
        firstDayeRefresh = firstDayeRefresh < firstDayTime ? firstDayeRefresh.AddHours(24) : firstDayeRefresh;
        return (NextRefreshTimeByTimeZone - firstDayeRefresh).Days + 1;
    }

    public static void DoResetNowTime(long serverTime)
    {
        DateTime dateTimeStart = BaseTime.AddMilliseconds(serverTime);
        s_TimeStart = dateTimeStart.AddSeconds(-UnityEngine.Time.realtimeSinceStartup);
    }

    public static void SetServerTimeZone(string timeZoneStr)
    {
        try
        {
            if (string.IsNullOrEmpty(timeZoneStr))
            {
                ServerTimeZoneError(timeZoneStr);
                return;
            }

            timeZoneStr = timeZoneStr.Replace("GMT", string.Empty);
            if (int.TryParse(timeZoneStr, out int result))
            {
                _serverTimeZone = result;
                Debug.Log($"ServerTimeZone：{_serverTimeZone}");
            }
            else
            {
                ServerTimeZoneError(timeZoneStr);
            }
        }
        catch
        {
            ServerTimeZoneError(timeZoneStr);
        }
    }

    private static void ServerTimeZoneError(string timeZoneStr)
    {
        TipsView.ShowTipsView(9013);
        Log.Error($"服务器时区解析失败:{timeZoneStr}");
    }

    public static bool CheckMaillValid(string mail)
    {
        string EMAIL_REGEXEXPRESSION =
          @"[\w!#$%&'*+/=?^_`{|}~-]+(?:\.[\w!#$%&'*+/=?^_`{|}~-]+)*@(?:[\w](?:[\w-]*[\w])?\.)+[\w](?:[\w-]*[\w])?";
        Regex regex = new Regex(EMAIL_REGEXEXPRESSION);
        var matches = regex.Matches(mail);
        return matches.Count == 1;
    }

    public static bool CheckPhoneValid(string phone)
    {
        string EMAIL_REGEXEXPRESSION =
         @"^1\d{10}$";
        Regex regex = new Regex(EMAIL_REGEXEXPRESSION);
        var matches = regex.Matches(phone);
        return matches.Count == 1;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <para>1 : 验证成功</para>
    /// <para>2 : 长度错误</para>
    /// <para>3 : 不能为纯数字</para>
    /// <returns></returns>
    public static int CheckNameValid(string name)
    {
        Regex regex = new Regex(@"^\d+$", RegexOptions.Singleline);
        //   Regex regex2 = new Regex(@"\s", RegexOptions.Singleline);
        Regex reg = new Regex(@"^[a-zA-Z0-9_\u4e00-\u9fa5]+$", RegexOptions.Singleline);
        var match = regex.Match(name);
        if (match.Success)
        {
            return 3;
        }
        else
        {
            //判断字符限制                
            var nameWeight = name.GetStringWeight();

            if (nameWeight >= 2 && nameWeight <= 14)
            {
                Match m = reg.Match(name);
                if (m.Success)
                {
                    return 1;
                }
                else
                {
                    return 4;
                }
            }
            else
            {
                return 2;
            }
        }
    }
    public static int GetStringWeight(this string content)
    {
        int weight = 0;
        foreach (Char _char in content)
        {
            if (_char > 255)
                weight += 2;
            else
                weight += 1;
        }

        return weight;
    }
    public static int FindIndexEx<T>(this IList<T> list, Func<T, bool> matchFunc)
    {
        for (int i = 0; i < list.Count; i++)
        {
            var item = list[i];
            bool isMatch = matchFunc.Invoke(item);
            if (isMatch)
                return i;
        }

        return -1;
    }
    public static int Max(this IList<int> list)
    {
        int max = int.MinValue;
        foreach (var item in list)
        {
            if (item > max)
            {
                max = item;
            }
        }
        return max;
    }
    public static int Min(this IList<int> list)
    {
        int min = int.MaxValue;
        foreach (var item in list)
        {
            if (item < min)
            {
                min = item;
            }
        }
        return min;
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

        Vector2 uvCenter = new Vector2(sx + wr_2, 1 - (sy + hr_2));
        return uvCenter;
    }

    public static (DateTime start, DateTime end) GetTime(this Cycle_TimeLimit timeLimit)
    {
        var startTime = timeLimit.BeginTimestamp == -1 ? DateTime.MinValue : TimestampToServerZoneDateTime(timeLimit.BeginTimestamp);
        var endTime = timeLimit.EndTimestamp == -1 ? DateTime.MaxValue : TimestampToServerZoneDateTime(timeLimit.EndTimestamp);

        return (startTime, endTime);
    }

    public static (DateTime start, DateTime end) GetTime(this Cycle_Day dayCycle)
    {
        var nowTime = ServerTimeByTimeZone;
        var beginTime = nowTime.Date.AddMinutes(dayCycle.StartOfDay);
        var endTime = nowTime.Date.AddMinutes(dayCycle.EndOfDay);

        if (nowTime < endTime)
            return (beginTime, endTime);
        else
            return (beginTime.AddDays(1), endTime.AddDays(1));
    }

    public static (DateTime start, DateTime end) GetTime(this Cycle_Month monthCycle)
    {
        var nowTime = ServerTimeByTimeZone;
        DateTime beginTime = default;
        DateTime endTime = default;
        foreach (var day in monthCycle.DayOfMonth)
        {
            beginTime = new DateTime(nowTime.Year, nowTime.Month, day).AddMinutes(monthCycle.StartOfDay);
            endTime = new DateTime(nowTime.Year, nowTime.Month, day).AddMinutes(monthCycle.EndOfDay);
            if (nowTime < endTime)
                return (beginTime, endTime);
        }
        //如果当前时间大于该月份任何一个周期,则取下一个月的第一个时间范围
        beginTime = new DateTime(nowTime.Year, nowTime.Month, monthCycle.DayOfMonth[0])
            .AddMonths(1).AddMinutes(monthCycle.StartOfDay);
        endTime = new DateTime(nowTime.Year, nowTime.Month, monthCycle.DayOfMonth[0])
            .AddMonths(1).AddMinutes(monthCycle.EndOfDay);

        return (beginTime, endTime);
    }
    public static int GetWeekIntDay(this DayOfWeek dayOfWeek)
    {
        int ChineseDayofWeek = (int)dayOfWeek == 0 ? 7 : (int)dayOfWeek;//将周日的值替换为7
        return ChineseDayofWeek;
    }
    public static (DateTime start, DateTime end) GetTime(this Cycle_Week weekCycle)
    {
        var nowTime = ServerTimeByTimeZone;
        DateTime beginTime = default;
        DateTime endTime = default;
        int ChineseDayofWeek = nowTime.DayOfWeek.GetIndexByDayOfWeek();//将周日的值替换为7
        foreach (var day in weekCycle.DayOfWeekList)
        {
            beginTime = nowTime.Date.AddDays(day - ChineseDayofWeek).AddMinutes(weekCycle.StartOfDay);
            endTime = nowTime.Date.AddDays(day - ChineseDayofWeek).AddMinutes(weekCycle.EndOfDay);
            if (nowTime < endTime)
                return (beginTime, endTime);
        }
        //如果当前时间大于该周任何一个周期,则取下一周的第一个时间范围
        beginTime = nowTime.Date
            .AddDays(weekCycle.DayOfWeekList[0] - ChineseDayofWeek)
            .AddMinutes(weekCycle.StartOfDay)
            .AddDays(7);
        endTime = nowTime.Date
            .AddDays(weekCycle.DayOfWeekList[0] - ChineseDayofWeek)
            .AddMinutes(weekCycle.EndOfDay)
            .AddDays(7);

        return (beginTime, endTime);
    }

    public static string GetWeekDayString(this int dayOfWeek)
    {
        switch (dayOfWeek)
        {
            case 1: return GameDocument.Instance.StrLib[2194];
            case 2: return GameDocument.Instance.StrLib[2195];
            case 3: return GameDocument.Instance.StrLib[2196];
            case 4: return GameDocument.Instance.StrLib[2197];
            case 5: return GameDocument.Instance.StrLib[2198];
            case 6: return GameDocument.Instance.StrLib[2199];
            case 7: return GameDocument.Instance.StrLib[2200];
            default: return string.Empty;
        }
    }
    /// <summary>
    ///  由当前时间获得周几的时间(目标时间一定大于当前时间)
    /// </summary>
    /// <param name="currentTime">当前时间</param>
    /// <param name="dayOfWeek">周几</param>
    /// <returns></returns>
    public static DateTime GetWeekDayByCurrentTime(DateTime currentTime, DayOfWeek dayOfWeek, int hour = 0, int minute = 0, int second = 0)
    {
        DateTime targetTime = currentTime.AddDays(-currentTime.DayOfWeek.GetIndexByDayOfWeek() + dayOfWeek.GetIndexByDayOfWeek());
        targetTime = new DateTime(targetTime.Year, targetTime.Month, targetTime.Day, hour, minute, second);
        if (targetTime < currentTime)
        {
            targetTime = targetTime.AddDays(7);
        }
        return targetTime;
    }
    public static int GetIndexByDayOfWeek(this DayOfWeek dayOfWeek)
    {
        if (dayOfWeek == DayOfWeek.Sunday)
        {
            return 7;
        }
        return (int)dayOfWeek;
    }
    /// <summary>
    /// 验证密码合法性
    /// <para>1 : 验证成功</para>
    /// <para>2 : 密码长度错误</para>
    /// <para>3 : 包含特殊字符</para>
    /// </summary>
    /// <param name="password"></param>
    /// <returns></returns>
    public static int CheckPasswordValid(string password)
    {
        Regex regex = new Regex(@"^[A-Za-z0-9]+$", RegexOptions.Singleline);
        var match = regex.Match(password);
        if (match.Success)
        {
            if (password.Length >= 6 && password.Length <= 16)
            {
                return 1;
            }
            else
            {
                return 2;
            }
        }
        else
        {
            if (string.IsNullOrEmpty(password))
            {
                return 2;
            }
            return 3;
        }
    }
    public static string GetNotCornerTypeRes(int type)
    {
        switch (type)
        {
            case 0: return UISpriteLoader.UIBase2._common_icon_zhiye_all;
            case 1: return UISpriteLoader.UIBase2._common_icon_zhiye_ziran2;
            case 2: return UISpriteLoader.UIBase2._common_icon_zhiye_manhuang2;
            case 3: return UISpriteLoader.UIBase2._common_icon_zhiye_shenyuan2;
            case 4: return UISpriteLoader.UIBase2._common_icon_zhiye_diyu2;
        }
        return string.Empty;
    }
    public static string GetAncientCallTypeRes(int type)
    {
        switch (type)
        {
            case 0: return UISpriteLoader.AncientTransfer._ygzh_quanbu;
            case 1: return UISpriteLoader.AncientTransfer._ygzh_ziran;
            case 2: return UISpriteLoader.AncientTransfer._ygzh_manhuang;
            case 3: return UISpriteLoader.AncientTransfer._ygzh_shenyuan;
            case 4: return UISpriteLoader.AncientTransfer._ygzh_diyu;
        }
        return string.Empty;
    }

    public static string ParsingNetworkIssu(string desc)
    {
        var tips = desc;
        if (tips.Contains("Json Parse Exception:"))
        {
            tips = GameDocument.Instance.StrLib[288];
        }
        else if (tips.Contains("WebAPI Request Failed"))
        {
            tips = GameDocument.Instance.StrLib[289];
        }
        return tips;
    }

    public static string GetStringEllipsis(this string content, int length)
    {
        int weight = 0;
        int i = 0;
        for (; i < content.Length; i++)
        {
            Char _char = content[i];
            if (_char > 255)
            {
                if (weight + 2 > length)
                {
                    break;
                }
                weight += 2;
            }
            else
            {
                if (weight + 1 > length)
                {
                    break;
                }
                weight += 1;
            }
        }
        if (i > content.Length)
        {
            return content.Substring(0, i) + "...";
        }
        return content;
    }
    #region text 截取固定长度
    /// <summary>
    /// 根据maxWidth来截断input拿到子字符串并设置
    /// </summary>
    /// <param name="content"></param>
    /// <param name="maxWidth"></param>
    /// <returns></returns>
    public static void SetStripLength(this Text text, string input, int maxWidth = MAX_WIDTH)
    {
        string content = Html2Text(input);
        if (string.IsNullOrEmpty(content))
        {
            text.text = string.Empty;
            return;
        }
        int suffixLength = text.CalculateLengthOfText(StrSuffix);

        int totalLength = 0;
        Font myFont = text.font;  //chatText is my Text component
        string str = input.Replace(content, "{0}");
        myFont.RequestCharactersInTexture(content, text.fontSize, text.fontStyle);
        CharacterInfo characterInfo = new CharacterInfo();

        char[] arr = content.ToCharArray();
        bool needStrip = false;
        foreach (char c in arr)
        {
            myFont.GetCharacterInfo(c, out characterInfo, text.fontSize);
            totalLength = totalLength + characterInfo.advance;
            if (totalLength > maxWidth)
            {
                needStrip = true;
                break;
            }
        }
        if (needStrip)//需要截断时
        {
            totalLength = suffixLength;
            int i = 0;
            bool isStrip = false;
            foreach (char c in arr)
            {
                myFont.GetCharacterInfo(c, out characterInfo, text.fontSize);

                int newLength = totalLength + characterInfo.advance;
                if (newLength > maxWidth)
                {
                    //if (Mathf.Abs(newLength - maxWidth) > Mathf.Abs(maxWidth - totalLength))
                    //{
                    isStrip = true;
                    break;
                    //}
                    //else
                    //{
                    //    totalLength = newLength;
                    //    i++;
                    //    break;
                    //}
                }
                totalLength += characterInfo.advance;
                i++;
            }

            string newContent = content.Substring(0, i);
            if (isStrip)//有截断需要加省略符号
            {
                newContent += StrSuffix;
            }
            text.text = string.Format(str, newContent);
        }
        else
        {
            text.text = input;
        }

    }
    /// <summary>
    /// 计算字符串在指定text控件中的长度
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>
    public static int CalculateLengthOfText(this Text text, string message)
    {
        int totalLength = 0;
        Font myFont = text.font;  //chatText is my Text component
        myFont.RequestCharactersInTexture(message, text.fontSize, text.fontStyle);
        CharacterInfo characterInfo = new CharacterInfo();

        char[] arr = message.ToCharArray();

        foreach (char c in arr)
        {
            myFont.GetCharacterInfo(c, out characterInfo, text.fontSize);

            totalLength += characterInfo.advance;
        }

        return totalLength;

    }
    #endregion

    public static string GetCornerTypeRes(int type)
    {
        switch (type)
        {
            case 1: return UISpriteLoader.UIBase2._common_icon_zhiye_ziran;
            case 2: return UISpriteLoader.UIBase2._common_icon_zhiye_manhuang;
            case 3: return UISpriteLoader.UIBase2._common_icon_zhiye_shenyuan;
            case 4: return UISpriteLoader.UIBase2._common_icon_zhiye_diyu;
        }
        return string.Empty;
    }
    public static void SetMineIcon(this Image image, Mine mine)
    {
        image.SetSprite(GetMineIcon(mine.Quality, mine.Level));
    }

    public static string GetMineEffect(EnumMineQuality mineQuality, EnumMineLevel mineLevel)
    {
        if (mineLevel == EnumMineLevel.EmlLow && mineQuality == EnumMineQuality.EmqPoor)
        {
            return null;
        }
        else if (mineLevel == EnumMineLevel.EmlLow && mineQuality == EnumMineQuality.EmqNormal)
        {
            return UIEffectloader.ui_mine1_2;
        }
        else if (mineLevel == EnumMineLevel.EmlLow && mineQuality == EnumMineQuality.EmqRich)
        {
            return UIEffectloader.ui_mine1_3;
        }
        else if (mineLevel == EnumMineLevel.EmlMiddle && mineQuality == EnumMineQuality.EmqPoor)
        {
            return null;
        }
        else if (mineLevel == EnumMineLevel.EmlMiddle && mineQuality == EnumMineQuality.EmqNormal)
        {
            return UIEffectloader.ui_mine2_2;
        }
        else if (mineLevel == EnumMineLevel.EmlMiddle && mineQuality == EnumMineQuality.EmqRich)
        {
            return UIEffectloader.ui_mine2_3;
        }
        else if (mineLevel == EnumMineLevel.EmlHigh && mineQuality == EnumMineQuality.EmqPoor)
        {
            return null;
        }
        else if (mineLevel == EnumMineLevel.EmlHigh && mineQuality == EnumMineQuality.EmqNormal)
        {
            return UIEffectloader.ui_mine3_2;
        }
        else if (mineLevel == EnumMineLevel.EmlHigh && mineQuality == EnumMineQuality.EmqRich)
        {
            return UIEffectloader.ui_mine3_3;
        }

        return default;
    }

    public static string GetMineIcon(EnumMineQuality mineQuality, EnumMineLevel mineLevel)
    {
        if (mineLevel == EnumMineLevel.EmlLow && mineQuality == EnumMineQuality.EmqPoor)
        {
            return UISpriteLoader.MinecraftTipView._mine1_1;
        }
        else if (mineLevel == EnumMineLevel.EmlLow && mineQuality == EnumMineQuality.EmqNormal)
        {
            return UISpriteLoader.MinecraftTipView._mine1_2;
        }
        else if (mineLevel == EnumMineLevel.EmlLow && mineQuality == EnumMineQuality.EmqRich)
        {
            return UISpriteLoader.MinecraftTipView._mine1_3;
        }
        else if (mineLevel == EnumMineLevel.EmlMiddle && mineQuality == EnumMineQuality.EmqPoor)
        {
            return UISpriteLoader.MinecraftTipView._mine2_1;
        }
        else if (mineLevel == EnumMineLevel.EmlMiddle && mineQuality == EnumMineQuality.EmqNormal)
        {
            return UISpriteLoader.MinecraftTipView._mine2_2;
        }
        else if (mineLevel == EnumMineLevel.EmlMiddle && mineQuality == EnumMineQuality.EmqRich)
        {
            return UISpriteLoader.MinecraftTipView._mine2_3;
        }
        else if (mineLevel == EnumMineLevel.EmlHigh && mineQuality == EnumMineQuality.EmqPoor)
        {
            return UISpriteLoader.MinecraftTipView._mine3_1;
        }
        else if (mineLevel == EnumMineLevel.EmlHigh && mineQuality == EnumMineQuality.EmqNormal)
        {
            return UISpriteLoader.MinecraftTipView._mine3_2;
        }
        else if (mineLevel == EnumMineLevel.EmlHigh && mineQuality == EnumMineQuality.EmqRich)
        {
            return UISpriteLoader.MinecraftTipView._mine3_3;
        }
        else
            return UISpriteLoader.MinecraftTipView._mine1_1;
    }
    /// <summary>
    /// 根据段位显示名字颜色
    /// </summary>
    /// <param name="name"></param>
    /// <param name="dan"></param>
    /// <returns></returns>
    public static string SetNameByDan(this string name, int dan)
    {
        return name.SetColorByForamt(COLOR_Yellow);
    }
    public static string SetPetNameByQuality(this string name, int quality)
    {
        return name.SetColorByForamt(GetQualityColorStr(quality));
    }
    public static string SetNameByQuality(this string name, int quality)
    {
        return name.SetColorByForamt(GetQualityColorStr(quality));
    }

    public static string Format(this string str, params object[] args)
    {
        if (args.Length > 0)
        {
            return string.Format(str, args);
        }

        return str;
    }
    public static string GetQualityResBg(int Quality)
    {
        return Quality.GetPetRarityCfg().bgicon;
    }


    public static void SetAnyPetSpriteByRarity(this Image img, int rarity)
    {
        if (img == null)
            return;
        string icon = rarity.GetRarityInfo().Cfg.uncertainicon;
        img.SetSprite(icon);
    }
    /// <summary>
    /// 有角标的类型
    /// </summary>
    /// <param name="image"></param>
    /// <param name="type"></param>
    public static void SetTypeRes(this Image image, int type)
    {
        image.gameObject.SetActive(true);
        image.SetSprite(GetCornerTypeRes(type));
    }
    /// <summary>
    /// 无角标的类型
    /// </summary>
    public static void SetNotCornerPetType(this Image image, int type)
    {
        image.gameObject.SetActive(true);
        image.SetSprite(GetNotCornerTypeRes(type));
    }
    /// <summary>
    /// 设置宠物标签
    /// 1 群伤 2. 爆发 3. 防御 4. 治疗 5. 增益 6. 减益 7. 控制
    /// </summary>
    /// <param name="image"></param>
    /// <param name="type"></param>
    public static void SetPetTag(this Image image, int type)
    {
        string spriteName = "";
        switch (type)
        {
            case 1: spriteName = UISpriteLoader.UIBase2._common_icon_biaoqian_qunshang; break;
            case 2: spriteName = UISpriteLoader.UIBase2._common_icon_biaoqian_baofa; break;
            case 3: spriteName = UISpriteLoader.UIBase2._common_icon_biaoqian_fangyu; break;
            case 4: spriteName = UISpriteLoader.UIBase2._common_icon_biaoqian_zhiliao; break;
            case 5: spriteName = UISpriteLoader.UIBase2._common_icon_biaoqian_zengyi; break;
            case 6: spriteName = UISpriteLoader.UIBase2._common_icon_biaoqian_jianyi; break;
            case 7: spriteName = UISpriteLoader.UIBase2._common_icon_biaoqian_kongzhi; break;
        }
        image.SetSprite(spriteName);
    }
    public readonly static int petTagStartStrId = 1043;
    /// <summary>
    /// 设置宠物标签
    /// 1 群伤 2. 爆发 3. 防御 4. 治疗 5. 增益 6. 减益 7. 控制
    /// </summary>
    /// <param name="image"></param>
    /// <param name="type"></param>
    public static string GetPetTagString(int type)
    {
        return GameDocument.Instance.StrLib[petTagStartStrId + type - 1];
    }
    //public static void SetStarBg(this Image image, int type)
    //{
    //    string spriteName = "";
    //    switch (type)
    //    {
    //        case 1: spriteName = UISpriteLoader.PetDelegate._cwwt_icon_renwudengji_baise; break;
    //        case 2: spriteName = UISpriteLoader.PetDelegate._cwwt_icon_renwudengji_lvse; break;
    //        case 3: spriteName = UISpriteLoader.PetDelegate._cwwt_icon_renwudengji_lanse; break;
    //        case 4: spriteName = UISpriteLoader.PetDelegate._cwwt_icon_renwudengji_zise; break;
    //        case 5: spriteName = UISpriteLoader.PetDelegate._cwwt_icon_renwudengji_chengse; break;
    //        case 6: spriteName = UISpriteLoader.PetDelegate._cwwt_icon_renwudengji_hongse; break;
    //    }
    //    image.SetSprite(spriteName);
    //}
    public static void SetProperty(this Image image, PetProperty property)
    {

        switch (property)
        {
            case PetProperty.AllMainProp:
                image.SetSprite(UISpriteLoader.UIBase2._mjts_icon_gongfangxue);
                break;
            case PetProperty.Attack:
                image.SetSprite(UISpriteLoader.UIBase2._mjts_icon_gongji);
                break;
            case PetProperty.Defensive:
                image.SetSprite(UISpriteLoader.UIBase2._mjts_icon_fangyu);
                break;
            case PetProperty.Health:
                image.SetSprite(UISpriteLoader.UIBase2._mjts_icon_shengming);
                break;
            case PetProperty.CriticalRate:
                image.SetSprite(UISpriteLoader.UIBase2._mjts_icon_baoji);
                break;
            case PetProperty.CriticalDamage:
                image.SetSprite(string.Empty);
                break;
            case PetProperty.Accuracy:
                image.SetSprite(string.Empty);
                break;
            case PetProperty.Miss:
                image.SetSprite(string.Empty);
                break;
            case PetProperty.Speed:
                image.SetSprite(string.Empty);
                break;
            case PetProperty.AttackSpeed:
                image.SetSprite(string.Empty);
                break;
            case PetProperty.CurrentHealth:
                image.SetSprite(string.Empty);
                break;
            case PetProperty.ExtendAttackRate:
                image.SetSprite(UISpriteLoader.UIBase2._mjts_icon_gongji);
                break;
            case PetProperty.ExtendDefenceRate:
                image.SetSprite(UISpriteLoader.UIBase2._mjts_icon_fangyu);
                break;
            case PetProperty.ExtendHealthRate:
                image.SetSprite(UISpriteLoader.UIBase2._mjts_icon_shengming);
                break;
            case PetProperty.ExtendCriticalRateRate:
                image.SetSprite(UISpriteLoader.UIBase2._mjts_icon_baoji);
                break;
            default:
                break;
        }
    }
    public static void SetQualityHaloRes(this Image image, int quality)
    {
        image.SetSprite(quality.GetPetRarityCfg().haloicon);
    }
    /// <summary>
    /// 宠物详情界面 特殊的品质图标
    /// </summary>
    /// <param name="image"></param>
    /// <param name="quality"></param>
    public static void SetPetQualitIcon(this Image image, int quality)
    {
        image.SetSprite(quality.GetPetRarityCfg().tagicon);
    }
    /// <summary>
    /// 获取品质名字
    /// </summary>
    /// <returns></returns>
    public static string GetPetQualitName(int quality)
    {
        return GameDocument.Instance.StrLib[quality.GetPetRarityCfg().tag].SetNameByQuality(quality);
    }

    /// <summary>
    /// 将千分比整形转换为百分比格式字符串
    /// <para>1000 ----> "100%" </para>
    /// <para>100 ----> "10%" </para>
    /// <para>150 ----> "15%" </para>
    /// <para>355 ----> "35.5%" </para>
    /// </summary>
    /// <param name="kiloNumber"></param>
    /// <returns></returns>
    public static string KiloPerToPercentFormatString(this int kiloNumber)
    {
        var intNumber = kiloNumber / 10;
        var dicelNumber = kiloNumber % 10;

        if (dicelNumber > 0)
            return $"{intNumber}.{dicelNumber}%";
        else
            return $"{intNumber}%";
    }

    /// <summary>
    /// 将千分比整形转换为小数格式字符串
    /// <para>1000 ----> "1" </para>
    /// <para>100 ----> "0.1" </para>
    /// <para>150 ----> "0.15" </para>
    /// <para>355 ----> "0.355" </para>
    /// </summary>
    /// <param name="kiloNumber"></param>
    /// <returns></returns>
    public static string KiloPerToFloatFormatString(this int kiloNumber)
    {
        var intNumber = kiloNumber / 1000;
        var dicelNumber = kiloNumber % 1000 / 100;

        if (dicelNumber > 0)
            return $"{intNumber}.{dicelNumber}";
        else
            return $"{intNumber}";
    }


    public static string GetQualityDiamonIcon(this int quality)
    {
        return quality.GetPetRarityCfg().diammonicon;
    }

    private static readonly string COLOR_Green = "#07e311ff";
    private static readonly string COLOR_Blue = "#4fe4ffff";
    private static readonly string COLOR_Purple = "#f54eff";
    private static readonly string COLOR_Yellow = "#ff9220ff";
    private static readonly string COLOR_Red = "#fd211cff";
    private static readonly string COLOR_White = "#ffffffff";

    public static string GetPetQualityColorStr(this int qualityCode)
    {
        return GetQualityColorStr(qualityCode);
    }
    public static string GetQualityColorStr(this int qualityCode)
    {
        return qualityCode.GetPetRarityCfg().namecolor;
    }
    public static Color GetQualityColor(this int qualityCode)
    {
        return GetQualityColorStr(qualityCode).ToColor();
    }

    public static string GetTeamName(this TeamInfo teamInfo)
    {
        if (string.IsNullOrEmpty(teamInfo.TeamName))
        {
            return GameDocument.Instance.StrLib[3100 + (int)(teamInfo.TeamNum)];
        }
        else
        {
            return teamInfo.TeamName;
        }

    }

    static public Color HexToColor(this uint val)
    {
        float inv = 1f / 255f;
        Color c = Color.black;
        c.r = inv * ((val >> 24) & 0xFF);
        c.g = inv * ((val >> 16) & 0xFF);
        c.b = inv * ((val >> 8) & 0xFF);
        c.a = inv * (val & 0xFF);
        return c;
    }

    public static void SetQualityResBg(this Image image, int quality)
    {
        image.gameObject.SetActive(true);
        image.SetSprite(GetQualityResBg(quality));
    }
    public static void SetPetQualityResBg(this Image image, int quality)
    {
        image.gameObject.SetActive(true);
        image.SetSprite(GetQualityResBg(quality));
    }

    public static void SetAlpha(this Image image, float a)
    {
        image.color = new Color(image.color.r, image.color.g, image.color.b, a);
    }



    public static List<RewardView> GetRewardView(string sreward)
    {
        var allRewards = new List<RewardView>();
        var rewards = sreward.Split('|');
        foreach (var item in rewards)
        {
            var reward = item.Split(',');
            if (reward.Length == 3)
            {
                if (int.TryParse(reward[0], out int type) && int.TryParse(reward[0], out int id) && int.TryParse(reward[0], out int num))
                {
                    allRewards.Add(new RewardView(type, id, num));
                }
            }
        }
        return allRewards;
    }


    public static List<RewardView> GetRewardView(this List<List<int>> ireward)
    {
        var allRewards = new List<RewardView>();
        for (var i = 0; i < ireward.Count; i++)
        {
            List<int> reward = ireward[i];
            allRewards.Add(new RewardView((RewardTypeEnum)reward[0], reward[1], reward[2]));
        }
        return allRewards;
    }


    public static List<PetPropertyData> GetPetPropertyData(this List<List<int>> iProperty)
    {
        var allPropertyData = new List<PetPropertyData>();
        for (var i = 0; i < iProperty.Count; i++)
        {
            List<int> Property = iProperty[i];
            allPropertyData.Add(new PetPropertyData((PetProperty)Property[0], Property[1]));
        }
        return allPropertyData;
    }

    public static EnumMineQuality GetQuality(this MineInfo mineData)
    {
        return (EnumMineQuality)GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MineBaseConfig>()["type"][mineData.CfgId].quality;
    }

    public static EnumMineLevel GetLevel(this MineInfo mineData)
    {
        return (EnumMineLevel)GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MineBaseConfig>()["type"][mineData.CfgId].level;
    }

    public static List<RewardView> GetRewardOption(this MineInfo mineData)
    {
        List<RewardView> res = new List<RewardView>();

        var config = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MineBaseConfig>()["type"][mineData.CfgId];
        if (config == null) return res;

        //添加矿区每日奖励
        var dailyConfig = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.MineRewardConfig>()["minerewardtype"][config.dailyminerewardlist[0]];
        if (dailyConfig != null)
        {
            res.Add(new RewardView(dailyConfig.rewartype, dailyConfig.rewardid, config.dailyminerewardlist[1]));
        }
        //添加标准奖励
        foreach (var rewardData in config.normalrewardlist)
        {
            res.Add(new RewardView(rewardData));
        }


        return res;
    }

    public static void FunctionUnLcokTips(EnumFunction enumFunction)
    {
        TipsView.ShowTipsView(GetUnlockTip(enumFunction));
    }
    public static string GetFunctionUnLcokTip(EnumFunction enumFunction)
    {
        return GetUnlockTip(enumFunction);

    }
    public static void FunctionUnLcokTips(int enumFunction)
    {
        FunctionUnLcokTips((EnumFunction)enumFunction);
    }

    public static string MainlinePassEffectStr(int nodeType)
    {
        switch (nodeType)
        {
            case 0: { return UIEffectloader.ui_zxcg_yicaozuo_putong; }
            //普通
            case 1: { return UIEffectloader.ui_zxcg_yicaozuo_putong; }
            //Boss
            case 2: { return UIEffectloader.ui_zxcg_tongguan_01; }
            //密码
            case 3: { return UIEffectloader.ui_zxcg_yicaozuo_jiguan; }
            //传送
            case 4: { return UIEffectloader.ui_zxcg_yicaozuo_chuansongm; }
        }
        return string.Empty;
    }



    public static string MainlineUnLockEffectStr(int nodeType)
    {
        switch (nodeType)
        {
            case 0: { return UIEffectloader.ui_zxcg_chufa_boss; }
            //普通
            case 1: { return UIEffectloader.ui_zxcg_chufa_putong; }
            //Boss
            case 2: { return UIEffectloader.ui_zxcg_chufa_boss; }
            //密码
            case 3: { return UIEffectloader.ui_zxcg_chufa_jiguan; }
            //传送
            case 4: { return UIEffectloader.ui_zxcg_chufa_chuansongm; }
        }
        return string.Empty;
    }
    /// <summary>
    /// 虚弱
    /// </summary>
    /// <param name="nodeType"></param>
    /// <returns></returns>
    public static string MainlineWeakEffectStr(int nodeType)
    {
        switch (nodeType)
        {
            case 0: { return UIEffectloader.ui_zxcg_xueruo_boss; }
            //普通
            case 1: { return UIEffectloader.ui_zxcg_xueruo_boss; }
            //Boss
            case 2: { return UIEffectloader.ui_zxcg_xueruo_boss; }
            //密码
            case 3: { return UIEffectloader.ui_zxcg_xueruo_boss; }
            //传送
            case 4: { return UIEffectloader.ui_zxcg_xueruo_boss; }
        }
        return string.Empty;
    }
    /// <summary>
    /// 增强
    /// </summary>
    /// <param name="nodeType"></param>
    /// <returns></returns>
    public static string MainlineEnhanceEffectStr(int nodeType)
    {
        switch (nodeType)
        {
            case 0: { return UIEffectloader.ui_zxcg_zengqiang_boss; }
            //普通
            case 1: { return UIEffectloader.ui_zxcg_zengqiang_boss; }
            //Boss
            case 2: { return UIEffectloader.ui_zxcg_zengqiang_boss; }
            //密码
            case 3: { return UIEffectloader.ui_zxcg_zengqiang_boss; }
            //传送
            case 4: { return UIEffectloader.ui_zxcg_zengqiang_boss; }
        }
        return string.Empty;
    }

    public static string MainlineShowEffectStr(int nodeType)
    {
        switch (nodeType)
        {
            case 0: { return UIEffectloader.ui_zxcg_weichufa_boss; }
            //普通
            case 1: { return UIEffectloader.ui_zxcg_weichufa_putong; }
            //Boss
            case 2: { return UIEffectloader.ui_zxcg_weichufa_boss; }
            //密码
            case 3: { return UIEffectloader.ui_zxcg_weichufa_jiguan; }
            //传送
            case 4: { return UIEffectloader.ui_zxcg_weichufa_chuansongm; }
        }
        return string.Empty;
    }

    public static bool FunctionUnLcokStatus(int enumFunction, List<int> UnLockPlayAnimOver)
    {
        var Config = GameDocument.Instance.PlayerManager.FindFuctionConfigById((EnumFunction)enumFunction);
        if (Config != null && Config.iseffect)
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus((EnumFunction)enumFunction) || !UnLockPlayAnimOver.Contains(enumFunction);
        }
        else
        {
            return GameDocument.Instance.PlayerManager.FunctionLockStatus((EnumFunction)enumFunction);
        }
    }

    public static string GetUnlockTip(EnumFunction enumFunction)
    {
        var tip = string.Empty;
        var Config = GameDocument.Instance.PlayerManager.FindFuctionConfigById(enumFunction);
        if (Config != null)
        {
            switch (Config.unlocktype)
            {
                case 1:
                    if (Config.unlockneed >= 999)
                    {
                        tip = string.Format(GameDocument.Instance.StrLib[1000006]);
                    }
                    else
                    {
                        tip = string.Format(GameDocument.Instance.StrLib[127], Config.unlockneed);
                    }
                    break;
                case 2:
                    var missonConfig = GameDocument.Instance.MissionManager.GetMissionByID(Config.unlockneed);
                    if (missonConfig != null)
                    {
                        tip = string.Format(GameDocument.Instance.StrLib[missonConfig.missiondesc], missonConfig.targetcount);
                    }
                    break;
                case 3:
                    var nodeConfig = GameDocument.Instance.MainLineManager.GetConfigByNodePointId(Config.unlockneed);
                    if (nodeConfig != null)
                    {
                        tip = string.Format(GameDocument.Instance.StrLib[69], GameDocument.Instance.StrLib[nodeConfig.showname]);
                    }
                    break;
            }
        }
        return tip;
    }


    public static object GetValue(this TheWarTipsParam param)
    {
        switch (param.ParamType)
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
    public static bool IsCostEnough(this RewardView costItem)
    {
        return ResUtil.EnoughRes((int)costItem.Type, costItem.Id, costItem.Num);
    }

    public static int InputLength(string info)
    {
        var match = LinkImageText.CommonImageRegex.Match(info);
        var infoCount = 0;
        if (match.Success)
        {
            string temp = info;
            while (match.Success)
            {
                temp = temp.Replace(match.Groups[0].Value, string.Empty);
                infoCount += 2;

                match = match.NextMatch();
            }
            infoCount += temp.Length;
        }
        else
        {
            infoCount = info.Length;
        }
        return infoCount;
    }

    /// <summary>
    /// 二的倍数
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <returns></returns>
    public static bool JudgeO2(int x, int y)
    {
        return JudgeO2(x) && JudgeO2(y);
    }
    public static bool JudgeO2(int a)
    {
        int count = 0;
        while (a > 0)
        {
            count += a & 0x01;
            a >>= 1;
        }
        if (count < 2)
        {
            return true;
        }
        return false;

    }

    public static bool IsGameObjectInCameraView(GameObject targetObj, Camera camera = null)
    {
        Transform camreatra = GameDocument.Instance.UIManager.UICamera.transform;
        Vector3 viewPos = GameDocument.Instance.UIManager.UICamera.WorldToViewportPoint(targetObj.transform.position);
        Vector3 dir = (targetObj.transform.position - camreatra.position).normalized;
        float dot = Vector3.Dot(camreatra.forward, dir);
        if (dot > 0 && viewPos.x > 0 && viewPos.x < 1 && viewPos.y > 0 && viewPos.y < 1)
            return true;

        return false;
    }
    public static string LvlString
    {
        get => GameDocument.Instance.StrLib[2038];
    }
    static Dictionary<object, string> lvsString = new Dictionary<object, string>();
    public static string GetLvlString(object lvl)
    {
        if (!lvsString.ContainsKey(lvl))
        {
            lvsString.Add(lvl, string.Format(LvlString, lvl));
        }
        return lvsString[lvl];
    }
    /// <summary>
    /// 去除颜色格式
    /// </summary>
    /// <param name="htmlStr"></param>
    /// <returns></returns>
    public static string Html2Text(string htmlStr)
    {
        if (string.IsNullOrEmpty(htmlStr))
        {
            return htmlStr;
        }
        //string regEx_style = "<style[^>]*?>[\\s\\S]*?<\\/style>"; //定义style的正则表达式 
        //string regEx_script = "<script[^>]*?>[\\s\\S]*?<\\/script>"; //定义script的正则表达式 
        string regEx_html = "<[^>]+>"; //定义HTML标签的正则表达式 
        //htmlStr = Regex.Replace(htmlStr, regEx_style, "");//删除css
        //htmlStr = Regex.Replace(htmlStr, regEx_script, "");//删除js
        string newHtmlStr = Regex.Replace(htmlStr, regEx_html, "");//删除html标记
        //htmlStr = Regex.Replace(htmlStr, "\\s*|\t|\r|\n", "");//去除tab、空格、空行
        //if (string.IsNullOrEmpty(newHtmlStr.Trim()))
        //{
        //    Debug.Log("IsNullOrEmpty  " + htmlStr);
        //}
        return newHtmlStr.Trim();
    }

    [Flags]
    public enum BroadcastType : long
    {
        EMS_Null = 0b0,             //无跑马灯
        EMS_MainScene = 0b1,       //主场景跑马灯(包含迷雾深林进入按钮界面)
        EMS_AllScene = 0b10,        //全场景跑马灯
        EMS_ForeignInvasion = 0b100, //外敌入侵跑马灯
        EMS_Battle = 0b1000,         //战斗
        EMS_MainLine = 0b10000,         //主线
        EMS_Charge = 0b100000,           //充值
        EMS_Pet = 0b1000000,             //宠物
        EMS_Rune = 0b10000000,          //符文
        EMS_ItemBag = 0b100000000,         //道具背包
        EMS_PrepareWar = 0b1000000000,     //备战界面
        EMS_Mine = 0b10000000000,          //矿区
        EMS_Shop = 0b100000000000,            //商城
        EMS_ResourceCopy = 0b1000000000000,    //遗迹副本
        EMS_EndlessSpire = 0b10000000000000,    //无尽尖塔
        EMS_DrawCard = 0b100000000000000,       //契约法阵
        EMS_AncientAltar = 0b1000000000000000,   //远古祭坛
        EMS_BreaveChallenge = 0b10000000000000000, //契约者试炼
        EMS_PetMission = 0b100000000000000000,      //宠物委托 
        EMS_Patrol = 0b1000000000000000000,         //巡逻队
        EMS_Mist = 0b10000000000000000000,           //迷雾深林
        EMS_PointCopy = 0b100000000000000000000,       //积分副本
        EMS_Arena = 0b1000000000000000000000,        //竞技场
        EMS_RuneTrueTreasure = 0b10000000000000000000000,        //符文密藏
        EMS_TheWar = 0b100000000000000000000000,        //远征
    }

    public enum BroadcastFlagType
    {
        None,
        Mist,
    }

    public static string ConvertLocalizationNameByType(string name, EnumGameLanguage type)
    {
        return name + GetLocalizationSuffix(type);
    }
    public static string ConvertLocalizationName(string name)
    {
        return ConvertLocalizationNameByType(name, GameDocument.Instance.GameLanguage);
    }
    /// <summary>
    /// 多语言后缀
    /// </summary>
    /// <param name="name"></param>
    /// <returns></returns>
    public static string GetLocalizationSuffix(GameClass.EnumGameLanguage type)
    {
        string localExt = string.Empty;
        switch (type)
        {
            case GameClass.EnumGameLanguage.English:
                localExt = englishExt; break;
            case GameClass.EnumGameLanguage.SChinese:
                localExt = schineseExt; break;
            case GameClass.EnumGameLanguage.TChinese:
                localExt = tchineseExt; break;
        }
        return localExt;
    }
    /// <summary>
    /// 百分比
    /// </summary>
    /// <param name="discount"></param>
    /// <returns></returns>
    public static string GetDiscountStr(int discount)
    {
        string localExt = string.Empty;
        switch (GameDocument.Instance.GameLanguage)
        {
            case GameClass.EnumGameLanguage.English:
                localExt = string.Format(GameDocument.Instance.StrLib[1342], 100 - discount); break;
            case GameClass.EnumGameLanguage.SChinese:
                localExt = string.Format(GameDocument.Instance.StrLib[1342], discount / 10f); break;// 1折
            case GameClass.EnumGameLanguage.TChinese:
                localExt = string.Format(GameDocument.Instance.StrLib[1342], discount / 10f); break;// 1折
        }
        return localExt;
    }



    public static string GetMainlineMissionMapTypeName(int mapType)
    {
        switch (mapType)
        {
            case 1: { return GameDocument.Instance.StrLib[900001]; }
            case 2: { return GameDocument.Instance.StrLib[900002]; }
            case 3: { return GameDocument.Instance.StrLib[900003]; }
            case 4: { return GameDocument.Instance.StrLib[900004]; }
            case 5: { return GameDocument.Instance.StrLib[900005]; }
            case 6: { return GameDocument.Instance.StrLib[900006]; }
            case 7: { return GameDocument.Instance.StrLib[900007]; }
            case 8: { return GameDocument.Instance.StrLib[900008]; }
            case 9: { return GameDocument.Instance.StrLib[900009]; }
            case 10: { return GameDocument.Instance.StrLib[900010]; }
        }
        return string.Empty;
    }

    public static string GetMainlineMissionMapTypeIcon(int mapType, bool isCheck = false)
    {
        if (isCheck)
        {
            switch (mapType)
            {
                case 1: { return UISpriteLoader.WordMap._sjdt_nandu1_2; }
                case 2: { return UISpriteLoader.WordMap._sjdt_nandu2_; }
                case 3: { return UISpriteLoader.WordMap._sjdt_nandu3_2; }
                case 4: { return UISpriteLoader.WordMap._sjdt_nandu4_2; }
                case 5: { return UISpriteLoader.WordMap._sjdt_nandu5_2; }
                case 6: { return UISpriteLoader.WordMap._sjdt_nandu6_2; }
                case 7: { return UISpriteLoader.WordMap._sjdt_nandu7_2; }
                case 8: { return UISpriteLoader.WordMap._sjdt_nandu8_2; }
                case 9: { return UISpriteLoader.WordMap._sjdt_nandu9_2; }
                case 10: { return UISpriteLoader.WordMap._sjdt_nandu10_2; }
            }
        }
        else
        {
            switch (mapType)
            {
                case 1: { return UISpriteLoader.WordMap._sjdt_nandu1_1; }
                case 2: { return UISpriteLoader.WordMap._sjdt_nandu2_1; }
                case 3: { return UISpriteLoader.WordMap._sjdt_nandu3_1; }
                case 4: { return UISpriteLoader.WordMap._sjdt_nandu4_1; }
                case 5: { return UISpriteLoader.WordMap._sjdt_nandu5_1; }
                case 6: { return UISpriteLoader.WordMap._sjdt_nandu6_1; }
                case 7: { return UISpriteLoader.WordMap._sjdt_nandu7_1; }
                case 8: { return UISpriteLoader.WordMap._sjdt_nandu8_1; }
                case 9: { return UISpriteLoader.WordMap._sjdt_nandu9_1; }
                case 10: { return UISpriteLoader.WordMap._sjdt_nandu10_1; }
            }
        }

        return string.Empty;
    }

    /// <summary>
    /// 根据宠物品质获取品质信息（底图图，是否是高阶）
    /// </summary>
    /// <param name="rarity"></param>
    /// <returns>(品质底框，是否是高品质)</returns>
    public static PetRarity GetRarityInfo(this int rarity)
    {
        bool isHigh = rarity.GetPetRarityCfg().ishigh;
        var index = rarity.ClampRarity();
        RarityColorEnum rarityColor = (RarityColorEnum)(index / 2 + 1);
        return new PetRarity() { Index = index, IsHightRarity = isHigh, Color = rarityColor };
    }
    public static List<T> DisorderList<T>(List<T> list)
    {
        List<T> result = new List<T>();
        System.Random random = new System.Random();
        foreach (var item in list)
        {
            result.Insert(random.Next(result.Count + 1), item);
        }
        return result;
    }
    public static bool IsShowFightNumberLog = false;
    /// <summary>
    /// 战力日志开关标记
    /// </summary>
    public static string FightNumberLogMark = "<color=#FFFC21>[战力Log]{0}</color>";
    public static string FightNumberColor = "<color=#FFFC21>{0}</color>";

    public static void FightNumberLogChange()
    {
        Log.Debug($"战力改变前状态：{IsShowFightNumberLog}");
        IsShowFightNumberLog = !IsShowFightNumberLog;
        Log.Debug($"战力改变后状态：{IsShowFightNumberLog }");
    }
    public static void ShowFightNumberLog(object log)
    {
        if (IsShowFightNumberLog)
        {
            Debug.Log(string.Format(FightNumberLogMark, log));
        }
    }
    public static void ShowAdddtionPropLog(List<List<int>> lists)
    {
        if (IsShowFightNumberLog)
        {
            ShowPropLog("属性加成", lists);
        }
    }
    public static void ShowPropLog(string title, List<List<int>> lists)
    {
        if (IsShowFightNumberLog)
        {
            System.Text.StringBuilder builder = new System.Text.StringBuilder();
            builder.AppendLine(string.Empty);
            foreach (var list in lists)
            {
                var cfg = PropertyUtil.GetPropertyConfig((int)list[0]);
                builder.AppendLine(GameDocument.Instance.StrLib[cfg.name] + ":" + (list[1] > 0 ? ("+" + list[1]) : list[1].ToString()));
            }
            Debug.Log(string.Format(FightNumberLogMark, title + ":" + builder.ToString()));
        }
    }
    public static void ShowAdddtionPropLog(Dictionary<int, int> lists)
    {
        if (IsShowFightNumberLog)
        {
            ShowPropLog("属性加成", lists);
        }
    }
    public static void ShowPropLog(string title, Dictionary<int, int> lists)
    {
        if (IsShowFightNumberLog)
        {
            if (lists == null)
                return;
            System.Text.StringBuilder builder = new System.Text.StringBuilder();
            builder.AppendLine(string.Empty);
            foreach (var list in lists)
            {
                var cfg = PropertyUtil.GetPropertyConfig((int)list.Key);
                builder.AppendLine(GameDocument.Instance.StrLib[cfg.name] + ":" + (list.Value > 0 ? ("+" + list.Value) : list.Value.ToString()));
            }
            Debug.Log(string.Format(FightNumberLogMark, title + ":" + builder.ToString()));
        }
    }
    /// <summary>
    /// 等待一个界面开启
    /// </summary>
    /// <typeparam name="ViewModel"></typeparam>
    /// <returns></returns>
    public static async ETModel.ETTask AwaitViewShow<ViewModel>() where ViewModel : UIViewModelBase, new()
    {
        await Awaiters.Until(() =>//等待显示
        {
            var uiview = GameDocument.Instance.UIManager.GetUIViewModel<ViewModel>();
            if (uiview == null)
            {
                return false;
            }
            else
            {
                return uiview.UIState == EnumViewState.Shown;
            }
        });
    }
    /// <summary>
    /// 等待一个界面关
    /// </summary>
    /// <typeparam name="ViewModel"></typeparam>
    /// <returns></returns>
    public static async ETModel.ETTask AwaitViewHide<ViewModel>() where ViewModel : UIViewModelBase, new()
    {
        await Awaiters.Until(() =>//等待关闭
        {
            var uiview = GameDocument.Instance.UIManager.GetUIViewModel<ViewModel>();
            if (uiview == null)
            {
                return false;
            }
            else
            {
                return uiview.UIState == EnumViewState.Hidden;
            }
        });
    }
    /// <summary>
    /// 先等待一个界面开再等待一个界面关
    /// </summary>
    /// <typeparam name="ViewModel"></typeparam>
    /// <returns></returns>
    public static async ETModel.ETTask AwaitUIShowAndHide<ViewModel>() where ViewModel : UIViewModelBase, new()
    {
        await AwaitViewShow<ViewModel>();
        await AwaitViewHide<ViewModel>();
    }

    public static string GetRankScoreDesprefix(this EnumRankingType rankDataType)
    {
        var conf = GameDocument.Instance.ExcelLoader.GetExcelData<RankConfig>()["rankid"][(int)rankDataType];
        return conf != null ? GameDocument.Instance.StrLib[conf.scoredes_prefix] : string.Empty;
    }

    public static string GetRankHeadText(this EnumRankingType rankingType)
    {
        var conf = GameDocument.Instance.ExcelLoader.GetExcelData<RankConfig>()["rankid"][(int)rankingType];
        return conf != null ? GameDocument.Instance.StrLib[conf.tableheadtext] : string.Empty;
    }

    public static int GetServerW(this GPPlatform.ServerList.ServerInfo serverInfo)
    {
        int recommend = 0;
        int.TryParse(serverInfo.recommend, out recommend);
        var news = (recommend & 1) == 0 ? 0 : 1;
        var recs = (recommend & 2) == 0 ? 0 : 4;
        var hots = (recommend & 4) == 0 ? 0 : 2;

        int state = 0;
        //客户端显示状态0停止、1繁忙、2拥挤、3良好、4正常、5测试、6维护、7提审
        switch (serverInfo.serverState)
        {
            case 0: state = 1; break;
            case 1: state = 5; break;
            case 2: state = 6; break;
            case 3: state = 8; break;
            case 4: state = 7; break;
            case 5: state = 3; break;
            case 6: state = 4; break;
            case 7: state = 2; break;
        }

        return (recs + hots + news) * 100000 + state * 10000 + serverInfo.sort;
    }
    public static int CalculateAge(string birthDay)
    {
        DateTime birthDate = DateTime.Parse(birthDay);
        DateTime nowDateTime = DateTime.Now;
        int age = nowDateTime.Year - birthDate.Year;
        //再考虑月、天的因素
        if (nowDateTime.Month < birthDate.Month || (nowDateTime.Month == birthDate.Month && nowDateTime.Day < birthDate.Day))
        {
            age--;
        }
        return age;
    }

    public static string toText(this TowardEnum toward)
    {
        switch (toward)
        {
            case TowardEnum.LEFT:
                return GameDocument.Instance.StrLib[8817];
            case TowardEnum.DOWN:
                return GameDocument.Instance.StrLib[8816];
            case TowardEnum.RIGHT:
                return GameDocument.Instance.StrLib[8818];
            case TowardEnum.UP:
                return GameDocument.Instance.StrLib[8815];
        }
        return string.Empty;
    }


    public static string toText(this CommonSuffixEnum toward)
    {
        switch (toward)
        {
            case CommonSuffixEnum.level:
                return GameDocument.Instance.StrLib[1850012];
            case CommonSuffixEnum.Number:
                return GameDocument.Instance.StrLib[1850013];
            case CommonSuffixEnum.Percentage:
                return "%";
            case CommonSuffixEnum.Rank:
                return GameDocument.Instance.StrLib[1850014];
            case CommonSuffixEnum.Point:
                return GameDocument.Instance.StrLib[1850015];
        }
        return string.Empty;
    }

    public static int GetServerListW(this GPPlatform.ServerList.ServerInfo serverInfo)
    {
        return serverInfo.sort;
    }

    public static object GetRankingDataExtInfo(RankingExInfo extInfo)
    {
        if (extInfo == null || extInfo.Detail == null)
        {
            return null;
        }
        switch (extInfo.ExInfoEnum)
        {
            case RankingExInfoEnum.ReieArena:
                return ArenaRankingExInfo.Parser.ParseFrom(extInfo.Detail);
        }

        return null;
    }
    public static long GetPlayerExtDataTxt(this C_BattlePlayerInfo playerInfo, PlayerExtDataEnum extType)
    {
        if (playerInfo == null || playerInfo.playerExtDataDict == null) return 0;

        playerInfo.playerExtDataDict.TryGetValue((int)extType, out long value);
        return value;
    }

    #region 农场扩展
    /// <summary>
    /// 获取矿icon
    /// </summary>
    public static string Farm_MineIcon(int mineQuality, int mineType)
    {
        if (mineType == 1 && mineQuality == 1)
        {
            return UISpriteLoader.MinecraftTipView._mine1_1;
        }
        else if (mineType == 1 && mineQuality == 2)
        {
            return UISpriteLoader.MinecraftTipView._mine1_2;
        }
        else if (mineType == 1 && mineQuality == 3)
        {
            return UISpriteLoader.MinecraftTipView._mine1_3;
        }
        else if (mineType == 2 && mineQuality == 1)
        {
            return UISpriteLoader.MinecraftTipView._mine2_1;
        }
        else if (mineType == 2 && mineQuality == 2)
        {
            return UISpriteLoader.MinecraftTipView._mine2_2;
        }
        else if (mineType == 2 && mineQuality == 3)
        {
            return UISpriteLoader.MinecraftTipView._mine2_3;
        }
        else if (mineType == 3 && mineQuality == 1)
        {
            return UISpriteLoader.MinecraftTipView._mine3_1;
        }
        else if (mineType == 3 && mineQuality == 2)
        {
            return UISpriteLoader.MinecraftTipView._mine3_2;
        }
        else if (mineType == 3 && mineQuality == 3)
        {
            return UISpriteLoader.MinecraftTipView._mine3_3;
        }
        else if (mineType == 4 && mineQuality == 1)
        {
            //类型4应该会新加，后边再重新处理
            return UISpriteLoader.MinecraftTipView._mine3_1;
        }
        else if (mineType == 4 && mineQuality == 2)
        {
            return UISpriteLoader.MinecraftTipView._mine3_2;
        }
        else if (mineType == 4 && mineQuality == 3)
        {
            return UISpriteLoader.MinecraftTipView._mine3_3;
        }
        else
            return UISpriteLoader.MinecraftTipView._mine1_1;
    }

    /// <summary>
    /// 获取矿Name
    /// </summary>
    public static string Farm_MineName(int mineQuality, int mineType, int idx, bool useColor = false)
    {
        var strLib = GameDocument.Instance.StrLib;
        string str_Type;
        switch (mineType)
        {
            case 1:
                str_Type = strLib[2101];
                break;
            case 2:
                str_Type = strLib[2102];
                break;
            case 3:
                str_Type = strLib[2103];
                break;
            case 4:
                str_Type = "新加类型";
                break;
            default:
                str_Type = "????";
                break;
        }
        string str_Quality;
        string color = "";
        switch (mineQuality)
        {
            case 1:
                str_Quality = strLib[2118];
                color = COLOR_Green;
                break;
            case 2:
                str_Quality = strLib[2119];
                color = COLOR_Purple;
                break;
            case 3:
                str_Quality = strLib[2120];
                color = COLOR_Red;
                break;
            default:
                str_Quality = "????";
                break;
        }
        string name = string.Format(strLib[2104], str_Quality, str_Type, idx);
        if (useColor && !string.IsNullOrEmpty(color))
        {
            return name.SetColorByForamt(color);
        }
        else
        {
            return name;
        }
    }

    /// <summary>
    /// 获取矿品质框
    /// </summary>
    public static string Farm_QualityBorder(int quality)
    {
        switch (quality)
        {
            case 1:
                return UISpriteLoader.Item._common_di_kapai_lv;
            case 2:
                return UISpriteLoader.Item._common_di_kapai_zi;
            case 3:
                return UISpriteLoader.Item._common_di_kapai_hong;
            default:
                return "????";
        }
    }

    public static string Farm_MineEffect(int quality, int mineType)
    {
        if (mineType == 1 && quality == 1)
        {
            return null;
        }
        else if (mineType == 1 && quality == 2)
        {
            return UIEffectloader.ui_mine1_2;
        }
        else if (mineType == 1 && quality == 3)
        {
            return UIEffectloader.ui_mine1_3;
        }
        else if (mineType == 2 && quality == 1)
        {
            return null;
        }
        else if (mineType == 2 && quality == 2)
        {
            return UIEffectloader.ui_mine2_2;
        }
        else if (mineType == 2 && quality == 3)
        {
            return UIEffectloader.ui_mine2_3;
        }
        else if (mineType == 3 && quality == 1)
        {
            return null;
        }
        else if (mineType == 3 && quality == 2)
        {
            return UIEffectloader.ui_mine3_2;
        }
        else if (mineType == 3 && quality == 2)
        {
            return UIEffectloader.ui_mine3_3;
        }

        return default;
    }
    #endregion


    public static string GetBuffDesc(this BuffDisplayCfg cfg)
    {
        if (cfg == null)
        {
            Debug.LogError("cfg is null");
            return string.Empty;
        }
        return GameDocument.Instance.StrLib[cfg.desc];
    }

    /// <summary>
    /// 数字转中文汉字（只支持到99）
    /// </summary>
    public static string ToIntLanguage(this int num)
    {
        if (num >= 100 || num <= 0)
        {
            Debug.LogError("暂不支持100及以上数字和0及以下数字");
            return "";
        }
        string str = "";
        int n0 = num % 10;
        int n1 = Mathf.FloorToInt(num / 10);
        if (n1 == 0)
        {
            str = GameDocument.Instance.StrLib[1870000 + n0];
        }
        else if (n1 == 1)
        {
            str = GameDocument.Instance.StrLib[1870010] + (n0 == 0 ? "" : GameDocument.Instance.StrLib[1870000 + n0]);
        }
        else
        {
            str = GameDocument.Instance.StrLib[1870000 + n1] + GameDocument.Instance.StrLib[1870010] + (n0 == 0 ? "" : GameDocument.Instance.StrLib[1870000 + n0]);
        }
        return str;
    }

    public static string ToPercentStr(this float f, int DecimalPlaces = 2)
    {
        return string.Format("{0:P" + DecimalPlaces + "}", f);
    }
    /// <summary>
    /// 获得连胜字符串
    /// </summary>
    /// <returns></returns>
    public static string GetWinningStreakString(this int winNumber)
    {
        return winNumber + GameDocument.Instance.StrLib[7710];
    }
    public static void RayCastAll(PointerEventData pointerEventData,ref List<RaycastResult> raycastResults)
    {
        if (UnityEngine.EventSystems.EventSystem.current == null)
            return;
        if (pointerEventData == null)
        {
            pointerEventData = new PointerEventData(UnityEngine.EventSystems.EventSystem.current);
        }
        if (raycastResults == null)
        {
            raycastResults = new List<RaycastResult>();
        }
        pointerEventData.position = Input.mousePosition;
        pointerEventData.pressPosition = Input.mousePosition;
        UnityEngine.EventSystems.EventSystem.current.RaycastAll(pointerEventData, raycastResults);
    }
}

public struct PetRarity
{
    /// <summary>
    /// 索引
    /// </summary>
    public int Index;
    /// <summary>
    /// 是否是高阶品质
    /// </summary>
    public bool IsHightRarity;
    /// <summary>
    /// 配置文件
    /// </summary>
    public RarityConfig Cfg => Index.GetPetRarityCfg();
    public RarityColorEnum Color;
}
