using ETModel;
using ETModel.Proto;
using GameClass;
using Google.Protobuf;
namespace GameClass
{
    public struct CMD_UpdateComplexProperty : IBattleCommandBase
    {
        private BattleCMD_UpdateComplexProperty cmd;
        private MistUnit target;
        public void Execute()
        {
            target?.UpdateComplexProperty(cmd.UpdateType, cmd.ComplexKeys, cmd.ComplexValues);
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            cmd = BattleCMD_UpdateComplexProperty.Parser.ParseFrom(cmdBytes);
            target = env.GetUnitById(cmd.TargetUnitID);
            return this;
        }

        public string ToLog()
        {
            return $"复杂属性变化->target:{cmd.TargetUnitID},content:{Dumper.DumpAsString(cmd)}";
        }
    }
}