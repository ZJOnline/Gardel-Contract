using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaHonorHisCfg : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 标题  </summary>
        public int title;
        /// <summary> 图标  </summary>
        public string icon;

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
