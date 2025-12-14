using Google.ProtobufIM;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;

namespace IMModel
{
    public class IMSession
    {
        private IMTcp channel;
        private IMHeartbeat imHeartbeat;
        private readonly byte[] opcodeBytes;

        private static int serialId { get; set; } = 100;
        private readonly Dictionary<int, Type> requestCallback = new Dictionary<int, Type>();
        private readonly Dictionary<int, float> requestCallbackTime = new Dictionary<int, float>();
        private readonly List<int> delCallback = new List<int>();   //超时未返回消息移除

        private bool isReconnection = false;    //是否是重连

        public IMSession(string address)
        {
            int byteSize = Packet.MessageIndex;
            opcodeBytes = new byte[byteSize];

            this.requestCallback.Clear();
            requestCallbackTime.Clear();
            delCallback.Clear();
            imHeartbeat = new IMHeartbeat(this);

            IPEndPoint ipEndPoint = NetworkHelper.ToIPEndPoint(address);
            channel = new IMTcp(ipEndPoint);
            channel.ReadCallback += this.OnRead;
            channel.ConnectCallback = this.OnConnectCallBack;
            channel.Start();
        }

        public void Dispose()
        {
            requestCallback?.Clear();
            delCallback?.Clear();
            requestCallbackTime?.Clear();

            if (channel != null)
            {
                channel.ReadCallback -= this.OnRead;
                channel.Dispose();
            }
            channel = null;
            imHeartbeat = null;
        }

        public bool IsConnected()
        {
            return channel.isConnected;
        }
        private void OnConnectCallBack(bool isConnect)
        {
            if (isConnect)
            {
                IMLog.Log("connect success !!!");
                imHeartbeat.Begin();
                if (isReconnection) //重连成功
                {
                    isReconnection = false;
                }
                else
                {
                    IMMsgCallbackToUnity.ConnectCallBack(SocketError.Success);  //正常连接成功
                }
                IMSDK.Instance.SendReconnectionLoginRequest();   //开始登录
            }
            else
            {
                if (!isReconnection)
                {
                    IMLog.Log("连接失败 connect Fail !!!");
                    requestCallback.Clear();
                    delCallback.Clear();
                    requestCallbackTime.Clear();
                    Reconnection();
                    imHeartbeat.Begin(true);    //开始重连
                }
            }
        }
        
        //关闭连接
        public void CloseConnection()
        {
            requestCallback.Clear();
            delCallback.Clear();
            requestCallbackTime.Clear();
            imHeartbeat.Close();
            channel.CloseConnection();
        }
        //断线重连
        public void Reconnection()
        {
            IMLog.Log("开始重连 Reconnection !!!");
            if (!isReconnection)
                isReconnection = true;
            channel?.Reconnection();
        }
        public void Update()
        {
            if (channel != null)
                channel.Update();

            if (imHeartbeat != null)
                imHeartbeat.Update();

            if(requestCallbackTime != null)
            {
                foreach(var time in requestCallbackTime)
                {
                    if(time.Value < IMSDK.SDKRealtime)
                    {
                        delCallback.Add(time.Key);
                    }
                }
                if(delCallback != null && delCallback.Count > 0)
                {
                    for(int i = 0;i< delCallback.Count;i++)
                    {
                        this.requestCallback.Remove(delCallback[i]);    //超时未返回消息移除
                    }
                    delCallback.Clear();
                }
            }
        }
        
        private void OnRead(MemoryStream memoryStream)
        {
            try
            {
                //IMLog.Log(" Length: " + memoryStream.Length + " Position: " + memoryStream.Position);
                short opcode = IPAddress.NetworkToHostOrder(BitConverter.ToInt16(memoryStream.GetBuffer(), Packet.OpcodeIndex));
                int serial = IPAddress.NetworkToHostOrder(BitConverter.ToInt32(memoryStream.GetBuffer(), Packet.SerialIndex));
                memoryStream.Seek(Packet.MessageIndex, SeekOrigin.Begin);
                IMLog.Log("Recv opcode: " + opcode + " serial: " + serial + " Length: " + memoryStream.Length + " Position: " + memoryStream.Position);
                IMLog.Log("Recv opcode: " + opcode + " serial: " + serial);
                
                try
                {
                    imHeartbeat.RecvHeart();

                    if (opcode != (int)Command.HeartBeatResp)
                    {
                        Type respType;
                        if (this.requestCallback.TryGetValue(serial, out respType))
                        {
                            this.requestCallback.Remove(serial);
                        }
                        
                        if (respType == null && serial != 0)
                        {
                            IMLog.Log("Recv opcode: " + opcode + " serial: " + serial + " respType: " + respType);
                            return;
                        }
                        //object instance = OpcodeTypeComponent.GetInstance((ushort)opcode);
                        //object message = ProtobufHelper.FromStream(instance, memoryStream);
                        object message = ProtobufHelper.FromStream(OpcodeTypeComponent.GetType((ushort)opcode), memoryStream);

                        IMMsgCallback.GetVal(opcode)?.Invoke(respType, message);
                    }
                }
                catch (Exception e)
                {
                    // 出现任何消息解析异常都要断开Session，防止客户端伪造消息
                    IMLog.LogError($"opcode: {opcode} {e}");
                    CloseConnection();
                    OnConnectCallBack(false);
                }
            }
            catch (Exception e)
            {
                IMLog.LogError(e);
            }
        }
        
        public void Send(IMessage message)
        {
            if (!channel.isConnected && !isReconnection)
            {
                Reconnection();
                return;
            }
            if (message == null)
                return;
            
            serialId++;
            Type type = message.GetType();
            ushort opcode = OpcodeTypeComponent.GetOpcode(message.GetType());
            
            IMLog.Log("IMSession ManagedThreadId: " + System.Threading.Thread.CurrentThread.ManagedThreadId);
            IMLog.Log("Send opcode: " + opcode + " serial: " + serialId);
            if (opcode != (int)Command.HeartBeatReq)
            {
                string jsonstring = JsonConvert.SerializeObject(message);
                IMLog.Log("Send " + message.GetType() + ": " + jsonstring);
                
                this.requestCallback[serialId] = type;
                this.requestCallbackTime[serialId] = IMSDK.SDKRealtime + 10;
            }

            MemoryStream stream = channel.SendStream;
            stream.Seek(Packet.MessageIndex, SeekOrigin.Begin);
            stream.SetLength(Packet.MessageIndex);
            ProtobufHelper.ToStream(message, stream);
            stream.Seek(0, SeekOrigin.Begin);
            opcodeBytes.WriteTo(Packet.OpcodeIndex, IPAddress.HostToNetworkOrder((short)opcode));
            opcodeBytes.WriteTo(Packet.SerialIndex, IPAddress.HostToNetworkOrder(serialId));
            Array.Copy(opcodeBytes, 0, stream.GetBuffer(), 0, opcodeBytes.Length);
            
            channel.Send(stream);

            imHeartbeat.ResetHearTime();
        }
    }
}
