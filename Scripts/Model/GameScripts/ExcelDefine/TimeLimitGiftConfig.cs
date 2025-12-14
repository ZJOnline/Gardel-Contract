using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TimeLimitGiftConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 名称  </summary>
        public int name;
        /// <summary> 描述  </summary>
        public int desc;
        /// <summary> 超值率  </summary>
        public int rate;
        /// <summary> 类型  </summary>
        public int type;
        /// <summary> 礼包价格原价  </summary>
        public List<int> discount;
        /// <summary> 礼包价格  </summary>
        public List<int> price;
        /// <summary> 礼包奖励  </summary>
        public int reward;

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
