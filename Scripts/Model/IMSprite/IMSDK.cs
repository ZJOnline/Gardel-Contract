using Google.ProtobufIM;
using System;
using System.Collections.Generic;
using System.Threading;

namespace IMModel
{
    public class IMSDK 
    {
        private static IMSDK _Instance = null;
        private IMSDK()
        {
        }
        public static IMSDK Instance
        {
            get {
                if (_Instance == null)
                {
                    IMLoom.Initialize();
                    UnityEngine.Debug.Log("Unity ManagedThreadId: " + System.Threading.Thread.CurrentThread.ManagedThreadId);

                    _Instance = new IMSDK();
                }
                return _Instance;
            }
            private set {
                _Instance = value;
            }
        }
        

        private static bool isUpdate;
        private static Thread sdkLoop;
        private IMSession imSession;
        public static LoginRequest loginRequestData { get; private set; }    //登录数据缓存，断线重连后登录用
        public static float SDKRealtime { get; private set; } = 0;    //SDK启动到现在的时间
        
        /// <summary>
        /// 聊天模式，正常和上报模式(只上报消息给服务器，服务器不转发)
        /// </summary>
        /// <returns></returns>
        public static ChatMode chatMode { get; set; } = ChatMode.Normal;    //聊天模式，正常和上报模式

        public enum ChatMode
        {
            Normal, //正常模式
            Report, //上报模式
        };

        /// <summary>
        /// 连接服务端
        /// </summary>
        /// <returns></returns>
        /// <param name="address">服务端地址，格式："192.168.0.51:8082"</param>
        private void Connect(string address)
        {
            IMLog.Log("IMSDK ManagedThreadId: " + System.Threading.Thread.CurrentThread.ManagedThreadId);
            SynchronizationContext.SetSynchronizationContext(OneThreadSynchronizationContext.Instance);

            SDKRealtime = 0;
            EventSystem.Init();
            OpcodeTypeComponent.Init();
            IMMsgCallback.Init();
            
            imSession = new IMSession(address);
            isUpdate = true;
            SDKUpdate();
        }

        public void Dispose()
        {
            if (sdkLoop == null)
            {
                UnityEngine.Debug.Log("************************ Repeat IMSDK Dispose ********************* ");
                return;
            }

            UnityEngine.Debug.Log("************************ IMSDK Dispose ********************* ");
            SDKRealtime = 0;
            isUpdate = false;

            OneThreadSynchronizationContext.Instance.Dispose();

            imSession?.Dispose();
            imSession = null;

            EventSystem.Dispose();
            OpcodeTypeComponent.Dispose();
            IMMsgCallback.Dispose();

            sdkLoop?.Abort();
            sdkLoop = null;
        }

        //关闭连接
        public void CloseConnection()
        {
            if (imSession == null) return;
            
            imSession.CloseConnection();
            IMMsgCallbackToUnity.Disconnection();
        }
        //是否已连接
        public bool IsConnected()
        {
            if (imSession == null)
                return false;
            return imSession.IsConnected();
        }

        void SDKUpdate()
        {
            while (true && isUpdate)
            {
                try
                {
                    SDKRealtime += 0.033f;
                    OneThreadSynchronizationContext.Instance?.Update();

                    imSession?.Update();
                    System.Threading.Thread.Sleep(33);
                }
                catch (ThreadAbortException ex)
                {
                    Thread.ResetAbort();   //如果在代码中捕获到Abort的调用产生的异常，这里是使用Thread.ResetAbort();方法的话下面的代码将会继续执行。
                    //IMLog.LogError("************** IMSDK SDKUpdate Error1 ************** ");
                    UnityEngine.Debug.Log("IMSDK SDKUpdate Error1: " + ex.ToString());
                }
                catch (Exception ex)
                {
                    //IMLog.LogError("************** IMSDK SDKUpdate Error2 ************** ");
                    UnityEngine.Debug.Log("IMSDK SDKUpdate Error2: " + ex.ToString());
                }
            }
        }
        
        //************************************************************
        /// <summary>
        /// 通用的发送消息接口
        /// </summary>
        /// <returns></returns>
        /// <param name="message">消息实例</param>
        public void SendMsg(IMessage message)
        {
            if (imSession != null)
                imSession.Send(message);
        }
        /// <summary>
        /// 重连登录
        /// </summary>
        /// <returns></returns>
        public void SendReconnectionLoginRequest()
        {
            if (loginRequestData == null) return;
            SendMsg(loginRequestData);
        }

