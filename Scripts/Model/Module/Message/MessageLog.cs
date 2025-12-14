using ETModel.Proto;
using System.Collections.Generic;

namespace ETModel
{
    public static class MessageLog
    {
        private static readonly HashSet<ushort> _nonLogMessageSet = new HashSet<ushort>
        {
            MessageId.CS_ClientEventInvoke,
            MessageId.SC_BattleCmd,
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
            MessageId.SC_FrameData,
            MessageId.SC_JoinMistForest,
            MessageId.SC_LeaveMistForest,
        };

        public static bool IsNonWaitingMessage(ushort messageId)
        {
            return _nonWaitMessageSet.Contains(messageId);
        }
    }
}



