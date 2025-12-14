using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Protobuf;
using ETModel.Proto;
using UnityEngine;
using ETModel;

namespace GameClass
{
    public struct CMD_BroadcastTips : IBattleCommandBase
    {
        private BattleCMD_BroacastTips cmd;
        private MistBattleEnvironment m_env;

        public void Execute()
        {
            m_env.BroacastTip(cmd.TipsType, cmd.TipsParams);
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_BroacastTips.Parser.ParseFrom(cmdBytes);
            m_env = env;
            return this;
        }

        public string ToLog()
        {
            return $"广播消息->Content:{Dumper.DumpAsString(cmd)}";
        }
    }
}
