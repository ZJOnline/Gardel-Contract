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
    public struct CMD_Spring : IBattleCommandBase
    {
        private BattleCMD_FlickAway cmd;
        private MovableUnit target;

        public void Execute()
        {
            if (target != null)
            {
                AudioPlayer.PlaySFX(76, false);

                if (target.IsLocalUnit)
                    target.Spring(cmd.FlickTowards.ToVector2(), cmd.InitSpeed.NetInt2Flaot(), cmd.FilckTime.NetInt2Flaot());
            }
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_FlickAway.Parser.ParseFrom(cmdBytes);
            target = env.GetUnitById(cmd.TargetId) as MovableUnit;
            return this;
        }

        public string ToLog()
        {
            return $"弹开->target:{target.UnitId},content:{Dumper.DumpAsString(cmd)}";
        }
    }
}
