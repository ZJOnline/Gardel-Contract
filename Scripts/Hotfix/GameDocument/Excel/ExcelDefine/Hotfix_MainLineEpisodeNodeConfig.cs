using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MainLineEpisodeNodeConfig : HotfixConfigBase
    {
        /// <summary> id * </summary>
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

        /// <summary> 显示的名称  </summary>
        private bool isInit_showname;
        private int _showname;
        public int showname
        {
            get
            {
                if (!isInit_showname) { isInit_showname = true; _showname = GetInt("showname"); }
                return _showname;
            }
        }

        /// <summary> 显示的图片  </summary>
        private bool isInit_showimage;
        private string _showimage;
        public string showimage
        {
            get
            {
                if (!isInit_showimage) { isInit_showimage = true; _showimage = GetString("showimage"); }
                return _showimage;
            }
        }

        /// <summary> 位置x  </summary>
        private bool isInit_x;
        private float _x;
        public float x
        {
            get
            {
                if (!isInit_x) { isInit_x = true; _x = GetFloat("x"); }
                return _x;
            }
        }

        /// <summary> y  </summary>
        private bool isInit_y;
        private float _y;
        public float y
        {
            get
            {
                if (!isInit_y) { isInit_y = true; _y = GetFloat("y"); }
                return _y;
            }
        }

        /// <summary> 类型  </summary>
        private bool isInit_type;
        private int _type;
        public int type
        {
            get
            {
                if (!isInit_type) { isInit_type = true; _type = GetInt("type"); }
                return _type;
            }
        }

        /// <summary> 奖励  </summary>
        private bool isInit_showreward;
        private List<List<int>> _showreward;
        public List<List<int>> showreward
        {
            get
            {
                if (!isInit_showreward) { isInit_showreward = true; _showreward = GetIntList2("showreward"); }
                return _showreward;
            }
        }

        /// <summary> 前剧情  </summary>
        private bool isInit_beforeplot;
        private List<int> _beforeplot;
        public List<int> beforeplot
        {
            get
            {
                if (!isInit_beforeplot) { isInit_beforeplot = true; _beforeplot = GetIntList("beforeplot"); }
                return _beforeplot;
            }
        }

        /// <summary> 阵容  </summary>
        private bool isInit_fightmakeid;
        private int _fightmakeid;
        public int fightmakeid
        {
            get
            {
                if (!isInit_fightmakeid) { isInit_fightmakeid = true; _fightmakeid = GetInt("fightmakeid"); }
                return _fightmakeid;
            }
        }

        /// <summary> 后剧情  </summary>
        private bool isInit_laterplot;
        private List<int> _laterplot;
        public List<int> laterplot
        {
            get
            {
                if (!isInit_laterplot) { isInit_laterplot = true; _laterplot = GetIntList("laterplot"); }
                return _laterplot;
            }
        }

        /// <summary> 剧情回顾起始Id  </summary>
        private bool isInit_reviewplot;
        private int _reviewplot;
        public int reviewplot
        {
            get
            {
                if (!isInit_reviewplot) { isInit_reviewplot = true; _reviewplot = GetInt("reviewplot"); }
                return _reviewplot;
            }
        }

        /// <summary> 助阵宠物池  </summary>
        private bool isInit_helppetpool;
        private List<int> _helppetpool;
        public List<int> helppetpool
        {
            get
            {
                if (!isInit_helppetpool) { isInit_helppetpool = true; _helppetpool = GetIntList("helppetpool"); }
                return _helppetpool;
            }
        }

        /// <summary> 可选助阵宠物个数  </summary>
        private bool isInit_helppetnum;
        private int _helppetnum;
        public int helppetnum
        {
            get
            {
                if (!isInit_helppetnum) { isInit_helppetnum = true; _helppetnum = GetInt("helppetnum"); }
                return _helppetnum;
            }
        }

        /// <summary> 玩家预设技能id  </summary>
        private bool isInit_playerskill;
        private List<List<int>> _playerskill;
        public List<List<int>> playerskill
        {
            get
            {
                if (!isInit_playerskill) { isInit_playerskill = true; _playerskill = GetIntList2("playerskill"); }
                return _playerskill;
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
