using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class BuyVipConfig : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 描述  </summary>
        public int desc;
        /// <summary> 看批注  </summary>
        public int missiontype;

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
