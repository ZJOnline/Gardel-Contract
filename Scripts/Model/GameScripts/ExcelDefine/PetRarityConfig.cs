using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetRarityConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int key;
        /// <summary> 品质  </summary>
        public int rarity;
        /// <summary> 数值模板  </summary>
        public int propertymodel;
        /// <summary> 怪物品质系数  </summary>
        public int monsterfactor;
        /// <summary> 怪物固定属性  </summary>
        public List<List<int>> monsterfixproperties;
        /// <summary> 宠物品质系数  </summary>
        public int petfactor;
        /// <summary> 宠物固定属性  </summary>
        public List<List<int>> petfixproperties;
        /// <summary> 达到的最大等级  </summary>
        public int maxlvl;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "key":
					return key;
				default:
					return null;
			}
		}
    }
}
