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
    public struct CMD_AddBuff : IBattleCommandBase
    {
        private BattleCMD_AddBuff cmd;
        private MistUnit target;

        public void Execute()
        {
            if (target != null)
            {
                target.BuffSlot.AddBuff(cmd.BuffData);
            }
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_AddBuff.Parser.ParseFrom(cmdBytes);
            target = env.GetUnitById(cmd.BuffData.HostId);
            return this;
        }

        public string ToLog()
        {
            return $"添加Buff->target:{target.UnitId},content:{Dumper.DumpAsString(cmd)}";
        }
    }
}
