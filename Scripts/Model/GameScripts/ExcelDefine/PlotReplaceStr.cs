using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PlotReplaceStr : ConfigBase
    {
        /// <summary> 剧情Id * </summary>
        public string id;
        /// <summary> 性别  </summary>
        public int male;
        /// <summary> 性别  </summary>
        public int female;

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
