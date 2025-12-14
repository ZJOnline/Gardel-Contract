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
    public struct CMD_TriggerEffect : IBattleCommandBase
    {
        private BattleCMD_TriggerEffect cmd;
        private MistBattleEnvironment m_env;

        public void Execute()
        {
            if (cmd != null)
            {
                for (int i = 0; i < cmd.EffectHosts.Count; i++)
                {
                    var unit = m_env.GetUnitById(cmd.EffectHosts[i]);
                    if (unit != null)
                    {
                        unit.BuffSlot.TriggerEffect(cmd.TriggerId[i], 0);
                    }
                }
            }
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            m_env = env;
            cmd = BattleCMD_TriggerEffect.Parser.ParseFrom(cmdBytes);
            return this;
        }

        public string ToLog()
        {
            return $"触发特效,content:{Dumper.DumpAsString(cmd)}";
        }
    }
}
