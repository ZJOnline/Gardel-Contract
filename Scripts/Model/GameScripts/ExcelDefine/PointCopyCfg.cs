using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PointCopyCfg : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 任务类型  </summary>
        public int missiontype;
        /// <summary> 战斗阵容  </summary>
        public int fightmakeid;
        /// <summary> 消耗道具数量  </summary>
        public int consume;
        /// <summary> 积分目标  </summary>
        public int pointtarget;
        /// <summary> 积分目标奖励  </summary>
        public List<List<int>> reward;
        /// <summary> 副本难度  </summary>
        public int fitdifficult;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "id":
					return id;
				default:
					return null;
			}
		}
    }
}
