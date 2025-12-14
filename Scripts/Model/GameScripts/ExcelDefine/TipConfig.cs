using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TipConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public string id;
        /// <summary> 提示标题  </summary>
        public int title;
        /// <summary> 提示类容  </summary>
        public int tip;
        /// <summary> 介绍  </summary>
        public string introduce;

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
