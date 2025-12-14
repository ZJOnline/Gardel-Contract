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
    public struct CMD_UpdateBuff : IBattleCommandBase
    {
        private BattleCMD_UpdateBuff cmd;
        private PlayerUnit target;

        public void Execute()
        {
            if (target != null)
            {
                target.BuffSlot.UpdateBuff(cmd.BuffData);
            }
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_UpdateBuff.Parser.ParseFrom(cmdBytes);
            target = env.GetUnitById(cmd.BuffData.HostId) as PlayerUnit;
            return this;
        }

        public string ToLog()
        {
            return $"更新Buff->target:{target.UnitId},content:{Dumper.DumpAsString(cmd)}";
        }
    }
}
