using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class AdvancedSoulConfig : ConfigBase
    {
        /// <summary> 物品id * </summary>
        public int itemid;
        /// <summary> 品质  </summary>
        public int rarity;
        /// <summary> 种族  </summary>
        public int petclass;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "itemid":
					return itemid;
				default:
					return null;
			}
		}
    }
}
