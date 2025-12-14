using System;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GPCommon;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;
namespace ETHotfix
{
    /// <summary>
    /// 按照用途来分的颜色
    /// </summary>
    public enum ByUseColor
    {
        Normal,
        /// <summary>
        /// 资源不足
        /// </summary>
        Insufficient,
        /// <summary>
        /// 资源充足
        /// </summary>
        Sufficient
    }
    /// <summary>
    /// 带颜色的字符串工具类
    /// </summary>
    public static class ColorStringUtil
    {
        #region foramt
        public const string numberFormat1 = "{0}/{1}";
        public const string numberFormat2 = "({0}/{1})";
        public const string ColorFormat = "<color={0}>{1}</color>";
        public const string ColorSizeFormat = "<color={0}><size={1}>{2}</size></color>";
        public const string SizeFormat = "<size={0}>{1}</size>";
        public const string RgbFormat = "#{0}{1}{2}";
        public const string Kuohao = "({0})";
        public const string DouHaoFormat = "{0}，{1}";
        public const string FenHaoFormat = "{0}：{1}";       
        public const string LvlRangeForamt = "{0} - {1}";
        #endregion

        #region color
        public const string grayFromat = "#8F8F8D";
        public const string redFromat = "#FF2000";
        public const string greenFromat = "#1FFE2F";
        public const string blueForamt = "#10e0ff";
        public const string whiteForamt = "#ffffff";
        public const string yellowForamt = "#ffc17f";

        public const string COLOR_Green = "#07e311ff";
        public const string COLOR_Blue = "#4fe4ffff";
        public const string COLOR_Purple = "#f54eff";
        public const string COLOR_Yellow = "#ff9220ff";
        public const string COLOR_Red = "#fd211cff";
        public const string COLOR_White = "#ffffffff";
        #endregion

        #region 训练营品质颜色

        public const string TRAINING_BLUE = "#c2e3ff";
        public const string TRAINING_PURPLE = "#ffcef8";
        public const string TRAINING_YELLOW = "#ffe9a1";

        #endregion

        #region symbol
        public const string DouHao = ",";
        public const string JiaHao = "+";
        public const string BaiFenHao = "%";
        public const string DunHao = "、";
        public const string Space = " ";
        #endregion
        #region number
        public const string Zero = "0";
        public const string FFstr = "ff";
        #endregion

        /// <summary>
        /// 根据当前数字是否大于目标数字显示颜色，显示为（（不足颜色或者满足颜色）1/2），大于等于显示满足，小于显示不满足
        /// </summary>
        /// <param name="target">目标数字</param>
        /// <param name="current">当前数字</param>
        /// <returns></returns>
        public static string TargetColorByConCom(this int target, int current)
        {
            return string.Format(numberFormat1, current.ColorByCon(current >= target), target.ToKMString());
        }

        public static string MaxColorByConCom(this int max, int current)
        {
            return string.Format(numberFormat1, current < max ? current.ColoredByUse(ByUseColor.Sufficient) : current.ColoredByUse(ByUseColor.Insufficient), max.ToKMString());
        }

        /// <summary>
        /// 1/3 (1小于0 变成红色)
        /// </summary>
        /// <param name="target"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        public static string TargetColorByConComMax(this int target, int max)
        {
            return string.Format(numberFormat1, target.ColorByCon(target > 0), max.ToKMString());
        }

