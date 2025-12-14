using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class SaleManGoodsCfg : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> shopShellId  </summary>
        public int shopshellid;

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
