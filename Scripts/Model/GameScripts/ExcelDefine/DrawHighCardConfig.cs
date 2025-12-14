using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class DrawHighCardConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 奖励品质  </summary>
        public int quality;
        /// <summary> 获得物品  </summary>
        public List<int> rewards;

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
