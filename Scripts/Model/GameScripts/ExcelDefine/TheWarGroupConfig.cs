using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class TheWarGroupConfig : ConfigBase
    {
        /// <summary> GroupId * </summary>
        public int groupid;
        /// <summary> 阵营名称  </summary>
        public int groupname;
        /// <summary> 阵营占领格背景图（敌方）  </summary>
        public string groupoccbg;
        /// <summary> 阵营小地图颜色（敌方）  </summary>
        public string groupocccolor;
        /// <summary> 阵营图标  </summary>
        public string groupicon;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "groupid":
					return groupid;
				default:
					return null;
			}
		}
    }
}
