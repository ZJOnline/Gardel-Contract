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
    public struct CMD_Clock : IBattleCommandBase
    {
        private BattleCMD_Clock cmd;

        public void Execute()
        {
            MistBattleEnvironment.Instance.LogicUpdateRemain = MistBattleEnvironment.LOGIC_UPDATE_TIME_REMAIN;
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_Clock.Parser.ParseFrom(cmdBytes);
            return this;
        }

        public string ToLog()
        {
            return $"续命 {Dumper.DumpAsString(cmd)}";
        }
    }
}
