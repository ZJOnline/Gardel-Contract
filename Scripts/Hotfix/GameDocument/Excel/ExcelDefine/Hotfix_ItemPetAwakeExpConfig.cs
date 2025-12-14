using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ItemPetAwakeExpConfig : HotfixConfigBase
    {
        /// <summary> 物品id * </summary>
        private bool isInit_itemid;
        private int _itemid;
        public int itemid
        {
            get
            {
                if (!isInit_itemid) { isInit_itemid = true; _itemid = GetInt("itemid"); }
                return _itemid;
            }
        }

        /// <summary> 属性类型  </summary>
        private bool isInit_propertytype;
        private int _propertytype;
        public int propertytype
        {
            get
            {
                if (!isInit_propertytype) { isInit_propertytype = true; _propertytype = GetInt("propertytype"); }
                return _propertytype;
            }
        }

        /// <summary> 增加的属性  </summary>
        private bool isInit_property;
        private List<int> _property;
        public List<int> property
        {
            get
            {
                if (!isInit_property) { isInit_property = true; _property = GetIntList("property"); }
                return _property;
            }
        }

        /// <summary> 兑换经验  </summary>
        private bool isInit_exp;
        private int _exp;
        public int exp
        {
            get
            {
                if (!isInit_exp) { isInit_exp = true; _exp = GetInt("exp"); }
                return _exp;
            }
        }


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
