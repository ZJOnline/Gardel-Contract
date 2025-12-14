using ETModel;
using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager.MistRule
{
    public class UniversalRule : MistRule
    {
        private Dictionary<EnumMistRuleKind, int> _dailyFreeTicketDic = new Dictionary<EnumMistRuleKind, int>();
        public override EnumMistRuleKind RuleType => EnumMistRuleKind.EmrkNull;

        public override void Init() { }

        public override void Loaded() { }

        public override void Unloaded() { }

        public override async ETTask UpdateRequest()
        {
            MessageSendHelper.SendById(MessageId.CS_UpdateMistTicket);
        }
        public override void Reset()
        {
            _dailyFreeTicketDic.Clear();
        }


        [MessageHandler(ETModel.Proto.MessageId.SC_UpdateMistTicket)]
        void OnReceiveUpdateMistBaseInfo(SC_UpdateMistTicket msg)
        {
            int count = msg.FreeTicket.Count;
            for (var i = 0; i < count; i++)
            {
                var rule = msg.RuleType[i];
                int num = msg.FreeTicket[i];
                _dailyFreeTicketDic[rule] = num;
                EventManager.Dispatch(HotfixEventId.MistDailyFreeEntryCountChanged, rule);
            }
        }

        public int GetDailyFreeEntryCount(EnumMistRuleKind rule)
        {
            if (_dailyFreeTicketDic.TryGetValue(rule, out int count))
            {
                return count;
            }
            return 0;
        }
    }
}
