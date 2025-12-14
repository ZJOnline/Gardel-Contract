using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MaxValueCfg : ConfigBase
    {
        /// <summary> 段位 * </summary>
        public int id;
        /// <summary> 宠物等级  </summary>
        public int petlvl;
        /// <summary> 宠物品质  </summary>
        public int petrarity;
        /// <summary> 进化等级  </summary>
        public int petevolvelv;
        /// <summary> 宠物品质  </summary>
        public int pettype;
        /// <summary> 职业  </summary>
        public int petclass;
        /// <summary> 核心魔灵  </summary>
        public int petcore;
        /// <summary> 宠物id最大值  </summary>
        public int petmaxid;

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
