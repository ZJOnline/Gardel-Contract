using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Protobuf;
using ETModel.Proto;
using UnityEngine;

namespace GameClass
{
    public struct CMD_SnapShotList : IBattleCommandBase
    {
        private BattleCMD_SnapShotList m_snapList;
        private MistBattleEnvironment m_env;

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            m_snapList = BattleCMD_SnapShotList.Parser.ParseFrom(cmdBytes);
            m_env = env;

            return this;
        }

        public void Execute()
        {
            foreach (var snap in m_snapList.SnapShotList)
            {
                var target = m_env.GetUnitById(snap.UnitId) as MovableUnit;
                if (target != null)
                    target?.SetSnapShot(snap);
            }
        }

        public string ToLog()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var snap in m_snapList.SnapShotList)
            {
                sb.AppendLine($"id:{snap.UnitId},pos:{snap.Pos.X},{snap.Pos.Y}");
            }
            return sb.ToString();
        }
    }
}
