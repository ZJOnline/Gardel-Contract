using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CumuSignIn : ConfigBase
    {
        /// <summary> 天数 * </summary>
        public int days;
        /// <summary> 奖励  </summary>
        public List<List<int>> rewards;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "days":
					return days;
				default:
					return null;
			}
		}
    }
}
