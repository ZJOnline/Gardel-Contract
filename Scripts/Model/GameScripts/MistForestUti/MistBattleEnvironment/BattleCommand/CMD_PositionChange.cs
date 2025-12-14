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
    public struct CMD_PositionChange : IBattleCommandBase
    {
        private BattleCMD_ChangePos cmd;
        private MistUnit target;

        public void Execute()
        {
            if (target != null)
            {
                if (target is MovableUnit moveUnit)
                {
                    moveUnit.Toward = cmd.Towards.ToVector2();
                    moveUnit.AbortMove(MistMoveAbortReason.PositionChange);
                }
                target.Position = MistUnit.ServerPos2LogicPos(cmd.Pos);
            }
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_ChangePos.Parser.ParseFrom(cmdBytes);
            target = env.GetUnitById(cmd.TargetId);
            return this;
        }

        public string ToLog()
        {
            return $"位置变化->Target:{target.UnitId},Content:{Dumper.DumpAsString(cmd)}";
        }
    }
}

