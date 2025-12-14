using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MineGradeConfig : ConfigBase
    {
        /// <summary> 矿区等级 * </summary>
        public int grade;
        /// <summary> 等级所需经验  </summary>
        public int needexp;
        /// <summary> 魔晶矿产量加成千分比  </summary>
        public int plusfactor_type1;
        /// <summary> 铁钴矿产量加成千分比  </summary>
        public int plusfactor_type2;
        /// <summary> 绿石矿产量加成千分比  </summary>
        public int plusfactor_type3;
        /// <summary> 每日上限提高千分比  </summary>
        public int dailylimitplusfactor;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "grade":
					return grade;
				default:
					return null;
			}
		}
    }
}
