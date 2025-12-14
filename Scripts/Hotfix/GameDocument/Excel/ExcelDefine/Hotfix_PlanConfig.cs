using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PlanConfig : HotfixConfigBase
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

        /// <summary> 计划类型  </summary>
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

        /// <summary> 名称  </summary>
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

        /// <summary> 功能  </summary>
        private bool isInit_features;
        private int _features;
        public int features
        {
            get
            {
                if (!isInit_features) { isInit_features = true; _features = GetInt("features"); }
                return _features;
            }
        }

        /// <summary> 子类型  </summary>
        private bool isInit_subtype;
        private int _subtype;
        public int subtype
        {
            get
            {
                if (!isInit_subtype) { isInit_subtype = true; _subtype = GetInt("subtype"); }
                return _subtype;
            }
        }

        /// <summary> 时间  </summary>
        private bool isInit_showtime;
        private string _showtime;
        public string showtime
        {
            get
            {
                if (!isInit_showtime) { isInit_showtime = true; _showtime = GetString("showtime"); }
                return _showtime;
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
