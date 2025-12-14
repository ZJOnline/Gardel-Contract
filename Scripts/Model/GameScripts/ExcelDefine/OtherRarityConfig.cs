using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class OtherRarityConfig : ConfigBase
    {
        /// <summary> 奖励枚举 * </summary>
        public int id;
        /// <summary> 品质  </summary>
        public int rarity;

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
