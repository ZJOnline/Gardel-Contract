using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using UnityEngine;

namespace ETModel
{
    [ObjectSystem]
    public class SessionAwakeSystem : AwakeSystem<Session, AChannel>
    {
        public override void Awake(Session self, AChannel b)
        {
            self.Awake(b);
        }
    }

    [ObjectSystem]
    public class SessionUpdateSystem : UpdateSystem<Session>
    {
        public override void Update(Session self)
        {
            self.Update();
        }
    }

    public sealed class Session : Entity
    {
        public int sessionType;
        private static int RpcId { get; set; }
        private AChannel channel;

        private readonly Dictionary<int, List<Action<IResponse>>> requestCallback = new Dictionary<int, List<Action<IResponse>>>();
        private Dictionary<ushort, int> pairMsgSendingCountDic = new Dictionary<ushort, int>();//正在发送的成对协议数量
        private Dictionary<ushort, float> pairMsgSendingTimeDic = new Dictionary<ushort, float>();//成对协议发送时间
        private List<ushort> expireMsgList = new List<ushort>();
        private const float PAIR_MSG_SENDING_EXPIRE_TIME = 10f;
        private readonly byte[] opcodeBytes = new byte[6];

        public NetworkComponent Network
        {
            get
            {
                return this.GetParent<NetworkComponent>();
            }
        }

        public int Error
        {
            get
            {
                return this.channel.Error;
            }
            set
            {
                this.channel.Error = value;
            }
        }

        public void Awake(AChannel aChannel)
        {
            this.channel = aChannel;
            this.requestCallback.Clear();
            long id = this.Id;
            channel.ErrorCallback += (c, e) =>
            {
                this.Network.Remove(id);
                EventManager.Dispatch(EventId.ConnectError, sessionType);
            };
            channel.SuccCallback += (c) =>
            {
                EventManager.Dispatch(EventId.ConnectSucc, sessionType);
            };
            channel.ReadCallback += this.OnRead;
        }

        public void Update()
        {
            if (Time.frameCount % 60 == 0)
                CheckPairMsgExpire();
        }

        public override void Dispose()
        {
            if (this.IsDisposed)
            {
                return;
            }
            channel.ReadCallback -= this.OnRead;
            this.Network.Remove(this.Id);

            base.Dispose();


            //foreach (List<Action<IResponse>> actionList in this.requestCallback.Values.ToArray())
            //{
            //    for (var i = 0; i < actionList.Count; i++)
            //    {
            //        actionList[i].Invoke(new ResponseMessage { Error = this.Error });
            //    }
            //}

            this.channel.Dispose();

            this.requestCallback.Clear();
            ClearPairMsgSendingCount();
        }

        public void Start()
        {
            this.channel.Start();
        }

        public IPEndPoint RemoteAddress
        {
            get
            {
                return this.channel.RemoteAddress;
            }
        }

        public ChannelType ChannelType
        {
            get
            {
                return this.channel.ChannelType;
            }
        }

        public MemoryStream Stream
        {
            get
            {
                return this.channel.Stream;
            }
        }

        public void OnRead(MemoryStream memoryStream)
        {
            try
            {
                this.Run(memoryStream);
            }
            catch (Exception e)
            {
                Log.Error(e);
            }
        }

