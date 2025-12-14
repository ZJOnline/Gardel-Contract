using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PatrolGreed : ConfigBase
    {
        /// <summary> 贪婪值 * </summary>
        public int greed;
        /// <summary> 收益提升*1000  </summary>
        public int earn;
        /// <summary> 怪物增强buffId  </summary>
        public int strengthen;
        /// <summary> 难度  </summary>
        public int difficulty;
        /// <summary> 千分比战力加成  </summary>
        public int abilityaddtion;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "greed":
					return greed;
				default:
					return null;
			}
		}
    }
}
