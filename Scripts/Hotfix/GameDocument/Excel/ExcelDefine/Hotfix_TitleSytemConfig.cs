using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TitleSytemConfig : HotfixConfigBase
    {
        /// <summary> 段位 * </summary>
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

        /// <summary> 标识背景图片  </summary>
        private bool isInit_bg;
        private string _bg;
        public string bg
        {
            get
            {
                if (!isInit_bg) { isInit_bg = true; _bg = GetString("bg"); }
                return _bg;
            }
        }

        /// <summary> 标识渐变上层颜色  </summary>
        private bool isInit_topcolor;
        private string _topcolor;
        public string topcolor
        {
            get
            {
                if (!isInit_topcolor) { isInit_topcolor = true; _topcolor = GetString("topcolor"); }
                return _topcolor;
            }
        }

        /// <summary> 标识渐变下层颜色  </summary>
        private bool isInit_bottomcolor;
        private string _bottomcolor;
        public string bottomcolor
        {
            get
            {
                if (!isInit_bottomcolor) { isInit_bottomcolor = true; _bottomcolor = GetString("bottomcolor"); }
                return _bottomcolor;
            }
        }

        /// <summary> 标识描边颜色  </summary>
        private bool isInit_outlinecolor;
        private string _outlinecolor;
        public string outlinecolor
        {
            get
            {
                if (!isInit_outlinecolor) { isInit_outlinecolor = true; _outlinecolor = GetString("outlinecolor"); }
                return _outlinecolor;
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
