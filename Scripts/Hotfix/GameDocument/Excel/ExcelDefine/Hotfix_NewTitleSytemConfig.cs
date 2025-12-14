using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_NewTitleSytemConfig : HotfixConfigBase
    {
        /// <summary> 称号id * </summary>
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

        /// <summary> 小预制  </summary>
        private bool isInit_samllprefab;
        private string _samllprefab;
        public string samllprefab
        {
            get
            {
                if (!isInit_samllprefab) { isInit_samllprefab = true; _samllprefab = GetString("samllprefab"); }
                return _samllprefab;
            }
        }

        /// <summary> 大预制  </summary>
        private bool isInit_bigprefab;
        private string _bigprefab;
        public string bigprefab
        {
            get
            {
                if (!isInit_bigprefab) { isInit_bigprefab = true; _bigprefab = GetString("bigprefab"); }
                return _bigprefab;
            }
        }

        /// <summary> item图标  </summary>
        private bool isInit_itemicon;
        private string _itemicon;
        public string itemicon
        {
            get
            {
                if (!isInit_itemicon) { isInit_itemicon = true; _itemicon = GetString("itemicon"); }
                return _itemicon;
            }
        }

        /// <summary> 增加的属性  </summary>
        private bool isInit_addproperty;
        private List<List<int>> _addproperty;
        public List<List<int>> addproperty
        {
            get
            {
                if (!isInit_addproperty) { isInit_addproperty = true; _addproperty = GetIntList2("addproperty"); }
                return _addproperty;
            }
        }

        /// <summary> 限时时长(单位秒)  </summary>
        private bool isInit_limittime;
        private int _limittime;
        public int limittime
        {
            get
            {
                if (!isInit_limittime) { isInit_limittime = true; _limittime = GetInt("limittime"); }
                return _limittime;
            }
        }

        /// <summary> 描述  </summary>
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

        /// <summary> 来源提示  </summary>
        private bool isInit_sourcetip;
        private int _sourcetip;
        public int sourcetip
        {
            get
            {
                if (!isInit_sourcetip) { isInit_sourcetip = true; _sourcetip = GetInt("sourcetip"); }
                return _sourcetip;
            }
        }

        /// <summary> 品质  </summary>
        private bool isInit_quality;
        private int _quality;
        public int quality
        {
            get
            {
                if (!isInit_quality) { isInit_quality = true; _quality = GetInt("quality"); }
                return _quality;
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
