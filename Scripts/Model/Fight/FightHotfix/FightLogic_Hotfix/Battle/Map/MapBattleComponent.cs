using ETModel;
using FightLogic_Hotfix.Scripts.Core.Config;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace FightLogic_Hotfix.Scripts.Battle.Map
{
    /// <summary>
    /// 战斗地图相关数据
    /// </summary>
    public class MapBattleComponent : BattleComponentBase
    {
        private int _fightMapId;
        private FightMapInfo _fightMapInfo;
        private Fix64 _basement1X;//基地1位置
        private Fix64 _basement2X;//基地2位置

        private FixVector3 _basement1Pos;
        private FixVector3 _basement2Pos;

        private PathContext _pathContext;

        protected override void OnInit()
        {
            _pathContext = new PathContext(_battleLogic);
        }

        protected override void OnDispose()
        {
            _fightMapId = 0;
            _fightMapInfo = null;
            _pathContext?.Dispose();
            _pathContext = null;
        }

        public void SetMap(int fightMapId)
        {
            _fightMapId = fightMapId > 0 ? fightMapId : 10001;
            _pathContext.SetMap(_fightMapId);
            _fightMapInfo = LogicConfigManager.Instance.GetJsonConfig<FightMapInfo>(_fightMapId);
            _basement1X = (Fix64)_fightMapInfo.basementX1;
            _basement2X = (Fix64)_fightMapInfo.basementX2;
            _basement1Pos = new FixVector3(_basement1X, Fix64.Zero, (Fix64)_fightMapInfo.basementY1 * FightMapSetting.XZ_RATIO);
            _basement2Pos = new FixVector3(_basement2X, Fix64.Zero, (Fix64)_fightMapInfo.basementY2 * FightMapSetting.XZ_RATIO);
        }

        

        public Fix64 Basement1PosX => _basement1X;
        public Fix64 Basement2PosX => _basement2X;

        public FixVector3 Basement1Pos => _basement1Pos;
        public FixVector3 Basement2Pos => _basement2Pos;
        public FightMapInfo MapInfo => _fightMapInfo;

        public PathContext PathContext => _pathContext;
    }
}
