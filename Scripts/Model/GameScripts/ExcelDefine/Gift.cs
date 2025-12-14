using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class Gift : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 礼包类型  </summary>
        public int type;
        /// <summary> 购买消耗  </summary>
        public List<int> consume;
        /// <summary> 任务奖励  </summary>
        public List<List<int>> reward;
        /// <summary> 限购次数  </summary>
        public int limit;
        /// <summary> vip经验  </summary>
        public int vipexp;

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
