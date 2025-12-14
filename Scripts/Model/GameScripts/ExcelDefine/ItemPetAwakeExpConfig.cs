using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ItemPetAwakeExpConfig : ConfigBase
    {
        /// <summary> 物品id * </summary>
        public int itemid;
        /// <summary> 属性类型  </summary>
        public int propertytype;
        /// <summary> 增加的属性  </summary>
        public List<int> property;
        /// <summary> 兑换经验  </summary>
        public int exp;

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
