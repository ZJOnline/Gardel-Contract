using Microsoft.IO;
using System;
using System.IO;
using System.Net;
using System.Net.Sockets;

namespace IMModel
{
    public class IMTcp
    {
        private Socket socket;
        private SocketAsyncEventArgs innArgs = new SocketAsyncEventArgs();
        private SocketAsyncEventArgs outArgs = new SocketAsyncEventArgs();

        private readonly CircularBuffer recvBuffer = new CircularBuffer();
        private readonly CircularBuffer sendBuffer = new CircularBuffer();

        private RecyclableMemoryStreamManager MemoryStreamManager = new RecyclableMemoryStreamManager();
        private readonly MemoryStream memoryStream;
        private readonly MemoryStream memorySendStream;

        private bool isBeginSend;
        private bool isSending;

        private bool isRecving;

        public bool isConnected { get; set; }

        private readonly PacketParser parser;

        private int packetSize = Packet.PacketSizeLength4;
        private readonly byte[] packetSizeCache;
        public IPEndPoint RemoteAddress { get; protected set; }
        public Action<bool> ConnectCallback;

        public IMTcp(IPEndPoint ipEndPoint)
        {
            this.packetSizeCache = new byte[packetSize];
            this.memoryStream = MemoryStreamManager.GetStream("message", ushort.MaxValue);
            this.memorySendStream = MemoryStreamManager.GetStream("sendmessage", ushort.MaxValue);

            this.socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            this.socket.NoDelay = true;
            this.parser = new PacketParser(packetSize, this.recvBuffer, this.memoryStream);
            this.innArgs.Completed += this.OnComplete;
            this.outArgs.Completed += this.OnComplete;

            this.RemoteAddress = ipEndPoint;

            this.isConnected = false;
            this.isSending = false;

            
        }

        //关闭连接
        public void CloseConnection()
        {
            this.isBeginSend = false;
            this.isConnected = false;
            this.isSending = false;
            this.isRecving = false;

            if (this.socket != null )
            {
                this.socket.Shutdown(SocketShutdown.Both);
                this.socket.Close();
                this.socket = null;
            }
        }
        //重连
        public void Reconnection()
        {
            this.isBeginSend = false;
            this.isConnected = false;
            this.isSending = false;
            this.isRecving = false;

            if (this.socket != null)
            {
                try
                {
                    this.socket.Shutdown(SocketShutdown.Both);
                }
                finally
                {
                    this.socket.Close();
                    this.socket = null;
                }
            }
            this.socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            this.socket.NoDelay = true;

            this.Start();
        }
        public void Dispose()
        {
            this.memoryStream?.Dispose();
            this.memorySendStream?.Dispose();
            this.MemoryStreamManager = null;
            this.ConnectCallback = null;
            this.readCallback = null;

            this.recvBuffer?.Close();
            this.sendBuffer?.Close();

            this.innArgs.Completed -= this.OnComplete;
            this.innArgs.Dispose();
            this.innArgs = null;

            this.outArgs.Completed -= this.OnComplete;
            this.outArgs.Dispose();
            this.outArgs = null;

            if (this.socket != null)
            {
                this.socket.Shutdown(SocketShutdown.Both);
                this.socket.Close();
                this.socket = null;
            }
        }

        
        private Action<MemoryStream> readCallback;

        public event Action<MemoryStream> ReadCallback
        {
            add
            {
                this.readCallback += value;
            }
            remove
            {
                this.readCallback -= value;
            }
        }
        
        public MemoryStream SendStream
        {
            get
            {
                return this.memorySendStream;
            }
        }

        public void Update()
        {
            if (!isBeginSend)
                return;

            if (this.isSending)
                return;

            try
            {
                this.StartSend();
            }
            catch (Exception e)
            {
                IMLog.LogError(e);
            }

            isBeginSend = false;
        }

