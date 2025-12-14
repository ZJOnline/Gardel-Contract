using FightLogic_Model.Scripts.Core.Math.FixedPoint;
/// <summary>
/// 战斗全局常量
/// </summary>
namespace FightLogic_Hotfix.Scripts.Data
{
    public static class GameDefine
    {
        /// <summary>
        /// 帧率
        /// </summary>
        public const int FramePerSecond = 10;
        /// <summary>
        /// 每帧时间
        /// </summary>
        public static readonly Fix64 TimePerFrame = 1 / (Fix64)FramePerSecond;
        
        public static bool OpenFightVisual = false;
    }
}
