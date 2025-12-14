using ETHotfix.Proto;
using ETModel;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace ETHotfix
{
    [ObjectSystem]
    public class SessionAwakeSystem : AwakeSystem<Session, ETModel.Session>
    {
        public override void Awake(Session self, ETModel.Session session)
        {
            self.session = session;
            SessionCallbackComponent sessionComponent = self.session.AddComponent<SessionCallbackComponent>();
            sessionComponent.MessageCallback = (s, opcode, memoryStream) => { self.Run(s, opcode, memoryStream); };
            sessionComponent.DisposeCallback = s => { self.Dispose(); };
        }
    }

    /// <summary>
    /// 用来收发热更层的消息
    /// </summary>
    public class Session : Entity
    {
        public ETModel.Session session;

        private readonly Dictionary<int, List<Action<IResponse>>> requestCallback = new Dictionary<int, List<Action<IResponse>>>();

        public override void Dispose()
        {
            if (this.IsDisposed)
            {
                return;
            }

            base.Dispose();

            //foreach (List<Action<IResponse>> actionList in this.requestCallback.Values.ToArray())
            //{
            //    for (var i = 0; i < actionList.Count; i++)
            //    {
            //        actionList[i].Invoke(new ResponseMessage { Error = this.session.Error });
            //    }
            //}

            this.requestCallback.Clear();

            this.session.Dispose();
        }

        public void Run(ETModel.Session s, ushort opcode, MemoryStream memoryStream)
        {
            OpcodeTypeComponent opcodeTypeComponent = Game.Scene.GetComponent<OpcodeTypeComponent>();
            object instance = opcodeTypeComponent.GetInstance(opcode);
            object message = this.session.Network.MessagePacker.DeserializeFrom(instance, memoryStream);

            MessageLog.LogMsg(opcode, message);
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

        private void Send(IMessage message)
        {
            ushort opcode = Game.Scene.GetComponent<OpcodeTypeComponent>().GetOpcode(message.GetType());
            this.Send(opcode, message);
        }

        private void Send(ushort opcode, IMessage message)
        {
            session.Send(opcode, message);
        }

        public ETTask<IResponse> Call(IRequest request)
        {
            var tcs = new ETTaskCompletionSource<IResponse>();
            ushort opcode = Game.Scene.GetComponent<OpcodeTypeComponent>().GetOpcode(request.GetType());
            MessageLog.LogMsg(opcode, request);

            if (this.IsDisposed)
            {
                Log.Debug("session已经被Dispose了:{0}", session.sessionType);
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

        private void PairMsgSendingCountPlus(ushort responseId)
        {
            if (MessageLog.IsNonWaitingMessage(responseId))
                return;
            session.PairMsgSendingCountPlus(responseId);
        }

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
    }
}
