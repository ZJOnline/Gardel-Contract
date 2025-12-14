using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class StoneRiftLevel : ConfigBase
    {
        /// <summary> 难度 * </summary>
        public int level;
        /// <summary> 升级到下一级经验  </summary>
        public int upexp;
        /// <summary> 货币A上限  </summary>
        public int currencyamax;
        /// <summary> 解锁科技  </summary>
        public List<int> unlockscience;
        /// <summary> 产出提升  </summary>
        public int outputup;
        /// <summary> 催化消耗  </summary>
        public List<int> recoveryconsume;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "level":
					return level;
				default:
					return null;
			}
		}
    }
}
