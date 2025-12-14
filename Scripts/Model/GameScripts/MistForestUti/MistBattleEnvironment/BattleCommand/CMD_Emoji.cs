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
    public struct CMD_Emoji : IBattleCommandBase
    {
        private BattleCMD_Emoji cmd;
        private MistUnit target;

        public void Execute()
        {
            target.ShowText(cmd.EmojiId);
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_Emoji.Parser.ParseFrom(cmdBytes);
            target = env.GetUnitById(cmd.TargetId);
            return this;
        }

        public string ToLog()
        {
            if (target != null)
                return $"显示表情->target:{target.UnitId},content:{Dumper.DumpAsString(cmd)}";
            else
                return default;
        }
    }
}