        public void Send(MemoryStream stream)
        {
            switch (packetSize)
            {
                case Packet.PacketSizeLength4:
                    if (stream.Length > ushort.MaxValue * 16)
                    {
                        throw new Exception($"send packet too large: {stream.Length}");
                    }
                    this.packetSizeCache.WriteTo(0, IPAddress.HostToNetworkOrder((int)stream.Length));
                    break;
                case Packet.PacketSizeLength2:
                    if (stream.Length > ushort.MaxValue)
                    {
                        throw new Exception($"send packet too large: {stream.Length}");
                    }
                    this.packetSizeCache.WriteTo(0, IPAddress.HostToNetworkOrder((short)stream.Length));
                    break;
                default:
                    throw new Exception("packet size must be 2 or 4!");
            }
            
            this.sendBuffer.Write(this.packetSizeCache, 0, this.packetSizeCache.Length);
            this.sendBuffer.Write(stream);
            
            isBeginSend = true;
        }

        private void OnComplete(object sender, SocketAsyncEventArgs e)
        {
            switch (e.LastOperation)
            {
                case SocketAsyncOperation.Connect:
                    OneThreadSynchronizationContext.Instance.Post(this.OnConnectComplete, e);
                    break;
                case SocketAsyncOperation.Receive:
                    OneThreadSynchronizationContext.Instance.Post(this.OnRecvComplete, e);
                    break;
                case SocketAsyncOperation.Send:
                    OneThreadSynchronizationContext.Instance.Post(this.OnSendComplete, e);
                    break;
                case SocketAsyncOperation.Disconnect:
                    OneThreadSynchronizationContext.Instance.Post(this.OnDisconnectComplete, e);
                    break;
                default:
                    throw new Exception($"socket error: {e.LastOperation}");
            }
        }

        //********************* Disconnect ****************************
        private void OnDisconnectComplete(object o)
        {
            SocketAsyncEventArgs e = (SocketAsyncEventArgs)o;
            IMLog.LogError("Disconnect: " + e.SocketError);
            this.isConnected = false;
            this.ConnectCallback.Invoke(this.isConnected);
        }

        //********************* Connect ****************************
        public void Start()
        {
            if (!this.isConnected)
            {
                this.ConnectAsync(this.RemoteAddress);
                return;
            }

            if (!this.isRecving)
            {
                this.isRecving = true;
                this.StartRecv();
            }

            isBeginSend = true;
        }

        private void ConnectAsync(IPEndPoint ipEndPoint)
        {
            this.outArgs.RemoteEndPoint = ipEndPoint;
            if (this.socket.ConnectAsync(this.outArgs))
            {
                return;
            }
            OnConnectComplete(this.outArgs);
        }

        private void OnConnectComplete(object o)
        {
            if (this.socket == null)
            {
                return;
            }
            SocketAsyncEventArgs e = (SocketAsyncEventArgs)o;

            if (e.SocketError != SocketError.Success)
            {
                IMLog.LogError("Connect: " + e.SocketError);
                this.isConnected = false;
                IMMsgCallbackToUnity.ConnectCallBack(e.SocketError);
                this.ConnectCallback.Invoke(this.isConnected);
                return;
            }
            e.RemoteEndPoint = null;
            this.isConnected = true;
            
            this.Start();
            this.ConnectCallback.Invoke(this.isConnected);
        }

        //********************* Recv ****************************
        private void StartRecv()
        {
            int size = this.recvBuffer.ChunkSize - this.recvBuffer.LastIndex;
            this.RecvAsync(this.recvBuffer.Last, this.recvBuffer.LastIndex, size);
        }

        private void RecvAsync(byte[] buffer, int offset, int count)
        {
            try
            {
                this.innArgs.SetBuffer(buffer, offset, count);
            }
            catch (Exception e)
            {
                throw new Exception($"socket set buffer error: {buffer.Length}, {offset}, {count}", e);
            }

            if (this.socket.ReceiveAsync(this.innArgs))
            {
                return;
            }
            
            OnRecvComplete(this.innArgs);
        }

