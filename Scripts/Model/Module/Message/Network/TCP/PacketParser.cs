using System;
using System.IO;
using System.Net;

namespace ETModel
{
	public enum ParserState
	{
		PacketSize,
		PacketBody
	}

    public enum PacketSizeLength
    {
        PacketSizeLength2 = 2,
        PacketSizeLength4 = 4,
    }

    public enum PacketSizeType
    {
        IncludeSelf,    //包体长度包含包体长度字节本身
        NotIncludeSelf, //包体长度不包含包体长度字节本身
    }
	
    /// <summary>
    /// 协议 = 协议长度（4）+协议id（2）+协议序列号索引（4） + 协议body（n）
    /// 协议长度不包含自身字节
    /// </summary>
	public static class Packet
	{
		public const int PacketSizeLength2 = 2;
		public const int PacketSizeLength4 = 4;

        public const int OpcodeIndex = 0;//消息id索引
        public const int RpcIndex = 2;//消息序列号索引
        public const int MessageIndex = 6;//消息内容索引

        public const int MinPacketSize = 6;//包的最小长度： 消息id长度+序列号长度
	}

	public class PacketParser
	{
		private readonly CircularBuffer buffer;
		private int packetSize;
		private ParserState state;
		public MemoryStream memoryStream;
		private bool isOK;
		private readonly int packetSizeLength;

		public PacketParser(int packetSizeLength, CircularBuffer buffer, MemoryStream memoryStream)
		{
			this.packetSizeLength = packetSizeLength;
			this.buffer = buffer;
			this.memoryStream = memoryStream;
        }

		public bool Parse()
		{
			if (this.isOK)
			{
				return true;
			}

			bool finish = false;
			while (!finish)
			{
				switch (this.state)
				{
					case ParserState.PacketSize:
						if (this.buffer.Length < this.packetSizeLength)
						{
							finish = true;
						}
						else
						{
							this.buffer.Read(this.memoryStream.GetBuffer(), 0, this.packetSizeLength);
							
							switch (this.packetSizeLength)
							{
								case Packet.PacketSizeLength4:
                                    this.packetSize = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(this.memoryStream.GetBuffer(), 0));
									if (this.packetSize > int.MaxValue || this.packetSize < Packet.MinPacketSize)
									{
										throw new Exception($"recv packet size error: {this.packetSize}");
									}
									break;
								case Packet.PacketSizeLength2:
									this.packetSize = IPAddress.NetworkToHostOrder(BitConverter.ToUInt16(this.memoryStream.GetBuffer(), 0));
									if (this.packetSize > ushort.MaxValue || this.packetSize < Packet.MinPacketSize)
									{
										throw new Exception($"recv packet size error: {this.packetSize}");
									}
									break;
								default:
									throw new Exception("packet size byte count must be 2 or 4!");
							}
							this.state = ParserState.PacketBody;
						}
						break;
					case ParserState.PacketBody:
						if (this.buffer.Length < this.packetSize)
						{
							finish = true;
						}
						else
						{
							this.memoryStream.Seek(0, SeekOrigin.Begin);
							this.memoryStream.SetLength(this.packetSize);
							byte[] bytes = this.memoryStream.GetBuffer();
							this.buffer.Read(bytes, 0, this.packetSize);
							this.isOK = true;
							this.state = ParserState.PacketSize;
							finish = true;
						}
						break;
				}
			}
			return this.isOK;
		}

		public MemoryStream GetPacket()
		{
			this.isOK = false;
			return this.memoryStream;
		}
	}
}