        private void Run(MemoryStream memoryStream)
        {
            memoryStream.Seek(Packet.MessageIndex, SeekOrigin.Begin);
            ushort opcode = SerializeHelper.ReadUInt16(memoryStream.GetBuffer(), Packet.OpcodeIndex);
            PairMsgSendingCountReduce(opcode);
            if (MessageIdHelper.IsClientHotfixMessage(opcode))
            {
                this.GetComponent<SessionCallbackComponent>().MessageCallback.Invoke(this, opcode, memoryStream);
                return;
            }

            object message;
            try
            {
                OpcodeTypeComponent opcodeTypeComponent = this.Network.Entity.GetComponent<OpcodeTypeComponent>();
                object instance = opcodeTypeComponent.GetInstance(opcode);
                message = this.Network.MessagePacker.DeserializeFrom(instance, memoryStream);

                MessageLog.LogMsg(opcode, message);
            }
            catch (Exception e)
            {
                // 出现任何消息解析异常都要断开Session，防止客户端伪造消息
                Log.Error($"opcode: {opcode} {this.Network.Count} {e} ");
                this.Error = ErrorCode.ERR_PacketParserError;
                this.Network.Remove(this.Id);
                return;
            }

            MessageDispatcher.Dispatch(opcode, message);

            IResponse response = message as IResponse;
            if (response != null)
            {
                List<Action<IResponse>> actionList;
                if (this.requestCallback.TryGetValue(opcode, out actionList))
                {
                    this.requestCallback.Remove(opcode);

                    for (var i = 0; i < actionList.Count; i++)
                    {
                        actionList[i](response);
                    }
                }
            }
        }

        public ETTask<IResponse> Call(IRequest request)
        {
            var tcs = new ETTaskCompletionSource<IResponse>();
            ushort opcode = Game.Scene.GetComponent<OpcodeTypeComponent>().GetOpcode(request.GetType());
            if (!MessageIdHelper.IsClientHotfixMessage(opcode))
            {
                MessageLog.LogMsg(opcode, request);
            }

            if (this.IsDisposed)
            {
                Log.Debug("session已经被Dispose了:{0}", sessionType);
                return tcs.Task;
            }

            ushort responseId = MessagePair.GetResponseMsgId(opcode);
            if (responseId != 0)
            {
                PairMsgSendingCountPlus(responseId);
                Action<IResponse> action = (response) =>
                {
                    try
                    {
                        tcs.SetResult(response);
                    }
                    catch (Exception e)
                    {
                        tcs.SetException(new Exception($"Rpc Error: {request.GetType().FullName}", e));
                    }
                };
                AddRequestCallBack(responseId, action);
            }

            this.Send(request);
            return tcs.Task;
        }

        //public ETTask<IResponse> Call(IRequest request, CancellationToken cancellationToken)
        //{
        //    var tcs = new ETTaskCompletionSource<IResponse>();
        //    ushort opcode = Game.Scene.GetComponent<OpcodeTypeComponent>().GetOpcode(request.GetType());
        //    ushort responseId = MessagePair.GetResponseMsgId(opcode);
        //    if (responseId != 0)
        //    {
        //        PairMsgSendingCountPlus(responseId);
        //        Action<IResponse> action = (response) =>
        //        {
        //            try
        //            {
        //                tcs.SetResult(response);
        //            }
        //            catch (Exception e)
        //            {
        //                tcs.SetException(new Exception($"Rpc Error: {request.GetType().FullName}", e));
        //            }
        //        };
        //        AddRequestCallBack(responseId, action);

        //        cancellationToken.Register(() => { RemoveRequestCallBack(responseId, action); });
        //    }

        //    this.Send(request);
        //    return tcs.Task;
        //}

        private void AddRequestCallBack(ushort opcode, Action<IResponse> action)
        {
            if (!this.requestCallback.TryGetValue(opcode, out List<Action<IResponse>> actionList))
            {
                actionList = new List<Action<IResponse>>();
                this.requestCallback.Add(opcode, actionList);
            }
            actionList.Add(action);
        }

        private void RemoveRequestCallBack(ushort opcode, Action<IResponse> action)
        {
            if (this.requestCallback.TryGetValue(opcode, out List<Action<IResponse>> actionList))
            {
                if (actionList.Contains(action))
                {
                    actionList.Remove(action);
                }
                if (actionList.Count == 0)
                {
                    this.requestCallback.Remove(opcode);
                }
            }
        }

