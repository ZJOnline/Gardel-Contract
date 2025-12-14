using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetGemConfigAdvance : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
        private bool isInit_id;
        private string _id;
        public string id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetString("id"); }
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

        /// <summary> 基础附加属性  </summary>
        private bool isInit_advanceproperties;
        private List<List<int>> _advanceproperties;
        public List<List<int>> advanceproperties
        {
            get
            {
                if (!isInit_advanceproperties) { isInit_advanceproperties = true; _advanceproperties = GetIntList2("advanceproperties"); }
                return _advanceproperties;
            }
        }

        /// <summary> 进阶资源消耗  </summary>
        private bool isInit_advancesourceconsume;
        private List<List<int>> _advancesourceconsume;
        public List<List<int>> advancesourceconsume
        {
            get
            {
                if (!isInit_advancesourceconsume) { isInit_advancesourceconsume = true; _advancesourceconsume = GetIntList2("advancesourceconsume"); }
                return _advancesourceconsume;
            }
        }

        /// <summary> 进阶宝石消耗  </summary>
        private bool isInit_advancegemconsume;
        private List<List<int>> _advancegemconsume;
        public List<List<int>> advancegemconsume
        {
            get
            {
                if (!isInit_advancegemconsume) { isInit_advancegemconsume = true; _advancegemconsume = GetIntList2("advancegemconsume"); }
                return _advancegemconsume;
            }
        }

        /// <summary> 宝石出售（还原）  </summary>
        private bool isInit_gemsale;
        private List<List<int>> _gemsale;
        public List<List<int>> gemsale
        {
            get
            {
                if (!isInit_gemsale) { isInit_gemsale = true; _gemsale = GetIntList2("gemsale"); }
                return _gemsale;
            }
        }

        /// <summary> （还原）宝石出售消耗（降阶）  </summary>
        private bool isInit_gemsaleconsume;
        private List<int> _gemsaleconsume;
        public List<int> gemsaleconsume
        {
            get
            {
                if (!isInit_gemsaleconsume) { isInit_gemsaleconsume = true; _gemsaleconsume = GetIntList("gemsaleconsume"); }
                return _gemsaleconsume;
            }
        }

        /// <summary> 出售宝石获得  </summary>
        private bool isInit_gemsellreward;
        private List<List<int>> _gemsellreward;
        public List<List<int>> gemsellreward
        {
            get
            {
                if (!isInit_gemsellreward) { isInit_gemsellreward = true; _gemsellreward = GetIntList2("gemsellreward"); }
                return _gemsellreward;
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
