using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class NoviceCredit : ConfigBase
    {
        /// <summary> 积分 * </summary>
        public int points;
        /// <summary> 奖励  </summary>
        public List<int> award;
        /// <summary> 预制皮肤  </summary>
        public string prefabskin;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "points":
					return points;
				default:
					return null;
			}
		}
    }
}
