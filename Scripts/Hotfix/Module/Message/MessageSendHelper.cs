using ETModel;
using System;
using System.Collections.Generic;

namespace ETHotfix.Proto
{
    public class SessionType
    {
        public const int GameServer = 1;
        public const int FightServer = 2;
        public const int ChatServer = 3;
    }

    public static partial class MessageSendHelper
    {
        static Dictionary<IRequest, ETTaskCompletionSource<IResponse>> _resendDic = new Dictionary<IRequest, ETTaskCompletionSource<IResponse>>();

        public static void ClearResend()
        {
            _resendDic.Clear();
        }

        public static void ResendMsg()
        {
            foreach (var kv in _resendDic)
            {
                SendAndWait(kv.Key, SessionType.GameServer, false);
            }
        }

        private static void SendTo(IRequest request, int sessionType)
        {
            Session session = CheckValide(sessionType);
            if (session != null)
            {
                session.Call(request);
            }
        }
        private static async ETTask<IResponse> SendAndWait(IRequest request, int sessionType, bool isResend = true)
        {
            Session session = CheckValide(sessionType);
            if (isResend && sessionType == SessionType.GameServer)
            {
                var tcs = new ETTaskCompletionSource<IResponse>();
                _resendDic[request] = tcs;
                if (session != null)
                {
                    Call(session, request, tcs);
                }
                return await tcs.Task;
            }
            else
            {
                if (session != null)
                {
                    IResponse response = await session.Call(request);
                    if (_resendDic.ContainsKey(request))
                    {
                        var tcs = _resendDic[request];
                        _resendDic.Remove(request);
                        try
                        {
                            tcs.SetResult(response);
                        }
                        catch (Exception e)
                        {
                            tcs.SetException(new Exception($"Rpc Error: {request.GetType().FullName}", e));
                        }
                    }
                    return response;
                }
                else
                {
                    var tcs = new ETTaskCompletionSource<IResponse>();
                    return await tcs.Task;
                }
            }
        }

        private static async void Call(Session session, IRequest request, ETTaskCompletionSource<IResponse> tcs)
        {
            IResponse response = await session.Call(request);
            _resendDic.Remove(request);
            try
            {
                tcs.SetResult(response);
            }
            catch (Exception e)
            {
                tcs.SetException(new Exception($"Rpc Error: {request.GetType().FullName}", e));
            }
        }

        private static Session CheckValide(int sessionType)
        {
            if (SessionComponent.Instance == null)
            {
                Log.Debug("SessionComponent 已销毁");
                return null;
            }
            else
            {
                Session session = SessionComponent.Instance.GetSession(sessionType);
                if (session == null)
                {
                    Log.Debug("Session不存在：" + sessionType);
                    return null;
                }
                else
                {
                    return session;
                }
            }
        }

        public static void Send(IRequest request, int sessionType = SessionType.GameServer)
        {
            SendTo(request, sessionType);
        }

        public static void SendById(ushort messageId, int sessionType = SessionType.GameServer)
        {
            object message = Game.Scene.GetComponent<OpcodeTypeComponent>().GetInstance(messageId);
            if (message is IRequest request)
            {
                Send(request, sessionType);
            }
            else
            {
                Log.Error($"messageId:{messageId} is not a request!");
            }
        }

    }

}

