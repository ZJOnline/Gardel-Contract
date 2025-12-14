using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetBackConfig : ConfigBase
    {
        /// <summary> 品质  </summary>
        public int rarity;
        /// <summary> 种族  </summary>
        public int petclass;
        /// <summary> 回退资源  </summary>
        public List<List<int>> resources;
        /// <summary> 返还的当前紫色宠物数量  </summary>
        public int petcount;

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
