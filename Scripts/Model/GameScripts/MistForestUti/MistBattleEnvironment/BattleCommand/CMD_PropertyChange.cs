using ETModel;
using ETModel.Proto;
using Google.Protobuf;

namespace GameClass
{
    public struct CMD_PropertyChange : IBattleCommandBase
    {
        private BattleCMD_PropertyChange cmd;
        private MistUnit target;

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_PropertyChange.Parser.ParseFrom(cmdBytes);
            target = env.GetUnitById(cmd.TargetUnitID);
            return this;
        }
        public void Execute()
        {
            target?.SetPropertyValue(cmd.PropertyType, cmd.NewValue);
        }

        public string ToLog()
        {
            return $"属性变化->target:{cmd.TargetUnitID},content:{Dumper.DumpAsString(cmd)}";
        }
    }
}
