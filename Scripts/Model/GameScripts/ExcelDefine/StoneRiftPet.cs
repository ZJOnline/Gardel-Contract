using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class StoneRiftPet : ConfigBase
    {
        /// <summary> 宠物阵营 * </summary>
        public int pettype;
        /// <summary> 功能效果  </summary>
        public int function;
        /// <summary> 品质提升效果  </summary>
        public List<List<int>> ritygain;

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
