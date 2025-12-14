using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MainLineNodeShowReward : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 展示奖励  </summary>
        public List<int> onshowreward;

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
