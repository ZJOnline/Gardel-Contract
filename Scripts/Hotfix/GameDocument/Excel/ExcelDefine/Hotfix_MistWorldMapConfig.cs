using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistWorldMapConfig : HotfixConfigBase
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

        /// <summary> 地图规则  </summary>
        private bool isInit_maprule;
        private int _maprule;
        public int maprule
        {
            get
            {
                if (!isInit_maprule) { isInit_maprule = true; _maprule = GetInt("maprule"); }
                return _maprule;
            }
        }

        /// <summary> 地图等级  </summary>
        private bool isInit_level;
        private int _level;
        public int level
        {
            get
            {
                if (!isInit_level) { isInit_level = true; _level = GetInt("level"); }
                return _level;
            }
        }

        /// <summary> 地图别名  </summary>
        private bool isInit_mapname;
        private int _mapname;
        public int mapname
        {
            get
            {
                if (!isInit_mapname) { isInit_mapname = true; _mapname = GetInt("mapname"); }
                return _mapname;
            }
        }

        /// <summary> 推荐战力  </summary>
        private bool isInit_battlepower;
        private int _battlepower;
        public int battlepower
        {
            get
            {
                if (!isInit_battlepower) { isInit_battlepower = true; _battlepower = GetInt("battlepower"); }
                return _battlepower;
            }
        }

        /// <summary> 地图瓦片预设 * </summary>
        private bool isInit_maptileprefab;
        private string _maptileprefab;
        public string maptileprefab
        {
            get
            {
                if (!isInit_maptileprefab) { isInit_maptileprefab = true; _maptileprefab = GetString("maptileprefab"); }
                return _maptileprefab;
            }
        }

        /// <summary> 地图大小  </summary>
        private bool isInit_mapsize;
        private List<int> _mapsize;
        public List<int> mapsize
        {
            get
            {
                if (!isInit_mapsize) { isInit_mapsize = true; _mapsize = GetIntList("mapsize"); }
                return _mapsize;
            }
        }

        /// <summary> 安全区域  </summary>
        private bool isInit_saferegion;
        private List<int> _saferegion;
        public List<int> saferegion
        {
            get
            {
                if (!isInit_saferegion) { isInit_saferegion = true; _saferegion = GetIntList("saferegion"); }
                return _saferegion;
            }
        }

        /// <summary> 地图宝箱列表(品质)  </summary>
        private bool isInit_boxlootlist;
        private List<int> _boxlootlist;
        public List<int> boxlootlist
        {
            get
            {
                if (!isInit_boxlootlist) { isInit_boxlootlist = true; _boxlootlist = GetIntList("boxlootlist"); }
                return _boxlootlist;
            }
        }

        /// <summary> MistRuleUI表Id  </summary>
        private bool isInit_mistruleid;
        private int _mistruleid;
        public int mistruleid
        {
            get
            {
                if (!isInit_mistruleid) { isInit_mistruleid = true; _mistruleid = GetInt("mistruleid"); }
                return _mistruleid;
            }
        }

        /// <summary> 加载界面背景  </summary>
        private bool isInit_loadingbg;
        private string _loadingbg;
        public string loadingbg
        {
            get
            {
                if (!isInit_loadingbg) { isInit_loadingbg = true; _loadingbg = GetString("loadingbg"); }
                return _loadingbg;
            }
        }

        /// <summary> 加载界面描述图片  </summary>
        private bool isInit_loadingdescimg;
        private string _loadingdescimg;
        public string loadingdescimg
        {
            get
            {
                if (!isInit_loadingdescimg) { isInit_loadingdescimg = true; _loadingdescimg = GetString("loadingdescimg"); }
                return _loadingdescimg;
            }
        }

        /// <summary> 加载界面随机Tips  </summary>
        private bool isInit_loadingrandomtipid;
        private int _loadingrandomtipid;
        public int loadingrandomtipid
        {
            get
            {
                if (!isInit_loadingrandomtipid) { isInit_loadingrandomtipid = true; _loadingrandomtipid = GetInt("loadingrandomtipid"); }
                return _loadingrandomtipid;
            }
        }

        /// <summary> 小地图传送阵配置  </summary>
        private bool isInit_teleporterlist;
        private List<List<int>> _teleporterlist;
        public List<List<int>> teleporterlist
        {
            get
            {
                if (!isInit_teleporterlist) { isInit_teleporterlist = true; _teleporterlist = GetIntList2("teleporterlist"); }
                return _teleporterlist;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "mapid":
					return mapid;
				case "maptileprefab":
					return maptileprefab;
				default:
					return null;
			}
		}
    }
}
