using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TimelineItemConfig : HotfixConfigBase
    {
        /// <summary> Id * </summary>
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

        /// <summary>
        ///活动跳转类型
        ///1:矿区
        ///2:迷雾森林
        ///3:军团入侵
        ///4:Boss战
        /// </summary>
        private bool isInit_navigation;
        private int _navigation;
        public int navigation
        {
            get
            {
                if (!isInit_navigation) { isInit_navigation = true; _navigation = GetInt("navigation"); }
                return _navigation;
            }
        }

        /// <summary> 开始时间(从0点开始的分钟数,零时区)  </summary>
        private bool isInit_start;
        private int _start;
        public int start
        {
            get
            {
                if (!isInit_start) { isInit_start = true; _start = GetInt("start"); }
                return _start;
            }
        }

        /// <summary> 结束时间(从0点开始的分钟数,零时区)  </summary>
        private bool isInit_end;
        private int _end;
        public int end
        {
            get
            {
                if (!isInit_end) { isInit_end = true; _end = GetInt("end"); }
                return _end;
            }
        }

        /// <summary> 图标  </summary>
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

        /// <summary> 活动名字  </summary>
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
