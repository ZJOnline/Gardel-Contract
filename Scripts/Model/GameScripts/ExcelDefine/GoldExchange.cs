using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class GoldExchange : ConfigBase
    {
        /// <summary> 兑换次数 * </summary>
        public int exchangetimes;
        /// <summary> 兑换消耗的钻石  </summary>
        public int exneeddiamond;
        /// <summary> 1倍兑换参数时长（单位秒）  </summary>
        public int time;
        /// <summary> 是否有VIP加成  </summary>
        public bool vipaddtion;
        /// <summary> 多倍兑换消耗的钻石  </summary>
        public int multipleexneeddiamond;
        /// <summary> 倍数  </summary>
        public int multiplenumber;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "exchangetimes":
					return exchangetimes;
				default:
					return null;
			}
		}
    }
}
