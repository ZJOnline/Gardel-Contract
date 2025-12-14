using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_BuffDisplayCfg : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 战斗内效果图片  </summary>
        private bool isInit_icontop;
        private string _icontop;
        public string icontop
        {
            get
            {
                if (!isInit_icontop) { isInit_icontop = true; _icontop = GetString("icontop"); }
                return _icontop;
            }
        }

        /// <summary> 战斗内种族图片  </summary>
        private bool isInit_iconbottom;
        private string _iconbottom;
        public string iconbottom
        {
            get
            {
                if (!isInit_iconbottom) { isInit_iconbottom = true; _iconbottom = GetString("iconbottom"); }
                return _iconbottom;
            }
        }

        /// <summary> 战斗外资源名字（通用）  </summary>
        private bool isInit_uiicon;
        private string _uiicon;
        public string uiicon
        {
            get
            {
                if (!isInit_uiicon) { isInit_uiicon = true; _uiicon = GetString("uiicon"); }
                return _uiicon;
            }
        }

        /// <summary> 增减益效果  </summary>
        private bool isInit_number;
        private int _number;
        public int number
        {
            get
            {
                if (!isInit_number) { isInit_number = true; _number = GetInt("number"); }
                return _number;
            }
        }

        /// <summary> 描述  </summary>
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

        /// <summary> 名字  </summary>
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

        /// <summary> 品质  </summary>
        private bool isInit_grade;
        private int _grade;
        public int grade
        {
            get
            {
                if (!isInit_grade) { isInit_grade = true; _grade = GetInt("grade"); }
                return _grade;
            }
        }

        /// <summary> 是否在战斗界面显示  </summary>
        private bool isInit_isshowinfight;
        private bool _isshowinfight;
        public bool isshowinfight
        {
            get
            {
                if (!isInit_isshowinfight) { isInit_isshowinfight = true; _isshowinfight = GetBool("isshowinfight"); }
                return _isshowinfight;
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
