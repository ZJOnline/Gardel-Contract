using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetGemNameIconConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
        private bool isInit_id;
        private string _id;
        public string id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetString("id"); }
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

        /// <summary> 通用宝石图标  </summary>
        private bool isInit_universalicon;
        private string _universalicon;
        public string universalicon
        {
            get
            {
                if (!isInit_universalicon) { isInit_universalicon = true; _universalicon = GetString("universalicon"); }
                return _universalicon;
            }
        }

        /// <summary> 通用宝石名字  </summary>
        private bool isInit_universalname;
        private int _universalname;
        public int universalname
        {
            get
            {
                if (!isInit_universalname) { isInit_universalname = true; _universalname = GetInt("universalname"); }
                return _universalname;
            }
        }

        /// <summary> 通用宝石描述  </summary>
        private bool isInit_universaldesc;
        private int _universaldesc;
        public int universaldesc
        {
            get
            {
                if (!isInit_universaldesc) { isInit_universaldesc = true; _universaldesc = GetInt("universaldesc"); }
                return _universaldesc;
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
