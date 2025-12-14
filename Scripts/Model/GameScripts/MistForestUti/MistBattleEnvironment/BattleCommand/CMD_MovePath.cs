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
    public struct CMD_MovePath : IBattleCommandBase
    {
        private BattleCMD_MovePath cmd;
        private MovableUnit target;

        public void Execute()
        {
            target?.SetMoveTarget(cmd.CurrentPos,cmd.NextPosList);
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_MovePath.Parser.ParseFrom(cmdBytes);
            target = env.GetUnitById(cmd.TargetId) as MovableUnit;
            return this;
        }

        public string ToLog()
        {
            return $"设置路径点->target:{cmd.TargetId},content:{Dumper.DumpAsString(cmd)}";
        }
    }
}