        private void OnRecvComplete(object o)
        {
            if (this.socket == null)
            {
                return;
            }
            SocketAsyncEventArgs e = (SocketAsyncEventArgs)o;

            if (e.SocketError != SocketError.Success)
            {
                IMLog.LogError("Recv: " + e.SocketError);
                this.isConnected = false;
                this.ConnectCallback.Invoke(this.isConnected);
                return;
            }

            if (e.BytesTransferred == 0)
            {
                IMLog.LogError("Recv: e.BytesTransferred == 0");
                this.isConnected = false;
                this.ConnectCallback.Invoke(this.isConnected);
                return;
            }
            
            this.recvBuffer.LastIndex += e.BytesTransferred;
            if (this.recvBuffer.LastIndex == this.recvBuffer.ChunkSize)
            {
                this.recvBuffer.AddLast();
                this.recvBuffer.LastIndex = 0;
            }

            // 收到消息回调
            while (true)
            {
                try
                {
                    if (!this.parser.Parse())
                    {
                        break;
                    }
                }
                catch (Exception ee)
                {
                    IMLog.LogError(e.SocketError);
                    return;
                }

                try
                {
                    this.readCallback?.Invoke(this.parser.GetPacket());
                }
                catch (Exception ee)
                {
                    IMLog.LogError(e.SocketError);
                }
            }

            if (this.socket == null)
            {
                return;
            }

            this.StartRecv();
        }

        //*********************** Send *******************************
        private void StartSend()
        {
            if (!this.isConnected)
                return;
            
            // 没有数据需要发送
            if (this.sendBuffer.Length == 0)
            {
                this.isSending = false;
                return;
            }
            this.isSending = true;

            int sendSize = this.sendBuffer.ChunkSize - this.sendBuffer.FirstIndex;
            if (sendSize > this.sendBuffer.Length)
            {
                sendSize = (int)this.sendBuffer.Length;
            }

            IMLog.Log("Send sendSize： " + sendSize);
            string bb = "";
            int overSize = this.sendBuffer.FirstIndex + sendSize;
            for (int i = this.sendBuffer.FirstIndex; i < overSize; i++)
            {
                if (i == overSize - 1)
                    bb += sendBuffer.First[i];
                else
                    bb += sendBuffer.First[i] + ",";
            }
            IMLog.Log("Send sendBuffer： " + bb);
            
            this.SendAsync(this.sendBuffer.First, this.sendBuffer.FirstIndex, sendSize);
        }

        private void SendAsync(byte[] buffer, int offset, int count)
        {
            try
            {
                this.outArgs.SetBuffer(buffer, offset, count);
            }
            catch (Exception e)
            {
                throw new Exception($"socket set buffer error: {buffer.Length}, {offset}, {count}", e);
            }
            if (this.socket.SendAsync(this.outArgs))
            {
                return;
            }
            OnSendComplete(this.outArgs);
        }

        private void OnSendComplete(object o)
        {
            if (this.socket == null)
            {
                return;
            }
            SocketAsyncEventArgs e = (SocketAsyncEventArgs)o;

            if (e.SocketError != SocketError.Success)
            {
                IMLog.LogError("Send: " + e.SocketError);
                this.isConnected = false;
                this.ConnectCallback.Invoke(this.isConnected);
                return;
            }

            if (e.BytesTransferred == 0)
            {
                IMLog.LogError("Send: e.BytesTransferred == 0");
                this.isConnected = false;
                this.ConnectCallback.Invoke(this.isConnected);
                return;
            }

            this.sendBuffer.FirstIndex += e.BytesTransferred;
            if (this.sendBuffer.FirstIndex == this.sendBuffer.ChunkSize)
            {
                this.sendBuffer.FirstIndex = 0;
                this.sendBuffer.RemoveFirst();
            }

            this.StartSend();
        }

    }
    
}
