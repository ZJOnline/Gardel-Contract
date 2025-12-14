using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TheWarItemConfig : HotfixConfigBase
    {
        /// <summary> 道具Id * </summary>
        private bool isInit_itemid;
        private int _itemid;
        public int itemid
        {
            get
            {
                if (!isInit_itemid) { isInit_itemid = true; _itemid = GetInt("itemid"); }
                return _itemid;
            }
        }

        /// <summary> 道具装备位置  </summary>
        private bool isInit_posdefine;
        private int _posdefine;
        public int posdefine
        {
            get
            {
                if (!isInit_posdefine) { isInit_posdefine = true; _posdefine = GetInt("posdefine"); }
                return _posdefine;
            }
        }

        /// <summary> 道具职业限定  </summary>
        private bool isInit_prodefine;
        private int _prodefine;
        public int prodefine
        {
            get
            {
                if (!isInit_prodefine) { isInit_prodefine = true; _prodefine = GetInt("prodefine"); }
                return _prodefine;
            }
        }

        /// <summary> 道具品质  </summary>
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

        /// <summary> 合成配方  </summary>
        private bool isInit_composite;
        private List<List<int>> _composite;
        public List<List<int>> composite
        {
            get
            {
                if (!isInit_composite) { isInit_composite = true; _composite = GetIntList2("composite"); }
                return _composite;
            }
        }

        /// <summary> 装备价值  </summary>
        private bool isInit_price;
        private int _price;
        public int price
        {
            get
            {
                if (!isInit_price) { isInit_price = true; _price = GetInt("price"); }
                return _price;
            }
        }

        /// <summary> 图标资源  </summary>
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

        /// <summary> 装备名字  </summary>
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

        /// <summary> 战斗Buff 附加ID  </summary>
        private bool isInit_buffid;
        private int _buffid;
        public int buffid
        {
            get
            {
                if (!isInit_buffid) { isInit_buffid = true; _buffid = GetInt("buffid"); }
                return _buffid;
            }
        }

        /// <summary> 装备描述  </summary>
        private bool isInit_describ;
        private int _describ;
        public int describ
        {
            get
            {
                if (!isInit_describ) { isInit_describ = true; _describ = GetInt("describ"); }
                return _describ;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "itemid":
					return itemid;
				default:
					return null;
			}
		}
    }
}