        /// <summary>
        /// 登录
        /// </summary>
        /// <returns></returns>
        /// <param name="clientId">客户端Id</param>
        /// <param name="uid">用户唯一id,用户登录取得</param>
        /// <param name="token">用户登录取得的token </param>
        /// <param name="channel">渠道,Hyz,Qihoo,Ali等</param>
        /// <param name="platform">平台 IOS、Android、Windows</param>
        /// <param name="roleId">角色ID</param>
        /// <param name="serverIndex">区服，用户所在服的服务索引</param>
        /// <param name="mergeServerIndexes">合服后的其他服的索引，没有就不填</param>
        /// <param name="channelIds">频道信息列表</param>
        /// <param name="address">服务端地址，不传表示已经连接过了， 格式："192.168.0.51:8082"或者"www.baidu.com:8080"</param>
        public void SendLoginRequest(string clientId, string uid, string token, string channel, string platform, string roleId, string serverIndex, List<string> mergeServerIndexes = null, List<ChannelInfo> channelIds = null, string address = "")
        {
            LoginRequest msgData = new LoginRequest();
            msgData.ClientId = clientId;
            msgData.Uid = uid;
            msgData.Token = token;
            msgData.Channel = channel;
            msgData.Platform = platform;
            msgData.RoleId = roleId;
            msgData.ServerIndex = serverIndex;
            if (mergeServerIndexes != null)
            {
                for (int i = 0; i < mergeServerIndexes.Count; i++)
                {
                    msgData.MergeServerIndexes[i] = mergeServerIndexes[i];
                }
            }
            if (channelIds != null)
            {
                for (int i = 0; i < channelIds.Count; i++)
                {
                    ChannelInfo channelInfo = new ChannelInfo();
                    channelInfo.ChannelId = channelIds[i].ChannelId;
                    channelInfo.MsgType = channelIds[i].MsgType;
                    channelInfo.Description = channelIds[i].Description;
                    msgData.ChannelIds.Add(channelInfo);
                }
            }
            loginRequestData = msgData;

            //if (address == "")
            //    SendMsg(msgData);
            //else
            //{
                if (sdkLoop == null)
                { 
                    sdkLoop = new Thread(new ThreadStart(() => { Connect(address); }));
                    sdkLoop.Start();
                }
                else
                {
                    SendMsg(msgData);
                }
            //}
        }
        /// <summary>
        /// 加入频道
        /// </summary>
        /// <returns></returns>
        /// <param name="channelIds">频道信息列表</param>
        public void SendJoinChannelRequest(List<ChannelInfo> channelIds)
        {
            JoinChannelRequest msgData = new JoinChannelRequest();
            if(channelIds != null)
            {
                for (int i = 0;i< channelIds.Count;i++)
                {
                    ChannelInfo channelInfo = new ChannelInfo();
                    channelInfo.ChannelId = channelIds[i].ChannelId;
                    channelInfo.MsgType = channelIds[i].MsgType;
                    channelInfo.Description = channelIds[i].Description;
                    msgData.ChannelIds.Add(channelInfo);

                    if (loginRequestData != null && loginRequestData.ChannelIds != null)
                    {
                        bool isHav = false;
                        for (int j = 0; j < loginRequestData.ChannelIds.Count && !isHav; j++)
                        {
                            if(loginRequestData.ChannelIds[j].ChannelId == channelInfo.ChannelId)
                                isHav = true;
                        }
                        if(!isHav)
                            loginRequestData.ChannelIds.Add(channelInfo);
                    }
                }
            }
            SendMsg(msgData);
        }
        /// <summary>
        /// 退出频道
        /// </summary>
        /// <returns></returns>
        /// <param name="channelIds">频道信息列表</param>
        public void SendExitChannelRequest(List<ChannelInfo> channelIds)
        {
            ExitChannelRequest msgData = new ExitChannelRequest();
            if (channelIds != null)
            {
                for (int i = 0; i < channelIds.Count; i++)
                {
                    ChannelInfo channelInfo = new ChannelInfo();
                    channelInfo.ChannelId = channelIds[i].ChannelId;
                    channelInfo.MsgType = channelIds[i].MsgType;
                    channelInfo.Description = channelIds[i].Description;
                    msgData.ChannelIds.Add(channelInfo);

                    if (loginRequestData != null && loginRequestData.ChannelIds != null)
                    {
                        List<ChannelInfo> indexList = new List<ChannelInfo>();
                        for(int j = 0;j< loginRequestData.ChannelIds.Count;j++)
                        {
                            if (channelInfo.ChannelId == loginRequestData.ChannelIds[j].ChannelId)
                                indexList.Add(loginRequestData.ChannelIds[j]);
                        }
                        for (int j = 0; j < indexList.Count; j++)
                        {
                            loginRequestData.ChannelIds.Remove(indexList[j]);
                        }
                        
                    }
                }
            }
            SendMsg(msgData);
        }
        /// <summary>
        /// 发送消息
        /// </summary>
        /// <returns></returns>
        /// <param name="to">频道或私聊的对方玩家的roleId,根据msgType 区分</param>
        /// <param name="content">发送的内容</param>
        /// <param name="extInfo">扩展信息</param>
        /// <param name="msgType">聊天类型</param>
        public void SendSendMsgRequest(string to, string content, string extInfo, MsgType msgType)
        {
            SendMsgRequest msgData = new SendMsgRequest();
            msgData.To = to;
            msgData.Content = content;
            msgData.ExtInfo = extInfo;
            msgData.MsgType = msgType;
            msgData.JustReported = (chatMode == ChatMode.Report);
            SendMsg(msgData);
        }
        /// <summary>
        /// 获取消息
        /// </summary>
        /// <returns></returns>
        /// <param name="channelId">频道Id，根据MsgType 确认该值是群聊id还是私聊id 如果是私聊则该值是对方roleId</param>
        /// <param name="size">获取最近的多少条 最大100条</param>
        /// <param name="assignId">指定id 前的历史记录,0表示查询当前最新一页的数据</param>
        /// <param name="msgType">聊天类型</param>
        public void SendGetMsgListRequest(string channelId, uint size,long assignId,MsgType msgType)
        {
            GetMsgHistoryRequest msgData = new GetMsgHistoryRequest();
            msgData.ChannelId = channelId;
            msgData.Size = size;
            msgData.AssignId = assignId;
            msgData.MsgType = msgType;
            SendMsg(msgData);
        }
        /// <summary>
        /// 标记已读
        /// </summary>
        /// <returns></returns>
        /// <param name="channelId">标记已读的频道id</param>
        public void SendMarkReadRequest(string channelId)
        {
            MarkReadRequest msgData = new MarkReadRequest();
            msgData.ChannelId = channelId;
            SendMsg(msgData);
        }
    }
}
