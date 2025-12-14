using UnityEngine;
using System.Collections;

public static class NumberUtils
{
    /// <summary>
    /// 超出限制值就加K表示
    /// </summary>
    /// <param name="number"></param>
    /// <param name="limitKNumber"></param>
    /// <returns></returns>
    public static string ToKMString(this int number, int limitKNumber = 10000, int limitMNumber = 10000000)
    {
        var absolute = Abs(number);
        if (absolute >= limitMNumber)
        {
            return ((int)(number / 1000000)).ToString() + "M";
        }
        else if (absolute >= limitKNumber)
        {
            return ((int)(number / 1000)).ToString() + "K";
        }
        else
        {
            return number.ToString();
        }
    }

    public static string ToKMString(this long number, long limitKNumber = 10000, long limitMNumber = 10000000)
    {
        var absolute = Abs(number);
        if (absolute >= limitMNumber)
        {
            return ((int)(number / 1000000)).ToString() + "M";
        }
        else if (absolute >= limitKNumber)
        {
            return ((int)(number / 1000)).ToString() + "K";
        }
        else
        {
            return number.ToString();
        }
    }
    public static string ToKMString(this double number, int limitNumber = 10000, int limitMNumber = 10000000)
    {
        var absolute = Abs(number);
        if (absolute >= limitMNumber)
        {
            return ((int)(number / 1000000)).ToString() + "M";
        }
        else if (absolute >= limitNumber)
        {
            return ((int)(number / 1000)).ToString() + "K";
        }
        else
        {
            return ((int)number).ToString();
        }
    }
    public static string ToKMString(this float number, int limitNumber = 10000, int limitMNumber = 10000000)
    {
        var absolute = Abs(number);
        if (absolute >= limitMNumber)
        {
            return ((int)(number / 1000000)).ToString() + "M";
        }
        else if (absolute >= limitNumber)
        {
            return ((int)(number / 1000)).ToString() + "K";
        }
        else
        {
            return ((int)number).ToString();
        }
    }
    /// <summary>
    /// 绝对值
    /// </summary>
    /// <param name="number"></param>
    /// <returns></returns>
    static double Abs(double number)
    {
        return number < 0 ? -number : number;
    }
    static float Abs(float number)
    {
        return number < 0 ? -number : number;
    }
    static int Abs(int number)
    {
        return number < 0 ? -number : number;
    }
    static long Abs(long number)
    {
        return number < 0 ? -number : number;
    }
}
