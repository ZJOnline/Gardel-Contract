using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class DailyFirstRecharge : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 额外探宝次数奖励的天数  </summary>
        public List<int> extratimesday;
        /// <summary> 宝塔奖励  </summary>
        public List<List<int>> towerreward;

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
