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
    public struct CMD_RemoveBuff : IBattleCommandBase
    {
        private BattleCMD_RemoveBuff cmd;
        private PlayerUnit target;

        public void Execute()
        {
            if (target != null)
            {
                target.BuffSlot.RemoveBuff(cmd.BuffId);
            }
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_RemoveBuff.Parser.ParseFrom(cmdBytes);
            target = env.GetUnitById(cmd.TargetId) as PlayerUnit;
            return this;
        }

        public string ToLog()
        {
            if (target != null)
                return $"移除Buff->target:{target.UnitId},content:{Dumper.DumpAsString(cmd)}";
            else
                return default;
        }
    }
}
