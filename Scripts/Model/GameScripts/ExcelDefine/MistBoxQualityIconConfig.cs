using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistBoxQualityIconConfig : ConfigBase
    {
        /// <summary> 宝箱质量 * </summary>
        public int quality;
        /// <summary> 宝箱图标  </summary>
        public string boxicon;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "quality":
					return quality;
				default:
					return null;
			}
		}
    }
}
