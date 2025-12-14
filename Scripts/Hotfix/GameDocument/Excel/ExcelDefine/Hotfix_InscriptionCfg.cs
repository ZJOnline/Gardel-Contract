using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_InscriptionCfg : HotfixConfigBase
    {
        /// <summary> 序号 * </summary>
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

        /// <summary> 铭文品质  </summary>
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

        /// <summary> 铭文类型  </summary>
        private bool isInit_type;
        private int _type;
        public int type
        {
            get
            {
                if (!isInit_type) { isInit_type = true; _type = GetInt("type"); }
                return _type;
            }
        }

        /// <summary> 提供属性  </summary>
        private bool isInit_property;
        private List<List<int>> _property;
        public List<List<int>> property
        {
            get
            {
                if (!isInit_property) { isInit_property = true; _property = GetIntList2("property"); }
                return _property;
            }
        }

        /// <summary> 提供buff  </summary>
        private bool isInit_buffdata;
        private List<int> _buffdata;
        public List<int> buffdata
        {
            get
            {
                if (!isInit_buffdata) { isInit_buffdata = true; _buffdata = GetIntList("buffdata"); }
                return _buffdata;
            }
        }

        /// <summary> 铸刻消耗  </summary>
        private bool isInit_equipconsume;
        private List<List<int>> _equipconsume;
        public List<List<int>> equipconsume
        {
            get
            {
                if (!isInit_equipconsume) { isInit_equipconsume = true; _equipconsume = GetIntList2("equipconsume"); }
                return _equipconsume;
            }
        }

        /// <summary> 进阶概率(千分之)  </summary>
        private bool isInit_probability;
        private int _probability;
        public int probability
        {
            get
            {
                if (!isInit_probability) { isInit_probability = true; _probability = GetInt("probability"); }
                return _probability;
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
