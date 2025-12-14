using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrazyDuelReward : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 积分下限  </summary>
        public int lowerlimit;
        /// <summary> 积分上限  </summary>
        public int upperlimit;
        /// <summary> 固定奖励  </summary>
        public List<List<int>> reward;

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
