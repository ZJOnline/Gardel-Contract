using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetBackConfig : HotfixConfigBase
    {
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

        /// <summary> 回退资源  </summary>
        private bool isInit_resources;
        private List<List<int>> _resources;
        public List<List<int>> resources
        {
            get
            {
                if (!isInit_resources) { isInit_resources = true; _resources = GetIntList2("resources"); }
                return _resources;
            }
        }

        /// <summary> 返还的当前紫色宠物数量  </summary>
        private bool isInit_petcount;
        private int _petcount;
        public int petcount
        {
            get
            {
                if (!isInit_petcount) { isInit_petcount = true; _petcount = GetInt("petcount"); }
                return _petcount;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
