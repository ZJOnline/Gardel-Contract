using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class RankRewardRangeConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 范围1  </summary>
        public int rangemin;
        /// <summary> 范围2  </summary>
        public int rangemax;
        /// <summary> 奖励  </summary>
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
