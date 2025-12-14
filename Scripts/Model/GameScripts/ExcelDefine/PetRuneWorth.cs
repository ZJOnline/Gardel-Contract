using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetRuneWorth : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 稀有度  </summary>
        public int runerarity;
        /// <summary> 等级  </summary>
        public int runelvl;
        /// <summary> 符文出售  </summary>
        public List<List<int>> runesale;
        /// <summary> 描述文字  </summary>
        public int tip;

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
