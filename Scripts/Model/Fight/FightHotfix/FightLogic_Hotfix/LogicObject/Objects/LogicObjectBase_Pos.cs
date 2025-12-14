using FightLogic_Hotfix.Scripts.Battle.Map;
using FightLogic_Hotfix.Scripts.Data;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace FightLogic_Hotfix.Scripts.LogicObject
{
    public enum PosBoundType
    {
        None,
        X,
        Z,
        All,
    }

    public partial class LogicObjectBase
    {
        protected FixVector3 _logicPos;
        
        public void ChangePosSmooth(FixVector3 targetPos)
        {
            if (_logicPos != targetPos)
            {
                _logicPos = targetPos;
                CastEvent(LogicObjectEvent.LogicPosChangeSmooth);
            }
        }

        public void ChangePosSmooth(FixVector3 targetPos, Fix64 speed)
        {
            if (_logicPos != targetPos)
            {
                _logicPos = targetPos;
                CastEvent(LogicObjectEvent.LogicPosChangeSmooth, speed);
            }
        }

        /// <summary>
        /// 只设置逻辑坐标，不抛出事件更新表现坐标
        /// </summary>
        /// <param name="targetPos"></param>
        public void SetLogicPosOnly(FixVector3 targetPos)
        {
            if (_logicPos != targetPos)
            {
                _logicPos = targetPos;
            }
        }

        public FixVector3 LogicPos
        {
            get => _logicPos;
            set
            {
                if (_logicPos != value)
                {
                    _logicPos = value;
                    CastEvent(LogicObjectEvent.LogicPosChange);
                }
            }
        }

        public Fix64 LogicPosX
        {
            get
            {
                return _logicPos.x;
            }
            set
            {
                if (_logicPos.x != value)
                {
                    _logicPos.x = value;
                    CastEvent(LogicObjectEvent.LogicPosChange);
                }

            }
        }

        public Fix64 LogicPosZ
        {
            get
            {
                return _logicPos.z;
            }
            set
            {
                if (_logicPos.z != value)
                {
                    _logicPos.z = value;
                    CastEvent(LogicObjectEvent.LogicPosChange);
                }
            }
        }

        public IntVector2 TilePos
        {
            get
            {
                return _battleLogic.PathContext.GetTilePosByLogicPos(LogicPos);
            }
        }
    }
}
