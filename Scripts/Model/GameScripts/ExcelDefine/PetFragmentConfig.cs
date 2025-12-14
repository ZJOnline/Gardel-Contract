using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetFragmentConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 物品名称  </summary>
        public int name;
        /// <summary> 资源名称1  </summary>
        public string icon1;
        /// <summary> 资源名称2  </summary>
        public string icon2;
        /// <summary> 物品描述  </summary>
        public int desc_tips;
        /// <summary> 品质  </summary>
        public int debrisrarity;
        /// <summary> 融合数量  </summary>
        public int amount;
        /// <summary> 宠物类型  </summary>
        public int debristype;
        /// <summary> 对应宠物图鉴id  </summary>
        public int petid;
        /// <summary> 宠物核心  </summary>
        public int petcore;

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
