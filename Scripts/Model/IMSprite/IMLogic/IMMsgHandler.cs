using System;
using System.Collections.Generic;
using System.Net.Sockets;

namespace IMModel
{
    public class IMMsgHandler
    {
        /// <summary>
        /// 连接状态回调
        /// </summary>
        /// <returns></returns>
        /// <param name="result">错误码，成功：SocketError.Success，其它都为失败</param>
        public static Action<SocketError> ConnectCallBack = (result) => { };
        /// <summary>
        /// 登录
        /// </summary>
        /// <returns></returns>
        /// <param name="result">错误码，成功：SUCCESS，其它都为失败</param>
        /// <param name="msg">错误信息</param>
        /// <param name="keyValuePairs">聊天未读条数列表，key是玩家id，value是未读条数</param>
        public static Action<CodeEnum,string, Dictionary<string, long>> LoginResponse = (result,msg, keyValuePairs) => { };
        /// <summary>
        /// 加入频道
        /// </summary>
        /// <returns></returns>
        /// <param name="result">错误码，成功：SUCCESS，其它都为失败</param>
        /// <param name="msg">错误信息</param>
        /// <param name="channelInfos">频道列表</param>
        public static Action<CodeEnum, string, List<ChannelInfo>> JoinChannelResponse = (result, msg, channelInfos) => { };
        /// <summary>
        /// 退出频道
        /// </summary>
        /// <returns></returns>
        /// <param name="result">错误码，成功：SUCCESS，其它都为失败</param>
        /// <param name="msg">错误信息</param>
        /// <param name="channelInfos">频道列表</param>
        public static Action<CodeEnum, string, List<ChannelInfo>> ExitChannelResponse = (result, msg, channelInfos) => { };
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <returns></returns>
        /// <param name="result">错误码，成功：SUCCESS，其它都为失败</param>
        /// <param name="msg">错误信息</param>
        public static Action<CodeEnum, string> SendMsgResponse = (result, msg) => { };
        /// <summary>
        /// 标记已读
        /// </summary>
        /// <returns></returns>
        /// <param name="result">错误码，成功：SUCCESS，其它都为失败</param>
        /// <param name="msg">错误信息</param>
        public static Action<CodeEnum, string> MarkReadResponse = (result, msg) => { };
        /// <summary>
        /// 拉取消息列表
        /// </summary>
        /// <returns></returns>
        /// <param name="result">错误码，成功：SUCCESS，其它都为失败</param>
        /// <param name="msg">错误信息</param>
        /// <param name="chatContentList">获取到的消息列表</param>
        public static Action<CodeEnum, string, List<ChatContent>> GetMsgListResponse = (result, msg, chatContentList) => { };
        /// <summary>
        /// 服务端推送私聊和群聊消息
        /// </summary>
        /// <returns></returns>
        /// <param name="chatContent">推送的聊天内容</param>
        public static Action<ChatContent> PushMsgNotice = (chatContent) => { };
        /// <summary>
        /// 连接断开
        /// </summary>
        /// <returns></returns>
        public static Action Disconnection = () => { };
    }
}
