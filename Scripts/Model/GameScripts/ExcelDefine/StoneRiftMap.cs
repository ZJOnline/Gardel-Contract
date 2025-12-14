using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class StoneRiftMap : ConfigBase
    {
        /// <summary> 地图模板id * </summary>
        public int id;
        /// <summary> 自己矿区模板  </summary>
        public List<int> selfpos;
        /// <summary> 世界矿区模板  </summary>
        public List<int> worldpos;
        /// <summary> 世界地图区域名字  </summary>
        public int worldname;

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
