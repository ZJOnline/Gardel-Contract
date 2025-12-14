using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ArenaLeague : HotfixConfigBase
    {
        /// <summary> 联赛 * </summary>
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

        /// <summary> 联赛名字  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 开始段位  </summary>
        private bool isInit_startdan;
        private int _startdan;
        public int startdan
        {
            get
            {
                if (!isInit_startdan) { isInit_startdan = true; _startdan = GetInt("startdan"); }
                return _startdan;
            }
        }

        /// <summary> 结束段位  </summary>
        private bool isInit_enddan;
        private int _enddan;
        public int enddan
        {
            get
            {
                if (!isInit_enddan) { isInit_enddan = true; _enddan = GetInt("enddan"); }
                return _enddan;
            }
        }

        /// <summary> 可使用小队数量以及宠物个数  </summary>
        private bool isInit_canuseteamnumandpetcount;
        private List<List<int>> _canuseteamnumandpetcount;
        public List<List<int>> canuseteamnumandpetcount
        {
            get
            {
                if (!isInit_canuseteamnumandpetcount) { isInit_canuseteamnumandpetcount = true; _canuseteamnumandpetcount = GetIntList2("canuseteamnumandpetcount"); }
                return _canuseteamnumandpetcount;
            }
        }

        /// <summary> 联赛提示文字  </summary>
        private bool isInit_tip;
        private int _tip;
        public int tip
        {
            get
            {
                if (!isInit_tip) { isInit_tip = true; _tip = GetInt("tip"); }
                return _tip;
            }
        }

        /// <summary> 解锁提示文字  </summary>
        private bool isInit_locktip;
        private int _locktip;
        public int locktip
        {
            get
            {
                if (!isInit_locktip) { isInit_locktip = true; _locktip = GetInt("locktip"); }
                return _locktip;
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
