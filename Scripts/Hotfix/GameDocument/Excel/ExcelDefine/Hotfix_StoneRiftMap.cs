using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_StoneRiftMap : HotfixConfigBase
    {
        /// <summary> 地图模板id * </summary>
        private bool isInit_id;
        private int _id;
        public int id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetInt("id"); }
                return _id;
            }
        }

        /// <summary> 自己矿区模板  </summary>
        private bool isInit_selfpos;
        private List<int> _selfpos;
        public List<int> selfpos
        {
            get
            {
                if (!isInit_selfpos) { isInit_selfpos = true; _selfpos = GetIntList("selfpos"); }
                return _selfpos;
            }
        }

        /// <summary> 世界矿区模板  </summary>
        private bool isInit_worldpos;
        private List<int> _worldpos;
        public List<int> worldpos
        {
            get
            {
                if (!isInit_worldpos) { isInit_worldpos = true; _worldpos = GetIntList("worldpos"); }
                return _worldpos;
            }
        }

        /// <summary> 世界地图区域名字  </summary>
        private bool isInit_worldname;
        private int _worldname;
        public int worldname
        {
            get
            {
                if (!isInit_worldname) { isInit_worldname = true; _worldname = GetInt("worldname"); }
                return _worldname;
            }
        }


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
