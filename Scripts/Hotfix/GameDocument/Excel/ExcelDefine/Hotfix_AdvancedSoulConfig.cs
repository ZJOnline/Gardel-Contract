using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_AdvancedSoulConfig : HotfixConfigBase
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

        /// <summary> 品质  </summary>
        private bool isInit_rarity;
        private int _rarity;
        public int rarity
        {
            get
            {
                if (!isInit_rarity) { isInit_rarity = true; _rarity = GetInt("rarity"); }
                return _rarity;
            }
        }

        /// <summary> 种族  </summary>
        private bool isInit_petclass;
        private int _petclass;
        public int petclass
        {
            get
            {
                if (!isInit_petclass) { isInit_petclass = true; _petclass = GetInt("petclass"); }
                return _petclass;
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
