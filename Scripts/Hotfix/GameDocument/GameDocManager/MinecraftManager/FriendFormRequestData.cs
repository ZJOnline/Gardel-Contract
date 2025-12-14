using ETHotfix.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    /// <summary> 好友助阵请求 </summary>
    public class FriendFormRequestData
    {
        /// <summary> 发起方 </summary>
        public long Requester;
        /// <summary> 处理方 </summary>
        public long Handler;
        /// <summary> 请求状态 </summary>
        public RequestState State;

        public string MessageContent => GameDocument.Instance.StrLib[2169];

        public void AcceptOrRefuse(bool accept)
        {
            if (GameDocument.Instance.PlayerManager.PlayerIdInLong != Handler) return;

            CS_ResponseOfFriendHelp msg = new CS_ResponseOfFriendHelp
            {
                WillHelp = accept,
                FriendIdx = Requester.ToString()
            };
            MessageSendHelper.Send(msg);
            State = accept ? RequestState.Accept : RequestState.Refuse;
        }

        public enum RequestState
        {
            Idle, Accept, Refuse, Occupied
        }
    }
}
