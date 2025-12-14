using FightLogic_Hotfix.Scripts.LogicObject;

namespace FightLogic_Hotfix.Scripts.Data.LogicData
{
    public abstract class LogicDataBase
    {
        /// <summary>
        /// 阵营
        /// </summary>
        public CampEnum camp = CampEnum.Blue;

        public abstract LogicObjectType type { get; }
    }
}
