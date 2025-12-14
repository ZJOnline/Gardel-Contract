using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistMapConfig : HotfixConfigBase
    {
        /// <summary> 地图ID * </summary>
        private bool isInit_mapid;
        private int _mapid;
        public int mapid
        {
            get
            {
                if (!isInit_mapid) { isInit_mapid = true; _mapid = GetInt("mapid"); }
                return _mapid;
            }
        }

        /// <summary> 地图阻挡信息1  </summary>
        private bool isInit_mapblock;
        private List<List<int>> _mapblock;
        public List<List<int>> mapblock
        {
            get
            {
                if (!isInit_mapblock) { isInit_mapblock = true; _mapblock = GetIntList2("mapblock"); }
                return _mapblock;
            }
        }

        /// <summary> 地图阻挡信息2  </summary>
        private bool isInit_mapblock1;
        private List<List<int>> _mapblock1;
        public List<List<int>> mapblock1
        {
            get
            {
                if (!isInit_mapblock1) { isInit_mapblock1 = true; _mapblock1 = GetIntList2("mapblock1"); }
                return _mapblock1;
            }
        }

        /// <summary> 地图阻挡信息3  </summary>
        private bool isInit_mapblock2;
        private List<List<int>> _mapblock2;
        public List<List<int>> mapblock2
        {
            get
            {
                if (!isInit_mapblock2) { isInit_mapblock2 = true; _mapblock2 = GetIntList2("mapblock2"); }
                return _mapblock2;
            }
        }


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
