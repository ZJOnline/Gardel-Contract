using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_HelpPetCfg : HotfixConfigBase
    {
        /// <summary> id * </summary>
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

        /// <summary> 宠物id  </summary>
        private bool isInit_petcfgid;
        private int _petcfgid;
        public int petcfgid
        {
            get
            {
                if (!isInit_petcfgid) { isInit_petcfgid = true; _petcfgid = GetInt("petcfgid"); }
                return _petcfgid;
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

        /// <summary> 等级  </summary>
        private bool isInit_level;
        private int _level;
        public int level
        {
            get
            {
                if (!isInit_level) { isInit_level = true; _level = GetInt("level"); }
                return _level;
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
