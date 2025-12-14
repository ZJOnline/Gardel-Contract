using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_BangsDevicesConfig : HotfixConfigBase
    {
        /// <summary> 设备名 * </summary>
        private bool isInit_devicemodel;
        private string _devicemodel;
        public string devicemodel
        {
            get
            {
                if (!isInit_devicemodel) { isInit_devicemodel = true; _devicemodel = GetString("devicemodel"); }
                return _devicemodel;
            }
        }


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
