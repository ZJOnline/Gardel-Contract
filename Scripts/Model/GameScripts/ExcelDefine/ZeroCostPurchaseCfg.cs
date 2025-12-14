using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ZeroCostPurchaseCfg : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 购买需求  </summary>
        public List<int> consume;
        /// <summary> 返还奖励  </summary>
        public List<List<int>> delayreward;
        /// <summary> 即得奖励  </summary>
        public List<int> instantreward;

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
