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
    public struct CMD_BOSSTime : IBattleCommandBase
    {
        private BattleCMD_ShowBossTime cmd;
        private MistBattleEnvironment env;
        public void Execute()
        {
            env.BossKeyReleativeTime = cmd.ShowBossTime / 1000f;
            env.BossKeyState = cmd.BossKeyState;
            env.BossTimePaused = cmd.WaitBossBattleStatePause;
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_ShowBossTime.Parser.ParseFrom(cmdBytes);
            this.env = env;
            return this;
        }

        public string ToLog()
        {
            return $"Boss倒计时更新->Content:{Dumper.DumpAsString(cmd)}";
        }
    }
}

