using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class Head : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 资源名称  </summary>
        public string icon;
        /// <summary> 主界面资源名称  </summary>
        public string iconres;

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
