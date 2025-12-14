using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ShuraArenaBossDamageReward : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 伤害阈值（低位包含）  </summary>
        public int damagel;
        /// <summary> 伤害阈值（高位不包含）  </summary>
        public int damageh;
        /// <summary> 奖励  </summary>
        public List<List<int>> reward;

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