        public void PairMsgSendingCountPlus(ushort responseId)
        {
            if (MessageLog.IsNonWaitingMessage(responseId))
                return;

            int oldCount = pairMsgSendingCountDic.Count;
            if (pairMsgSendingCountDic.ContainsKey(responseId))
            {
                pairMsgSendingCountDic[responseId] += 1;
            }
            else
            {
                pairMsgSendingCountDic.Add(responseId, 1);
            }
            pairMsgSendingTimeDic[responseId] = Time.realtimeSinceStartup + PAIR_MSG_SENDING_EXPIRE_TIME;
            int newCount = pairMsgSendingCountDic.Count;
            if (oldCount == 0 && newCount > 0 && sessionType == SessionType.GameServer)
            {
                EventManager.Dispatch(EventId.PairProtoSending, sessionType);
            }
        }

        private void PairMsgSendingCountReduce(ushort responseId)
        {
            int oldCount = pairMsgSendingCountDic.Count;
            pairMsgSendingCountDic.Remove(responseId);
            pairMsgSendingTimeDic.Remove(responseId);
            int newCount = pairMsgSendingCountDic.Count;
            if (oldCount > 0 && newCount == 0 && sessionType == SessionType.GameServer)
            {
                EventManager.Dispatch(EventId.PairProtoRecievedAll, sessionType);
            }
        }

        private void CheckPairMsgExpire()
        {
            int oldCount = pairMsgSendingCountDic.Count;
            foreach (var kv in pairMsgSendingTimeDic)
            {
                if (Time.realtimeSinceStartup >= kv.Value)
                {
                    expireMsgList.Add(kv.Key);
                }
            }
            for (var i = 0; i < expireMsgList.Count; i++)
            {
                //#if UNITY_EDITOR
                OpcodeTypeComponent opcodeTypeComponent = this.Network.Entity.GetComponent<OpcodeTypeComponent>();
                Type type = opcodeTypeComponent.GetType(expireMsgList[i]);
                if (type == null)
                {
                    Log.Debug($"<color=#ff0000>协议超时：{expireMsgList[i]}, 无对应协议</color>");
                }
                else
                {
                    Log.Debug($"<color=#ff0000>协议超时：{expireMsgList[i]}, {type.ToString()}</color>");
                }
                //#endif
                pairMsgSendingTimeDic.Remove(expireMsgList[i]);
                pairMsgSendingCountDic.Remove(expireMsgList[i]);
            }
            expireMsgList.Clear();
            int newCount = pairMsgSendingCountDic.Count;
            if (oldCount > 0 && newCount == 0 && sessionType == SessionType.GameServer)
            {
                EventManager.Dispatch(EventId.PairProtoRecievedAll, sessionType);
            }
        }

        private void ClearPairMsgSendingCount()
        {
            pairMsgSendingTimeDic.Clear();
            pairMsgSendingCountDic.Clear();
            if (sessionType == SessionType.GameServer)
            {
                EventManager.Dispatch(EventId.PairProtoRecievedAll, sessionType);
            }
        }

        //public void Reply(IResponse message)
        //{
        //    if (this.IsDisposed)
        //    {
        //        throw new Exception("session已经被Dispose了");
        //    }

        //    this.Send(message);
        //}

        public void Send(IMessage message)
        {
            OpcodeTypeComponent opcodeTypeComponent = this.Network.Entity.GetComponent<OpcodeTypeComponent>();
            ushort opcode = opcodeTypeComponent.GetOpcode(message.GetType());
            Send(opcode, message);
        }

        public void Send(ushort opcode, object message)
        {
            MemoryStream stream = this.Stream;

            stream.Seek(Packet.MessageIndex, SeekOrigin.Begin);
            stream.SetLength(Packet.MessageIndex);
            this.Network.MessagePacker.SerializeTo(message, stream);
            stream.Seek(0, SeekOrigin.Begin);

            opcodeBytes.WriteTo(0, opcode);
            opcodeBytes.WriteTo(Packet.RpcIndex, ++RpcId);
            Array.Copy(opcodeBytes, 0, stream.GetBuffer(), 0, opcodeBytes.Length);

            this.Send(stream);
        }

        public void Send(MemoryStream stream)
        {
            channel.Send(stream);
        }
    }
}