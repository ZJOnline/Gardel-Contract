using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MainLineMission : HotfixConfigBase
    {
        /// <summary> 章节Id * </summary>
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

        /// <summary> 章节资源  </summary>
        private bool isInit_res;
        private string _res;
        public string res
        {
            get
            {
                if (!isInit_res) { isInit_res = true; _res = GetString("res"); }
                return _res;
            }
        }

        /// <summary> 类型  </summary>
        private bool isInit_maptype;
        private int _maptype;
        public int maptype
        {
            get
            {
                if (!isInit_maptype) { isInit_maptype = true; _maptype = GetInt("maptype"); }
                return _maptype;
            }
        }

        /// <summary> 奖励  </summary>
        private bool isInit_rewards;
        private List<List<int>> _rewards;
        public List<List<int>> rewards
        {
            get
            {
                if (!isInit_rewards) { isInit_rewards = true; _rewards = GetIntList2("rewards"); }
                return _rewards;
            }
        }

        /// <summary> 章节名字  </summary>
        private bool isInit_title;
        private int _title;
        public int title
        {
            get
            {
                if (!isInit_title) { isInit_title = true; _title = GetInt("title"); }
                return _title;
            }
        }

        /// <summary> 地图名称  </summary>
        private bool isInit_mapname;
        private string _mapname;
        public string mapname
        {
            get
            {
                if (!isInit_mapname) { isInit_mapname = true; _mapname = GetString("mapname"); }
                return _mapname;
            }
        }

        /// <summary> 世界地图资源  </summary>
        private bool isInit_worldmapres;
        private string _worldmapres;
        public string worldmapres
        {
            get
            {
                if (!isInit_worldmapres) { isInit_worldmapres = true; _worldmapres = GetString("worldmapres"); }
                return _worldmapres;
            }
        }

        /// <summary> 章节地图资源  </summary>
        private bool isInit_mapres;
        private string _mapres;
        public string mapres
        {
            get
            {
                if (!isInit_mapres) { isInit_mapres = true; _mapres = GetString("mapres"); }
                return _mapres;
            }
        }

        /// <summary> 音效  </summary>
        private bool isInit_audioid;
        private int _audioid;
        public int audioid
        {
            get
            {
                if (!isInit_audioid) { isInit_audioid = true; _audioid = GetInt("audioid"); }
                return _audioid;
            }
        }

        /// <summary> 四格漫画Id  </summary>
        private bool isInit_comics;
        private int _comics;
        public int comics
        {
            get
            {
                if (!isInit_comics) { isInit_comics = true; _comics = GetInt("comics"); }
                return _comics;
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
