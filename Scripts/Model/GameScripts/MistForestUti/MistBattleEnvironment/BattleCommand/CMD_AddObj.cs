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
    public struct CMD_AddObj : IBattleCommandBase
    {
        private BattleCMD_AddObj cmd;
        private MistBattleEnvironment m_env;

        public void Execute()
        {
            foreach (var meta in cmd.ObjsMetaData)
            {
                long visiblePlayerUnitId = MistBattleEnvironment.Instance.GetProperty(meta, MistUnitPropTypeEnum.MuptVisiblePlayerUnitId);
                if (visiblePlayerUnitId <= 0 || visiblePlayerUnitId == MistBattleEnvironment.Instance.LocalPlayer.UnitId)
                {
                    m_env.UnitSystem.AddNewUnit(meta);
                }
            }
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_AddObj.Parser.ParseFrom(cmdBytes);
            m_env = env;
            return this;
        }

        public string ToLog()
        {
            return $"创建对象->Content:{Dumper.DumpAsString(cmd)}";
        }
    }
}
