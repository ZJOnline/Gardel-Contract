using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistMapConfig : ConfigBase
    {
        /// <summary> 地图ID * </summary>
        public int mapid;
        /// <summary> 地图阻挡信息1  </summary>
        public List<List<int>> mapblock;
        /// <summary> 地图阻挡信息2  </summary>
        public List<List<int>> mapblock1;
        /// <summary> 地图阻挡信息3  </summary>
        public List<List<int>> mapblock2;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "mapid":
					return mapid;
				default:
					return null;
			}
		}
    }
}
