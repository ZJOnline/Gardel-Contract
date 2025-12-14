using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetRarityConfig : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
        private bool isInit_key;
        private int _key;
        public int key
        {
            get
            {
                if (!isInit_key) { isInit_key = true; _key = GetInt("key"); }
                return _key;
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

        /// <summary> 数值模板  </summary>
        private bool isInit_propertymodel;
        private int _propertymodel;
        public int propertymodel
        {
            get
            {
                if (!isInit_propertymodel) { isInit_propertymodel = true; _propertymodel = GetInt("propertymodel"); }
                return _propertymodel;
            }
        }

        /// <summary> 怪物品质系数  </summary>
        private bool isInit_monsterfactor;
        private int _monsterfactor;
        public int monsterfactor
        {
            get
            {
                if (!isInit_monsterfactor) { isInit_monsterfactor = true; _monsterfactor = GetInt("monsterfactor"); }
                return _monsterfactor;
            }
        }

        /// <summary> 怪物固定属性  </summary>
        private bool isInit_monsterfixproperties;
        private List<List<int>> _monsterfixproperties;
        public List<List<int>> monsterfixproperties
        {
            get
            {
                if (!isInit_monsterfixproperties) { isInit_monsterfixproperties = true; _monsterfixproperties = GetIntList2("monsterfixproperties"); }
                return _monsterfixproperties;
            }
        }

        /// <summary> 宠物品质系数  </summary>
        private bool isInit_petfactor;
        private int _petfactor;
        public int petfactor
        {
            get
            {
                if (!isInit_petfactor) { isInit_petfactor = true; _petfactor = GetInt("petfactor"); }
                return _petfactor;
            }
        }

        /// <summary> 宠物固定属性  </summary>
        private bool isInit_petfixproperties;
        private List<List<int>> _petfixproperties;
        public List<List<int>> petfixproperties
        {
            get
            {
                if (!isInit_petfixproperties) { isInit_petfixproperties = true; _petfixproperties = GetIntList2("petfixproperties"); }
                return _petfixproperties;
            }
        }

        /// <summary> 达到的最大等级  </summary>
        private bool isInit_maxlvl;
        private int _maxlvl;
        public int maxlvl
        {
            get
            {
                if (!isInit_maxlvl) { isInit_maxlvl = true; _maxlvl = GetInt("maxlvl"); }
                return _maxlvl;
            }
        }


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
