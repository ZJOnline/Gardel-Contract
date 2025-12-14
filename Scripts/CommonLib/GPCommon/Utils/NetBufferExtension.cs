using System;
using System.Net;

namespace GPCommon
{
    public static class NetBufferExtension
    {
        public static void WriteInt16(this byte[] buffer, ref int offset, short value)
        {
            byte[] tmp = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(value));
            Array.Copy(tmp, 0, buffer, offset, 2);
            offset += 2;
        }

        public static void WriteByte(this byte[] buffer, ref int offset, byte value)
        {
            buffer[offset] = value;
            offset += 1;
        }

        public static void WriteInt32(this byte[] buffer, ref int offset, int value)
        {
            byte[] tmp = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(value));
            Array.Copy(tmp, 0, buffer, offset, 4);
            offset += 4;
        }

        public static void WriteBytes(this byte[] buffer, ref int offset, byte[] data, int length)
        {
            Array.Copy(data, 0, buffer, offset, length);
            offset += length;
        }

        public static byte ReadByte(this byte[] buffer, ref int offset)
        {
            byte result = buffer[offset];
            offset++;
            return result;
        }

        public static byte[] ReadBytes(this byte[] buffer, ref int offset, int length)
        {
            byte[] array = new byte[length];
            Array.Copy(buffer, offset, array, 0, length);
            offset += length;
            return array;
        }

        public static short ReadInt16(this byte[] buffer, ref int offset)
        {
            short result = buffer.ReadInt16(offset);
            offset += 2;
            return result;
        }

        public static short ReadInt16(this byte[] buffer, int offset = 0)
        {
            short result = IPAddress.HostToNetworkOrder(BitConverter.ToInt16(buffer, offset));
            return result;
        }

        public static int ReadInt32(this byte[] buffer, ref int offset)
        {
            int result = IPAddress.HostToNetworkOrder(BitConverter.ToInt32(buffer, offset));
            offset += 4;
            return result;
        }

        public static int ReadInt32(this byte[] buffer, int offset = 0)
        {
            int result = IPAddress.HostToNetworkOrder(BitConverter.ToInt32(buffer, offset));
            return result;
        }

        public static string ReadString(this byte[] buffer, ref int offset, int length)
        {
            string result = BitConverter.ToString(buffer, offset, length);
            offset += length;
            return result;
        }
    }
}