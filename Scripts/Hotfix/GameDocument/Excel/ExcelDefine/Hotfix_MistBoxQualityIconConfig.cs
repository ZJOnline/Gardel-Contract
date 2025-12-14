using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistBoxQualityIconConfig : HotfixConfigBase
    {
        /// <summary> 宝箱质量 * </summary>
        private bool isInit_quality;
        private int _quality;
        public int quality
        {
            get
            {
                if (!isInit_quality) { isInit_quality = true; _quality = GetInt("quality"); }
                return _quality;
            }
        }

        /// <summary> 宝箱图标  </summary>
        private bool isInit_boxicon;
        private string _boxicon;
        public string boxicon
        {
            get
            {
                if (!isInit_boxicon) { isInit_boxicon = true; _boxicon = GetString("boxicon"); }
                return _boxicon;
            }
        }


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
