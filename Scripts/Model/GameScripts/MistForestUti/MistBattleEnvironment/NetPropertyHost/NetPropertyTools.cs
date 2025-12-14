using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public static class NetPropertyTools
{
    public static Vector2 ToVector2(this ProtoVector pos)
    {
        return new Vector2(NetInt2Flaot(pos.X), NetInt2Flaot(pos.Y));
    }

    public static ProtoVector ToProtoVector(this Vector2 pos)
    {
        return new ProtoVector { X = Float2NetInt(pos.x), Y = Float2NetInt(pos.y) };
    }

    public static ProtoVector ToProtoVector(this Vector3 pos)
    {
        return new ProtoVector { X = Float2NetInt(pos.x), Y = Float2NetInt(pos.y) };
    }

    public static int Float2NetInt(this float target)
    {
        return (int)(target * 1000);
    }

    public static long Float2NetLong(this float target)
    {
        return (long)(target * 1000);
    }

    public static float NetInt2Flaot(this int netInt)
    {
        return netInt * 0.001f;
    }

    public static float NetLong2Float(this long netLong)
    {
        return netLong * 0.001f;
    }

    public static long MergeInt(int high, int low)
    {
        return ((long)high << 32) + low;
    }

    public static int[] GetHighLow(long value)
    {
        int high = (int)(value >> 32);
        int low = (int)(value & 0x00000000ffffffffL);
        return new int[2] { high, low };
    }
}
