using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_GiftConfig : HotfixConfigBase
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

        /// <summary> 活动名称  </summary>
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

        /// <summary> 活动icon  </summary>
        private bool isInit_icon;
        private string _icon;
        public string icon
        {
            get
            {
                if (!isInit_icon) { isInit_icon = true; _icon = GetString("icon"); }
                return _icon;
            }
        }

        /// <summary> 活动描述  </summary>
        private bool isInit_desc;
        private int _desc;
        public int desc
        {
            get
            {
                if (!isInit_desc) { isInit_desc = true; _desc = GetInt("desc"); }
                return _desc;
            }
        }

        /// <summary> 开始时间戳  </summary>
        private bool isInit_begintime;
        private int _begintime;
        public int begintime
        {
            get
            {
                if (!isInit_begintime) { isInit_begintime = true; _begintime = GetInt("begintime"); }
                return _begintime;
            }
        }

        /// <summary> 结束时间戳  </summary>
        private bool isInit_endtime;
        private int _endtime;
        public int endtime
        {
            get
            {
                if (!isInit_endtime) { isInit_endtime = true; _endtime = GetInt("endtime"); }
                return _endtime;
            }
        }

        /// <summary> 展示结束时间  </summary>
        private bool isInit_displayendtime;
        private int _displayendtime;
        public int displayendtime
        {
            get
            {
                if (!isInit_displayendtime) { isInit_displayendtime = true; _displayendtime = GetInt("displayendtime"); }
                return _displayendtime;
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
