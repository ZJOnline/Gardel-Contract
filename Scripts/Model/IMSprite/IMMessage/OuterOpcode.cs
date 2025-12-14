namespace IMModel
{
    // 心跳消息请求
    [Message((ushort)Command.HeartBeatReq)]
    public partial class HeartRequest { }

    // 心跳消息响应
    [Message((ushort)Command.HeartBeatResp)]
    public partial class HeartResponse { }

    // 登录请求
    [Message((ushort)Command.LoginReq)]
    public partial class LoginRequest { }
    
    // 加入频道请求
    [Message((ushort)Command.JoinChannelReq)]
    public partial class JoinChannelRequest { }
    
    // 退出频道请求
    [Message((ushort)Command.ExitChannelReq)]
    public partial class ExitChannelRequest { }
    
    // 获取消息请求
    [Message((ushort)Command.GetMsgListReq)]
    public partial class GetMsgHistoryRequest { }
    
    // 发送消息请求
    [Message((ushort)Command.SendMsgReq)]
    public partial class SendMsgRequest { }

    // 标记已读请求
    [Message((ushort)Command.MarkReadReq)]
    public partial class MarkReadRequest { }

    // 通用消息响应
    [Message((ushort)Command.CommonResp)]
    public partial class CommonResp { }

    // 向用户推送聊天消息
    [Message((ushort)Command.PushMsg)]
    public partial class PushMsgNotice { }

    // 向用户推送连接关闭通知消息
    [Message((ushort)Command.Disconnect)]
    public partial class CloseConnectNotice { }

}
