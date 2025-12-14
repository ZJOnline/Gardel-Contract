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
    public struct CMD_Blink : IBattleCommandBase
    {
        private BattleCMD_Blink cmd;
        private MistUnit target;

        public void Execute()
        {
            if (target is MovableUnit moveUnit)
            {
                if (moveUnit.IsLocalUnit)
                {
                    moveUnit.AbortMove(MistMoveAbortReason.Blink);
                    moveUnit.Blink(cmd.BlinkDistance.NetInt2Flaot());
                }
            }
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_Blink.Parser.ParseFrom(cmdBytes);
            target = env.GetUnitById(cmd.TargetId);
            return this;
        }

        public string ToLog()
        {
            return $"闪现->target:{target.UnitId},Content:{Dumper.DumpAsString(cmd)}";
        }
    }
}

