using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_VoidStoneConfig : HotfixConfigBase
    {
        /// <summary> 宝石id * </summary>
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

        /// <summary> 稀有度  </summary>
        private bool isInit_rarity;
        private int _rarity;
        public int rarity
        {
            get
            {
                if (!isInit_rarity) { isInit_rarity = true; _rarity = GetInt("rarity"); }
                return _rarity;
            }
        }

        /// <summary> 宝石等级  </summary>
        private bool isInit_lv;
        private int _lv;
        public int lv
        {
            get
            {
                if (!isInit_lv) { isInit_lv = true; _lv = GetInt("lv"); }
                return _lv;
            }
        }

        /// <summary> 资源返还等级  </summary>
        private bool isInit_resourcelv;
        private int _resourcelv;
        public int resourcelv
        {
            get
            {
                if (!isInit_resourcelv) { isInit_resourcelv = true; _resourcelv = GetInt("resourcelv"); }
                return _resourcelv;
            }
        }

        /// <summary> 需要宠物等级  </summary>
        private bool isInit_needpetlv;
        private int _needpetlv;
        public int needpetlv
        {
            get
            {
                if (!isInit_needpetlv) { isInit_needpetlv = true; _needpetlv = GetInt("needpetlv"); }
                return _needpetlv;
            }
        }

        /// <summary> 属性类型(升级锁定属性时,会查找下一等级相同值的虚空宝石)  </summary>
        private bool isInit_propertytype;
        private int _propertytype;
        public int propertytype
        {
            get
            {
                if (!isInit_propertytype) { isInit_propertytype = true; _propertytype = GetInt("propertytype"); }
                return _propertytype;
            }
        }

        /// <summary> 基础属性  </summary>
        private bool isInit_properties;
        private List<List<int>> _properties;
        public List<List<int>> properties
        {
            get
            {
                if (!isInit_properties) { isInit_properties = true; _properties = GetIntList2("properties"); }
                return _properties;
            }
        }

        /// <summary> 升级消耗  </summary>
        private bool isInit_upconsume;
        private List<List<int>> _upconsume;
        public List<List<int>> upconsume
        {
            get
            {
                if (!isInit_upconsume) { isInit_upconsume = true; _upconsume = GetIntList2("upconsume"); }
                return _upconsume;
            }
        }

        /// <summary> 转换消耗  </summary>
        private bool isInit_changeconsume;
        private List<List<int>> _changeconsume;
        public List<List<int>> changeconsume
        {
            get
            {
                if (!isInit_changeconsume) { isInit_changeconsume = true; _changeconsume = GetIntList2("changeconsume"); }
                return _changeconsume;
            }
        }

        /// <summary> 锁定消耗  </summary>
        private bool isInit_lockconsume;
        private List<List<int>> _lockconsume;
        public List<List<int>> lockconsume
        {
            get
            {
                if (!isInit_lockconsume) { isInit_lockconsume = true; _lockconsume = GetIntList2("lockconsume"); }
                return _lockconsume;
            }
        }

        /// <summary> icon  </summary>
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

        /// <summary> 介绍  </summary>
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
