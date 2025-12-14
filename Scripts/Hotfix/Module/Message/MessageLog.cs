using ETHotfix.Proto;
using System.Collections.Generic;
namespace ETHotfix
{
    public static class MessageLog
    {
        private static readonly HashSet<ushort> _nonLogMessageSet = new HashSet<ushort>
        {

        };

        public static void LogMsg(ushort messageId, object message)
        {
            if (!_nonLogMessageSet.Contains(messageId))
            {
                Log.Msg(message);
            }
        }

        private static readonly HashSet<ushort> _nonWaitMessageSet = new HashSet<ushort>
        {
            MessageId.SC_Ping,
            MessageId.SC_PetRuneLvlUp,
            MessageId.SC_HeartChatServices,
         
        };

        public static bool IsNonWaitingMessage(ushort messageId)
        {
            return _nonWaitMessageSet.Contains(messageId);
        }
    }
}

