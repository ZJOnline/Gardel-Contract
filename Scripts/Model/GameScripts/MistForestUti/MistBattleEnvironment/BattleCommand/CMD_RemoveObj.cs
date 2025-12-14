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
    public struct CMD_RemoveObj : IBattleCommandBase
    {
        private BattleCMD_RemoveObj cmd;
        private MistBattleEnvironment m_env;

        public void Execute()
        {
            foreach (var unitId in cmd.ObjIds)
            {
                m_env.UnitSystem.RemoveUnit(unitId, true);
            }
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_RemoveObj.Parser.ParseFrom(cmdBytes);
            m_env = env;
            return this;
        }

        public string ToLog()
        {
            return $"移除对象->content:{Dumper.DumpAsString(cmd)}";
        }
    }
}
