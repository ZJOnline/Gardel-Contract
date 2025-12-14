using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TheWarGroupConfig : HotfixConfigBase
    {
        /// <summary> GroupId * </summary>
        private bool isInit_groupid;
        private int _groupid;
        public int groupid
        {
            get
            {
                if (!isInit_groupid) { isInit_groupid = true; _groupid = GetInt("groupid"); }
                return _groupid;
            }
        }

        /// <summary> 阵营名称  </summary>
        private bool isInit_groupname;
        private int _groupname;
        public int groupname
        {
            get
            {
                if (!isInit_groupname) { isInit_groupname = true; _groupname = GetInt("groupname"); }
                return _groupname;
            }
        }

        /// <summary> 阵营占领格背景图（敌方）  </summary>
        private bool isInit_groupoccbg;
        private string _groupoccbg;
        public string groupoccbg
        {
            get
            {
                if (!isInit_groupoccbg) { isInit_groupoccbg = true; _groupoccbg = GetString("groupoccbg"); }
                return _groupoccbg;
            }
        }

        /// <summary> 阵营小地图颜色（敌方）  </summary>
        private bool isInit_groupocccolor;
        private string _groupocccolor;
        public string groupocccolor
        {
            get
            {
                if (!isInit_groupocccolor) { isInit_groupocccolor = true; _groupocccolor = GetString("groupocccolor"); }
                return _groupocccolor;
            }
        }

        /// <summary> 阵营图标  </summary>
        private bool isInit_groupicon;
        private string _groupicon;
        public string groupicon
        {
            get
            {
                if (!isInit_groupicon) { isInit_groupicon = true; _groupicon = GetString("groupicon"); }
                return _groupicon;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "groupid":
					return groupid;
				default:
					return null;
			}
		}
    }
}
