using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetRuneBlessRatingCfg : ConfigBase
    {
        /// <summary> 键 * </summary>
        public int id;
        /// <summary> 符文品质  </summary>
        public int runerarity;
        /// <summary> 祝福评级  </summary>
        public int blesslevel;
        /// <summary> 提供基础属性  </summary>
        public int offerproperty;
        /// <summary> 提供额外基础属性提示  </summary>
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