        /// <summary>
        /// 根据当前数字是否大于目标数字显示颜色，显示为（（不足颜色或者满足颜色）1/2），大于等于显示满足，小于显示不满足
        /// </summary>
        /// <param name="target">目标数字（小数）</param>
        /// <param name="current">当前数字(大数)</param>
        /// <returns></returns>
        public static string TargetColorByConCom(this int target, long current)
        {
            return string.Format(numberFormat1, current.ColorByCon(current >= target), target.ToKMString());
        }
        /// <summary>
        /// 根据当前数字是否大于目标数字显示颜色，显示为（（不足颜色或者满足颜色）1/2），大于等于显示满足，小于显示不满足
        /// </summary>
        /// <param name="target">目标数字</param>
        /// <param name="current">当前数字</param>
        /// <returns></returns>
        public static string TargetColorByConCom(this long target, long current)
        {
            return string.Format(numberFormat1, current.ColorByCon(current >= target), target.ToKMString());
        }
        /// <summary>
        /// 根据当前数字是否大于目标数字显示颜色，显示为（(不足或者正常（白色）)1/2）
        /// </summary>
        /// <param name="target">目标数字</param>
        /// <param name="current">当前数字</param>
        /// <returns></returns>
        public static string TargetColorByCon(this long target, long current)
        {
            return string.Format(numberFormat1, current.ColorBySelfCon(target), target.ToKMString());
        }
        /// <summary>
        /// 根据当前数字是否大于目标数字显示颜色，显示为（(不足或者正常（白色）)1/2）
        /// </summary>
        /// <param name="target">目标数字</param>
        /// <param name="current">当前数字</param>
        /// <returns></returns>
        public static string TargetColorByCon(this int target, int current)
        {
            return string.Format(numberFormat1, current.ColorBySelfCon(target), target.ToKMString());
        }
        /// <summary>
        /// 根据当前数字是否大于目标数字显示颜色，只显示自己
        /// </summary>
        /// <param name="target">目标数字</param>
        /// <param name="current">当前数字</param>
        /// <returns></returns>
        public static string TargetColorBySelfCon(this int target, int current)
        {
            return target.ColorByCon(current >= target);
        }

        public static string TargetColorBySelfCon(this int target, long current)
        {
            return target.ColorByCon(current >= target);
        }

        public static string TargetColorBySelfCon(this long target, long current)
        {
            return target.ColorByCon(current >= target);
        }

        /// <summary>
        /// 根据当前数字是否大于目标数字显示颜色,只显示自己
        /// </summary>
        /// <param name="current"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public static string ColorBySelfCon(this int current, int target)
        {
            return current.ColorByLack(current < target);
        }
        /// <summary>
        /// 根据当前数字是否大于目标数字显示颜色,只显示自己
        /// </summary>
        /// <param name="current"></param>
        /// <param name="target"></param>
        /// <returns></returns>
        public static string ColorBySelfCon(this long current, long target)
        {
            return current.ColorByLack(current < target);
        }

