using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class RankRewardTargetConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 奖励  </summary>
        public List<List<int>> reward;
        /// <summary> 目标描述  </summary>
        public int targetdes;
        /// <summary> 目标值  </summary>
        public int targetvalue;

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
