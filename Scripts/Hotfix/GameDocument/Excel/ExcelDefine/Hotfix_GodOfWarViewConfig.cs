using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_GodOfWarViewConfig : HotfixConfigBase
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

        /// <summary> 丰碑名  </summary>
        private bool isInit_listname;
        private int _listname;
        public int listname
        {
            get
            {
                if (!isInit_listname) { isInit_listname = true; _listname = GetInt("listname"); }
                return _listname;
            }
        }

        /// <summary> 界面标题文本  </summary>
        private bool isInit_titletext;
        private int _titletext;
        public int titletext
        {
            get
            {
                if (!isInit_titletext) { isInit_titletext = true; _titletext = GetInt("titletext"); }
                return _titletext;
            }
        }

        /// <summary> 界面引用文本  </summary>
        private bool isInit_quotetext;
        private int _quotetext;
        public int quotetext
        {
            get
            {
                if (!isInit_quotetext) { isInit_quotetext = true; _quotetext = GetInt("quotetext"); }
                return _quotetext;
            }
        }

        /// <summary> 界面说明文本  </summary>
        private bool isInit_explanationtext;
        private int _explanationtext;
        public int explanationtext
        {
            get
            {
                if (!isInit_explanationtext) { isInit_explanationtext = true; _explanationtext = GetInt("explanationtext"); }
                return _explanationtext;
            }
        }

        /// <summary> 分页标签  </summary>
        private bool isInit_pages;
        private List<int> _pages;
        public List<int> pages
        {
            get
            {
                if (!isInit_pages) { isInit_pages = true; _pages = GetIntList("pages"); }
                return _pages;
            }
        }

        /// <summary> 信息模板  </summary>
        private bool isInit_texttemplate;
        private int _texttemplate;
        public int texttemplate
        {
            get
            {
                if (!isInit_texttemplate) { isInit_texttemplate = true; _texttemplate = GetInt("texttemplate"); }
                return _texttemplate;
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
