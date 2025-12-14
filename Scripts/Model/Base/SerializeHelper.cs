

// not threadsafe
public static class SerializeHelper
{
    static byte[] buf = new byte[8];

    static public void WriteInt8(System.IO.Stream sm, byte v)
    {
        buf[0] = v;
        sm.Write(buf, 0, 1);
    }

    static public void WriteInt16(System.IO.Stream sm, short v)
    {
        buf[0] = (byte)(v >> 8);
        buf[1] = (byte)v;
        sm.Write(buf, 0, 2);
    }

    static public void WriteInt32(System.IO.Stream sm, int v)
    {
        buf[0] = (byte)(v >> 24);
        buf[1] = (byte)(v >> 16);
        buf[2] = (byte)(v >> 8);
        buf[3] = (byte)v;
        sm.Write(buf, 0, 4);
    }

    static public void WriteInt64(System.IO.Stream sm, long v)
    {
        buf[0] = (byte)(v >> 56);
        buf[1] = (byte)(v >> 48);
        buf[2] = (byte)(v >> 40);
        buf[3] = (byte)(v >> 32);
        buf[4] = (byte)(v >> 24);
        buf[5] = (byte)(v >> 16);
        buf[6] = (byte)(v >> 8);
        buf[7] = (byte)v;
        sm.Write(buf, 0, 8);
    }

    static public unsafe void WriteFloat(System.IO.Stream sm, float t)
    {
        var v = *(int*)(&t);
        buf[0] = (byte)(v >> 24);
        buf[1] = (byte)(v >> 16);
        buf[2] = (byte)(v >> 8);
        buf[3] = (byte)v;
        sm.Write(buf, 0, 4);
    }

    static public byte ReadInt8(System.IO.Stream sm)
    {
        if (sm.Position == sm.Length)
            return 0;
        sm.Read(buf, 0, 1);
        var v = buf[0];
        return v;
    }

    static public short ReadInt16(System.IO.Stream sm)
    {
        if (sm.Position == sm.Length)
            return (short)0;
        sm.Read(buf, 0, 2);
        var v = (((int)buf[0]) << 8) | ((int)buf[1]);
        return (short)v;
    }

    static public short ReadInt16(byte[] byteBuff, int offset)
    {
        if (byteBuff.Length <= offset)
            return (short)0;
        var v = (((int)byteBuff[offset]) << 8) | ((int)byteBuff[offset + 1]);
        return (short)v;
    }

    static public ushort ReadUInt16(System.IO.Stream sm)
    {
        if (sm.Position == sm.Length)
            return (ushort)0;
        sm.Read(buf, 0, 2);
        var v = (((int)buf[0]) << 8) | ((int)buf[1]);
        return (ushort)v;
    }

    static public ushort ReadUInt16(byte[] byteBuff, int offset)
    {
        if (byteBuff.Length <= offset)
            return (ushort)0;
        var v = (((int)byteBuff[offset]) << 8) | ((int)byteBuff[offset + 1]);
        return (ushort)v;
    }

    static public int ReadInt32(System.IO.Stream sm)
    {
        if (sm.Position == sm.Length)
            return (int)0;
        sm.Read(buf, 0, 4);
        var v = (((int)buf[0]) << 24) | (((int)buf[1]) << 16) | (((int)buf[2]) << 8) | ((int)buf[3]);
        return v;
    }

    static public unsafe long ReadInt64(System.IO.Stream sm)
    {
        if (sm.Position == sm.Length)
            return (System.Int64)0;
        sm.Read(buf, 0, 8);
        ulong v = (((ulong)buf[0]) << 56) | (((ulong)buf[1]) << 48) | (((ulong)buf[2]) << 40) | (((ulong)buf[3]) << 32)
        | (((ulong)buf[4]) << 24) | (((ulong)buf[5]) << 16) | (((ulong)buf[6]) << 8) | ((ulong)buf[7]);
        return *((long*)&v);
    }

    static public unsafe float ReadFloat(System.IO.Stream sm)
    {
        if (sm.Position == sm.Length)
            return (float)0;
        sm.Read(buf, 0, 4);
        var v = (((int)buf[0]) << 24) | (((int)buf[1]) << 16) | (((int)buf[2]) << 8) | ((int)buf[3]);
        return *(float*)(&v);
    }
}
