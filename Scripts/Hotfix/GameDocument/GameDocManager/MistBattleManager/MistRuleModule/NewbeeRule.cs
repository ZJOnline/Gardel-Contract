using ETModel;
using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager.MistRule
{
    public class NewbeeRule : MistRule
    {
        public override EnumMistRuleKind RuleType => EnumMistRuleKind.EmrkNewbee;

        public override void Init() { }

        public override void Loaded()
        {
            LootPack.Reset();
        }

        public override void Unloaded()
        {
        }

        public override async ETTask UpdateRequest() { }
        public override void Reset() { }
    }
}
