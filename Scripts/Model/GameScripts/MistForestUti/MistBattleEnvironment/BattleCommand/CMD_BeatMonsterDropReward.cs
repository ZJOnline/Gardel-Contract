using ETModel;
using ETModel.Proto;
using Google.Protobuf;
namespace GameClass
{
    public struct CMD_BeatMonsterDropReward : IBattleCommandBase
    {
        private BattleCMD_ExplodeReward cmd;
        private MistBattleEnvironment m_env;
        public void Execute()
        {
            m_env.ExplodeRewards(cmd);
        }

        public IBattleCommandBase Parse(ByteString cmdBytes, MistBattleEnvironment env)
        {
            m_env = env;
            cmd = BattleCMD_ExplodeReward.Parser.ParseFrom(cmdBytes);
            return this;
        }

        public string ToLog()
        {
            return $"打怪爆装备,content:{Dumper.DumpAsString(cmd)}";
        }
    }
}
