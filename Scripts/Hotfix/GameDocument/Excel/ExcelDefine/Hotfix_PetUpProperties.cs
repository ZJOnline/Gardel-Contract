using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetUpProperties : HotfixConfigBase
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

        /// <summary> 属性类型  </summary>
        private bool isInit_type;
        private string _type;
        public string type
        {
            get
            {
                if (!isInit_type) { isInit_type = true; _type = GetString("type"); }
                return _type;
            }
        }

        /// <summary> 当前星级  </summary>
        private bool isInit_lvl;
        private int _lvl;
        public int lvl
        {
            get
            {
                if (!isInit_lvl) { isInit_lvl = true; _lvl = GetInt("lvl"); }
                return _lvl;
            }
        }

        /// <summary> 宠物id  </summary>
        private bool isInit_petbookid;
        private int _petbookid;
        public int petbookid
        {
            get
            {
                if (!isInit_petbookid) { isInit_petbookid = true; _petbookid = GetInt("petbookid"); }
                return _petbookid;
            }
        }

        /// <summary> 属性类型,属性值*10000  </summary>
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
