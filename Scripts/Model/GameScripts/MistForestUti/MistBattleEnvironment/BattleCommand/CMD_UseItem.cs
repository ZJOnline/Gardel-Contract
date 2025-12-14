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
    public struct CMD_UseItem : IBattleCommandBase
    {
        private BattleCMD_UseItem cmd;
        private MistUnit target;

        public void Execute()
        {
            if(target!=null)
            {
                target.RaiseItemUsed(cmd.ItemCfgId);
            }
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_UseItem.Parser.ParseFrom(cmdBytes);
            target = env.GetUnitById(cmd.TargetId);
            return this;
        }

        public string ToLog()
        {
            return $"使用道具->target:{target.UnitId},content:{Dumper.DumpAsString(cmd)}";
        }
    }
}
