using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetGemConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
        private bool isInit_id;
        private int _id;
        public int id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetInt("id"); }
                return _id;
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

        /// <summary> 显示品质  </summary>
        private bool isInit_rarity_hight;
        private int _rarity_hight;
        public int rarity_hight
        {
            get
            {
                if (!isInit_rarity_hight) { isInit_rarity_hight = true; _rarity_hight = GetInt("rarity_hight"); }
                return _rarity_hight;
            }
        }

        /// <summary> 宝石类型  </summary>
        private bool isInit_gemtype;
        private int _gemtype;
        public int gemtype
        {
            get
            {
                if (!isInit_gemtype) { isInit_gemtype = true; _gemtype = GetInt("gemtype"); }
                return _gemtype;
            }
        }

        /// <summary> 宝石精炼等级  </summary>
        private bool isInit_lv;
        private int _lv;
        public int lv
        {
            get
            {
                if (!isInit_lv) { isInit_lv = true; _lv = GetInt("lv"); }
                return _lv;
            }
        }

        /// <summary> 宝石星级  </summary>
        private bool isInit_star;
        private int _star;
        public int star
        {
            get
            {
                if (!isInit_star) { isInit_star = true; _star = GetInt("star"); }
                return _star;
            }
        }

        /// <summary> 精炼最高等级  </summary>
        private bool isInit_maxlv;
        private int _maxlv;
        public int maxlv
        {
            get
            {
                if (!isInit_maxlv) { isInit_maxlv = true; _maxlv = GetInt("maxlv"); }
                return _maxlv;
            }
        }

        /// <summary> 进阶所需玩家等级  </summary>
        private bool isInit_advanceneedplayerlv;
        private int _advanceneedplayerlv;
        public int advanceneedplayerlv
        {
            get
            {
                if (!isInit_advanceneedplayerlv) { isInit_advanceneedplayerlv = true; _advanceneedplayerlv = GetInt("advanceneedplayerlv"); }
                return _advanceneedplayerlv;
            }
        }

        /// <summary> 精炼所需品质  </summary>
        private bool isInit_uplvneedrarity;
        private int _uplvneedrarity;
        public int uplvneedrarity
        {
            get
            {
                if (!isInit_uplvneedrarity) { isInit_uplvneedrarity = true; _uplvneedrarity = GetInt("uplvneedrarity"); }
                return _uplvneedrarity;
            }
        }

        /// <summary> 精炼所需星级  </summary>
        private bool isInit_uplvneedstar;
        private int _uplvneedstar;
        public int uplvneedstar
        {
            get
            {
                if (!isInit_uplvneedstar) { isInit_uplvneedstar = true; _uplvneedstar = GetInt("uplvneedstar"); }
                return _uplvneedstar;
            }
        }

        /// <summary> 基础属性  </summary>
        private bool isInit_baseproperties;
        private List<List<int>> _baseproperties;
        public List<List<int>> baseproperties
        {
            get
            {
                if (!isInit_baseproperties) { isInit_baseproperties = true; _baseproperties = GetIntList2("baseproperties"); }
                return _baseproperties;
            }
        }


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
