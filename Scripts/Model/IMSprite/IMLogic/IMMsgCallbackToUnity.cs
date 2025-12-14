
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Sockets;

namespace IMModel
{
    public class IMMsgCallbackToUnity
    {
        public static void ConnectCallBack(SocketError result)
        {
            IMLoom.QueueOnMainThread((param) =>
            {
                IMMsgHandler.ConnectCallBack(result);
            }, null);
        }
        public static void LoginResponse(CodeEnum result, string msg, Dictionary<string, long>  keyValuePairs)
        {
            IMLoom.QueueOnMainThread((param) =>
            {
                IMMsgHandler.LoginResponse(result, msg, keyValuePairs);
            }, null);
        }
        public static void JoinChannelResponse(CodeEnum result, string msg, List<ChannelInfo> channelInfos)
        {
            IMLoom.QueueOnMainThread((param) =>
            {
                IMMsgHandler.JoinChannelResponse(result, msg, channelInfos);
            }, null);
        }
        public static void ExitChannelResponse(CodeEnum result, string msg, List<ChannelInfo> channelInfos)
        {
            IMLoom.QueueOnMainThread((param) =>
            {
                IMMsgHandler.ExitChannelResponse(result, msg, channelInfos);
            }, null);
        }
        public static void SendMsgResponse(CodeEnum result, string msg)
        {
            IMLoom.QueueOnMainThread((param) =>
            {
                IMMsgHandler.SendMsgResponse(result, msg);
            }, null);
        }
        public static void MarkReadResponse(CodeEnum result, string msg)
        {
            IMLoom.QueueOnMainThread((param) =>
            {
                IMMsgHandler.MarkReadResponse(result, msg);
            }, null);
        }
        public static void GetMsgListResponse(CodeEnum result, string msg, List<ChatContent> chatContentList)
        {
            IMLoom.QueueOnMainThread((param) =>
            {
                IMMsgHandler.GetMsgListResponse(result, msg, chatContentList);
            }, null);
        }
        public static void PushMsgNotice(ChatContent chatContent)
        {
            IMLoom.QueueOnMainThread((param) =>
            {
                IMMsgHandler.PushMsgNotice(chatContent);
            }, null);
        }
        public static void Disconnection()
        {
            IMLoom.QueueOnMainThread((param) =>
            {
                IMMsgHandler.Disconnection();
            }, null);
        }

    }
}
