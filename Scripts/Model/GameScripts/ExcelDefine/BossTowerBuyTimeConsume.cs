using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class BossTowerBuyTimeConsume : ConfigBase
    {
        /// <summary> 购买次数 * </summary>
        public int id;
        /// <summary> 需要消耗  </summary>
        public List<int> consume;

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
