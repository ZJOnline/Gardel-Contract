using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistTrapConfig : ConfigBase
    {
        /// <summary> 陷阱枚举 * </summary>
        public int traptype;
        /// <summary> 陷阱名称  </summary>
        public int trapname;
        /// <summary> 陷阱品质  </summary>
        public int trapquality;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "traptype":
					return traptype;
				default:
					return null;
			}
		}
    }
}
