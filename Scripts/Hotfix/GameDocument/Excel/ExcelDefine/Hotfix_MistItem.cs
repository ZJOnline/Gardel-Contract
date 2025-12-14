using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistItem : HotfixConfigBase
    {
        /// <summary> 道具ID * </summary>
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

        /// <summary> 道具特效资源  </summary>
        private bool isInit_effectname;
        private string _effectname;
        public string effectname
        {
            get
            {
                if (!isInit_effectname) { isInit_effectname = true; _effectname = GetString("effectname"); }
                return _effectname;
            }
        }

        /// <summary> 道具图标资源  </summary>
        private bool isInit_iconres;
        private string _iconres;
        public string iconres
        {
            get
            {
                if (!isInit_iconres) { isInit_iconres = true; _iconres = GetString("iconres"); }
                return _iconres;
            }
        }

        /// <summary> 道具名称  </summary>
        private bool isInit_itemname;
        private int _itemname;
        public int itemname
        {
            get
            {
                if (!isInit_itemname) { isInit_itemname = true; _itemname = GetInt("itemname"); }
                return _itemname;
            }
        }

        /// <summary> 道具描述  </summary>
        private bool isInit_itemdes;
        private int _itemdes;
        public int itemdes
        {
            get
            {
                if (!isInit_itemdes) { isInit_itemdes = true; _itemdes = GetInt("itemdes"); }
                return _itemdes;
            }
        }

        /// <summary> 道具价格  </summary>
        private bool isInit_itemprice;
        private List<int> _itemprice;
        public List<int> itemprice
        {
            get
            {
                if (!isInit_itemprice) { isInit_itemprice = true; _itemprice = GetIntList("itemprice"); }
                return _itemprice;
            }
        }

        /// <summary> 是否可在商店购买  </summary>
        private bool isInit_isshopitem;
        private bool _isshopitem;
        public bool isshopitem
        {
            get
            {
                if (!isInit_isshopitem) { isInit_isshopitem = true; _isshopitem = GetBool("isshopitem"); }
                return _isshopitem;
            }
        }

        /// <summary> 使用道具成功时播放音效  </summary>
        private bool isInit_usingsound;
        private int _usingsound;
        public int usingsound
        {
            get
            {
                if (!isInit_usingsound) { isInit_usingsound = true; _usingsound = GetInt("usingsound"); }
                return _usingsound;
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
