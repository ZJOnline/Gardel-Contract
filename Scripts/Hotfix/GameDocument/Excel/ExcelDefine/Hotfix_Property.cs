using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_Property : HotfixConfigBase
    {
        /// <summary> 属性Id * </summary>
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

        /// <summary> 真实战斗属性  </summary>
        private bool isInit_attribute;
        private List<List<int>> _attribute;
        public List<List<int>> attribute
        {
            get
            {
                if (!isInit_attribute) { isInit_attribute = true; _attribute = GetIntList2("attribute"); }
                return _attribute;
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

        /// <summary> 详细名字  </summary>
        private bool isInit_namedetails;
        private int _namedetails;
        public int namedetails
        {
            get
            {
                if (!isInit_namedetails) { isInit_namedetails = true; _namedetails = GetInt("namedetails"); }
                return _namedetails;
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
