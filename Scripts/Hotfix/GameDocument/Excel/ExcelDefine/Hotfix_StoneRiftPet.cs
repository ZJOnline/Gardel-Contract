using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_StoneRiftPet : HotfixConfigBase
    {
        /// <summary> 宠物阵营 * </summary>
        private bool isInit_pettype;
        private int _pettype;
        public int pettype
        {
            get
            {
                if (!isInit_pettype) { isInit_pettype = true; _pettype = GetInt("pettype"); }
                return _pettype;
            }
        }

        /// <summary> 功能效果  </summary>
        private bool isInit_function;
        private int _function;
        public int function
        {
            get
            {
                if (!isInit_function) { isInit_function = true; _function = GetInt("function"); }
                return _function;
            }
        }

        /// <summary> 品质提升效果  </summary>
        private bool isInit_ritygain;
        private List<List<int>> _ritygain;
        public List<List<int>> ritygain
        {
            get
            {
                if (!isInit_ritygain) { isInit_ritygain = true; _ritygain = GetIntList2("ritygain"); }
                return _ritygain;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "pettype":
					return pettype;
				default:
					return null;
			}
		}
    }
}