        /// <summary>
        /// 显示该资源是否缺少，只显示缺少和正常情况
        /// </summary>
        /// <param name="number">显示目标数字</param>
        /// <param name="lack">资源是否缺乏</param>
        /// <returns></returns>
        public static string ColorByLack(this int number, bool lack)
        {
            if (!lack)
            {
                return number.ColoredByUse(ByUseColor.Normal);
            }
            return number.ColoredByUse(ByUseColor.Insufficient);
        }
        /// <summary>
        /// 显示该资源是否缺少，只显示缺少和正常情况
        /// </summary>
        /// <param name="number">显示目标数字</param>
        /// <param name="lack">资源是否缺乏</param>
        /// <returns></returns>
        public static string ColorByLack(this long number, bool lack)
        {
            if (!lack)
            {
                return number.ColoredByUse(ByUseColor.Normal);
            }
            return number.ColoredByUse(ByUseColor.Insufficient);
        }
        public static string ColorByLack(this string number, bool lack)
        {
            if (!lack)
            {
                return number.ColoredByUse(ByUseColor.Normal);
            }
            return number.ColoredByUse(ByUseColor.Insufficient);
        }
        /// <summary>
        /// 根据条件目标数字颜色,只显示缺少和充足状态
        /// </summary>
        /// <param name="number">显示目标数字</param>
        /// <param name="condition">条件是否满足</param>
        /// <returns></returns>
        public static string ColorByCon(this int number, bool condition)
        {
            if (condition)
            {
                return number.ColoredByUse(ByUseColor.Sufficient);
            }
            return number.ColoredByUse(ByUseColor.Insufficient);
        }
        public static string ColorByCon(this long number, bool condition)
        {
            if (condition)
            {
                return number.ColoredByUse(ByUseColor.Sufficient);
            }
            return number.ColoredByUse(ByUseColor.Insufficient);
        }
        /// <summary>
        /// 根据用途显示颜色
        /// </summary>
        /// <param name="content"></param>
        /// <param name="color"></param>
        /// <returns></returns>
        public static string ColoredByUse(this string content, ByUseColor color)
        {
            string colorFormat = whiteForamt;
            switch (color)
            {
                case ByUseColor.Insufficient:
                    colorFormat = redFromat;
                    break;
                case ByUseColor.Sufficient:
                    {
                        colorFormat = greenFromat;
                    }
                    break;
            }
            return string.Format(ColorFormat, colorFormat, content);
        }
        /// <summary>
        /// 根据配置数组获得是否足够的颜色字体（足够绿色，不足红色）
        /// </summary>
        /// <param name="resList"></param>
        /// <returns></returns>
        public static string ColorBySelfCon(this List<int> resList)
        {
            long currentNumber = ResUtil.GetCurResNumber(resList[0], resList[1]);
            return resList[2].TargetColorBySelfCon(currentNumber);
        }
        /// <summary>
        /// 根据配置数组获得是否足够的颜色字体（足够绿色，不足红色）
        /// </summary>
        /// <param name="resList"></param>
        /// <param name="addition">加成</param>
        /// <returns></returns>
        public static string ColorBySelfCon(this List<long> resList, long addition = 0)
        {
            long currentNumber = ResUtil.GetCurResNumber((int)resList[0], (int)resList[1]);
            return resList[2].TargetColorBySelfCon(currentNumber + addition);
        }
        public static string ColoredByUse(this int content, ByUseColor color)
        {
            return content.ToKMString().ColoredByUse(color);
        }
        public static string ColoredByUse(this long content, ByUseColor color)
        {
            return content.ToKMString().ColoredByUse(color);
        }
        public static string ColoredByUse(this float content, ByUseColor color)
        {
            return content.ToKMString().ColoredByUse(color);
        }
        public static string ColoredByUse(this double content, ByUseColor color)
        {
            return content.ToKMString().ColoredByUse(color);
        }
        public static string ToGray(this string content)
        {
            return content.SetColorByForamt(grayFromat); ;
        }
        public static string SetColor(this string content, Color color)
        {
            return content.SetColorByForamt(color.ToForamt());
        }
        public static string SetColorByForamt(this string content, string foramt)
        {
            return string.Format(ColorFormat, foramt, content);
        }
        public static string SetColorAndSize(this string content, Color color, int size)
        {
            return string.Format(ColorSizeFormat, color.ToForamt(), size, content);
        }
        public static string SetColorAndSize(this string content, string foramt, int size)
        {
            return string.Format(ColorSizeFormat, foramt, size, content);
        }
        public static string SetFontSize(this string content, int size)
        {
            return string.Format(SizeFormat, size, content);
        }
        /// <summary>
        /// color转成Format
        /// </summary>
        /// <param name="color"></param>
        /// <returns></returns>
        public static string ToForamt(this Color color)
        {
            int r = (int)(color.r * 255);
            int g = (int)(color.g * 255);
            int b = (int)(color.b * 255);
            string rStr = Convert.ToString(r, 16);
            string gStr = Convert.ToString(g, 16);
            string bStr = Convert.ToString(b, 16);
            rStr = rStr.Length > 1 ? rStr : Zero + rStr;
            gStr = gStr.Length > 1 ? gStr : Zero + gStr;
            bStr = bStr.Length > 1 ? bStr : Zero + bStr;
            return string.Format(RgbFormat, rStr, gStr, bStr);
        }
        /// <summary>
        /// format(#ffffff)转color
        /// </summary>
        /// <param name="format"></param>
        /// <returns></returns>
        public static Color ToColor(this string format)
        {
            string strColor = format;
            string alphaColor = FFstr;
            if (format.Length != 7 && format.Length != 9)
            {
                Debug.Log(format + "===>>is error");
                return Color.white;
            }
            else if (format.Length == 9)
            {
                strColor = format.Substring(0, 7);
                alphaColor = format.Substring(7, 2);
            }
            float alpha = Convert.ToInt32(alphaColor, 16) / 255f;
            List<float> values = new List<float>();
            for (int i = 1; i < strColor.Length; i += 2)
            {
                if (i + 2 <= strColor.Length)
                {
                    string str = strColor.Substring(i, 2);
                    values.Add(Convert.ToInt32(str, 16) / 255f);
                }
            }
            return new Color(values[0], values[1], values[2], alpha);
        }
    }
}