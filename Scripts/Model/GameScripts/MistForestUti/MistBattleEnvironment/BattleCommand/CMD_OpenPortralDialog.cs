using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Protobuf;
using ETModel.Proto;
using ETModel;

namespace GameClass
{
    public struct CMD_OpenPortralDialog : IBattleCommandBase
    {
        private BattleCMD_OpenDoor cmd;

        public void Execute()
        {
            MistBattleEnvironment.Instance.RaiseSwitchMap(cmd.NewMapId);
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_OpenDoor.Parser.ParseFrom(cmdBytes);
            return this;
        }

        public string ToLog()
        {
            return $"打开切换楼层对话框->content:{Dumper.DumpAsString(cmd)}";
        }
    }
}
