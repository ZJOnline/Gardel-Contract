using Excel;

namespace ETHotfix
{
    public class MistLevelInfo
    {
        private MistWorldMapConfig m_conf;

        public int Level => m_conf.level;
        public string LevelName => GameDocument.Instance.StrLib[m_conf.mapname];
        public int BattlePower => m_conf.battlepower;

        public MistLevelInfo(MistWorldMapConfig conf)
        {
            m_conf = conf;
        }
    }
}
