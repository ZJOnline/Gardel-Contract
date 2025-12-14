using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaWinTask : ConfigBase
    {
        /// <summary> id(类型+道场+连胜次数) * </summary>
        public int id;
        /// <summary> 连胜次数  </summary>
        public int winning;
        /// <summary> 道场  </summary>
        public int sceneid;
        /// <summary> 类型(1每天，2每周)  </summary>
        public int type;
        /// <summary> 固定奖励(RewardId)  </summary>
        public int reward;
        /// <summary> 擂主十连特效1  </summary>
        public string deftenvfx1;
        /// <summary> 擂主十连特效2  </summary>
        public string deftenvfx2;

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
