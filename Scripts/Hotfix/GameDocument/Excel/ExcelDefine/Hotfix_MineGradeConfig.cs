using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MineGradeConfig : HotfixConfigBase
    {
        /// <summary> 矿区等级 * </summary>
        private bool isInit_grade;
        private int _grade;
        public int grade
        {
            get
            {
                if (!isInit_grade) { isInit_grade = true; _grade = GetInt("grade"); }
                return _grade;
            }
        }

        /// <summary> 等级所需经验  </summary>
        private bool isInit_needexp;
        private int _needexp;
        public int needexp
        {
            get
            {
                if (!isInit_needexp) { isInit_needexp = true; _needexp = GetInt("needexp"); }
                return _needexp;
            }
        }

        /// <summary> 魔晶矿产量加成千分比  </summary>
        private bool isInit_plusfactor_type1;
        private int _plusfactor_type1;
        public int plusfactor_type1
        {
            get
            {
                if (!isInit_plusfactor_type1) { isInit_plusfactor_type1 = true; _plusfactor_type1 = GetInt("plusfactor_type1"); }
                return _plusfactor_type1;
            }
        }

        /// <summary> 铁钴矿产量加成千分比  </summary>
        private bool isInit_plusfactor_type2;
        private int _plusfactor_type2;
        public int plusfactor_type2
        {
            get
            {
                if (!isInit_plusfactor_type2) { isInit_plusfactor_type2 = true; _plusfactor_type2 = GetInt("plusfactor_type2"); }
                return _plusfactor_type2;
            }
        }

        /// <summary> 绿石矿产量加成千分比  </summary>
        private bool isInit_plusfactor_type3;
        private int _plusfactor_type3;
        public int plusfactor_type3
        {
            get
            {
                if (!isInit_plusfactor_type3) { isInit_plusfactor_type3 = true; _plusfactor_type3 = GetInt("plusfactor_type3"); }
                return _plusfactor_type3;
            }
        }

        /// <summary> 每日上限提高千分比  </summary>
        private bool isInit_dailylimitplusfactor;
        private int _dailylimitplusfactor;
        public int dailylimitplusfactor
        {
            get
            {
                if (!isInit_dailylimitplusfactor) { isInit_dailylimitplusfactor = true; _dailylimitplusfactor = GetInt("dailylimitplusfactor"); }
                return _dailylimitplusfactor;
            }
        }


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
