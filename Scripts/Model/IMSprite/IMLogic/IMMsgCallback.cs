
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace IMModel
{
    public class IMMsgCallback
    {
        private static readonly Dictionary<int, Action<Type,object>> requestCallback = new Dictionary<int, Action<Type,object>>();
        private static readonly Dictionary<Type, Action<CommonResp>> requestComCallback = new Dictionary<Type, Action<CommonResp>>();

        public static void Init()
        {
            requestCallback.Clear();
            requestCallback.Add((int)Command.CommonResp, CommonResponse);
            requestCallback.Add((int)Command.PushMsg, PushMsgResponse);
            requestCallback.Add((int)Command.Disconnect, DisconnectResponse);

            requestComCallback.Clear();
            requestComCallback.Add(typeof(LoginRequest), RecvLoginResponse);
            requestComCallback.Add(typeof(GetMsgHistoryRequest), RecvGetMsgListResponse);
            requestComCallback.Add(typeof(JoinChannelRequest), RecvJoinChannelResponse);
            requestComCallback.Add(typeof(ExitChannelRequest), RecvExitChannelResponse);
            requestComCallback.Add(typeof(SendMsgRequest), RecvSendMsgResponse);
            requestComCallback.Add(typeof(MarkReadRequest), RecvMarkReadResponse);
        }
        public static void Dispose()
        {
            requestCallback.Clear();
            requestComCallback.Clear();
        }

        public static Action<Type,object> GetVal(int key)
        {
            Action<Type,object> action;
            if (requestCallback.TryGetValue(key, out action))
            {
                return action;
            }
            return null;
        }

        public static Action<CommonResp> GetComVal(Type key)
        {
            IMLog.Log("GetComVal key.Name: " + key.Name);
            Action<CommonResp> action;
            if (requestComCallback.TryGetValue(key, out action))
            {
                return action;
            }
            return null;
        }

        private static void PushMsgResponse(Type type,object msgData)
        {
            PushMsgNotice msg = msgData as PushMsgNotice;
            string jsonstring = JsonConvert.SerializeObject(msg);
            IMLog.Log("Recv PushMsgResponse: " + jsonstring);

            IMMsgCallbackToUnity.PushMsgNotice(msg.Content);
        }
        private static void DisconnectResponse(Type type, object msgData)
        {
            CloseConnectNotice msg = msgData as CloseConnectNotice;
            string jsonstring = JsonConvert.SerializeObject(msg);
            IMLog.Log("Recv DisconnectResponse: " + jsonstring);

            if (msg.Type == DisconnectType.OtherLogin)   //其它设备登录
            {
                IMSDK.Instance.CloseConnection();
            }
        }
        
        private static void CommonResponse(Type type, object msgData)
        {
            CommonResp msg = msgData as CommonResp;
            if (msg.Code != CodeEnum.Success)
            {
                //IMLog.LogError("Recv Msg File Code：" + msg.Code+ " Msg：" + msg.Msg);
            }
            IMMsgCallback.GetComVal(type)?.Invoke(msg);
        }


        private static void RecvLoginResponse(CommonResp msgData)
        {
            //if(IMSDK.isReconnectionLogin)   //重连登录
            //{
            //    if (msgData.Code != CodeEnum.Success)
            //        IMSDK.Instance.CloseConnection();
            //    return;
            //}
            if(msgData.Data == null)
            {
                string jsonstring1 = JsonConvert.SerializeObject(msgData);
                IMLog.Log("Recv LoginResponse: " + jsonstring1);
                IMMsgCallbackToUnity.LoginResponse(msgData.Code, msgData.Msg, null);
                return;
            }
            LoginResponse msg = msgData.Data.Unpack<LoginResponse>();
            Dictionary<string, long> keyValuePairs = new Dictionary<string, long>();
            if (msg.NewCount != null)
            {
                foreach (var kvp in msg.NewCount)
                {
                    keyValuePairs.Add(kvp.Key, kvp.Value);
                }
            }
            string jsonstring = JsonConvert.SerializeObject(msg);
            IMLog.Log("Recv LoginResponse: " + jsonstring);
            IMMsgCallbackToUnity.LoginResponse(msgData.Code, msgData.Msg, keyValuePairs);
        }
        private static void RecvGetMsgListResponse(CommonResp msgData)
        {
            if (msgData.Data == null)
            {
                string jsonstring1 = JsonConvert.SerializeObject(msgData);
                IMLog.Log("Recv GetMsgHistoryResponse: " + jsonstring1);

                IMMsgCallbackToUnity.GetMsgListResponse(msgData.Code, msgData.Msg, null);
                return;
            }
            GetMsgHistoryResponse msg = msgData.Data.Unpack<GetMsgHistoryResponse>();
            if (msg.ChatContent == null)
            {
                IMMsgCallbackToUnity.GetMsgListResponse(msgData.Code, msgData.Msg, null);
                return;
            }

            List<ChatContent> chatContents = new List<ChatContent>();
            for (int i = msg.ChatContent.Count - 1; i >= 0; i--)
            {
                ChatContent chatContent = new ChatContent();
                chatContent.Id = msg.ChatContent[i].Id;
                chatContent.From = msg.ChatContent[i].From;
                chatContent.Time = msg.ChatContent[i].Time;
                chatContent.Content = msg.ChatContent[i].Content;
                chatContent.ExtInfo = msg.ChatContent[i].ExtInfo;
                chatContent.MsgType = msg.ChatContent[i].MsgType;
                chatContent.ChannelId = msg.ChatContent[i].ChannelId;
                chatContents.Add(chatContent);
            }
            string jsonstring = JsonConvert.SerializeObject(msg);
            IMLog.Log("Recv GetMsgHistoryResponse: " + jsonstring);

            IMMsgCallbackToUnity.GetMsgListResponse(msgData.Code, msgData.Msg, chatContents);
        }
        private static void RecvJoinChannelResponse(CommonResp msgData)
        {
            if (msgData.Data == null)
            {
                string jsonstring1 = JsonConvert.SerializeObject(msgData);
                IMLog.Log("Recv JoinChannelResponse: " + jsonstring1);

                IMMsgCallbackToUnity.JoinChannelResponse(msgData.Code, msgData.Msg, null);
                return;
            }
            JoinChannelResponse msg = msgData.Data.Unpack<JoinChannelResponse>();
            List<ChannelInfo> channelInfos = new List<ChannelInfo>();
            if (msg.ChannelIds != null)
            {
                for (int i = 0; i < msg.ChannelIds.Count; i++)
                {
                    ChannelInfo channelInfo = new ChannelInfo();
                    channelInfo.ChannelId = msg.ChannelIds[i].ChannelId;
                    channelInfo.MsgType = msg.ChannelIds[i].MsgType;
                    channelInfo.Description = msg.ChannelIds[i].Description;
                    channelInfos.Add(channelInfo);
                }
            }
            string jsonstring = JsonConvert.SerializeObject(msg);
            IMLog.Log("Recv JoinChannelResponse: " + jsonstring);

            IMMsgCallbackToUnity.JoinChannelResponse(msgData.Code, msgData.Msg, channelInfos);
        }
        private static void RecvExitChannelResponse(CommonResp msgData)
        {
            if (msgData.Data == null)
            {
                string jsonstring1 = JsonConvert.SerializeObject(msgData);
                IMLog.Log("Recv ExitChannelResponse: " + jsonstring1);

                IMMsgCallbackToUnity.ExitChannelResponse(msgData.Code, msgData.Msg, null);
                return;
            }
            ExitChannelResponse msg = msgData.Data.Unpack<ExitChannelResponse>();
            List<ChannelInfo> channelInfos = new List<ChannelInfo>();
            if (msg.ChannelIds != null)
            {
                for (int i = 0; i < msg.ChannelIds.Count; i++)
                {
                    ChannelInfo channelInfo = new ChannelInfo();
                    channelInfo.ChannelId = msg.ChannelIds[i].ChannelId;
                    channelInfo.MsgType = msg.ChannelIds[i].MsgType;
                    channelInfo.Description = msg.ChannelIds[i].Description;
                    channelInfos.Add(channelInfo);
                }
            }
            string jsonstring = JsonConvert.SerializeObject(msg);
            IMLog.Log("Recv ExitChannelResponse: " + jsonstring);

            IMMsgCallbackToUnity.ExitChannelResponse(msgData.Code, msgData.Msg, channelInfos);
        }

        private static void RecvSendMsgResponse(CommonResp msgData)
        {
            msgData.Data = null;
            string jsonstring = JsonConvert.SerializeObject(msgData);
            IMLog.Log("Recv SendMsgResponse: " + jsonstring);

            IMMsgCallbackToUnity.SendMsgResponse(msgData.Code, msgData.Msg);
        }

        private static void RecvMarkReadResponse(CommonResp msgData)
        {
            msgData.Data = null;
            string jsonstring = JsonConvert.SerializeObject(msgData);
            IMLog.Log("Recv MarkReadResponse: " + jsonstring);

            IMMsgCallbackToUnity.MarkReadResponse(msgData.Code, msgData.Msg);
        }
        
    }
}
