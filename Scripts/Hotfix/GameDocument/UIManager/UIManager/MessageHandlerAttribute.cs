using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix
{
    /// <summary>
    /// 可用于注册消息处理函数,在Manager类Init时自动注册
    /// </summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
    public class MessageHandlerAttribute : Attribute
    {
        public ushort MsgId { get; private set; }

        public MessageHandlerAttribute(ushort msgId)
        {
            MsgId = msgId;
        }
    }
}
