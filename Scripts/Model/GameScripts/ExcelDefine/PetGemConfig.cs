using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetGemConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 品质  </summary>
        public int rarity;
        /// <summary> 显示品质  </summary>
        public int rarity_hight;
        /// <summary> 宝石类型  </summary>
        public int gemtype;
        /// <summary> 宝石精炼等级  </summary>
        public int lv;
        /// <summary> 宝石星级  </summary>
        public int star;
        /// <summary> 精炼最高等级  </summary>
        public int maxlv;
        /// <summary> 进阶所需玩家等级  </summary>
        public int advanceneedplayerlv;
        /// <summary> 精炼所需品质  </summary>
        public int uplvneedrarity;
        /// <summary> 精炼所需星级  </summary>
        public int uplvneedstar;
        /// <summary> 基础属性  </summary>
        public List<List<int>> baseproperties;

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
