using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class BangsDevicesConfig : ConfigBase
    {
        /// <summary> 设备名 * </summary>
        public string devicemodel;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "devicemodel":
					return devicemodel;
				default:
					return null;
			}
		}
    }
}
