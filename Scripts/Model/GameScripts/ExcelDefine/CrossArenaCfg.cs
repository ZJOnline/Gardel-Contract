using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaCfg : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 所有任务  </summary>
        public List<int> mission;
        /// <summary> 积分奖励  </summary>
        public List<int> awardgrade;
        /// <summary> 每周宝箱可领数量  </summary>
        public int weekboxgetnum;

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
