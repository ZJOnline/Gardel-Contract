using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_GoConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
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

        /// <summary> 物品类型  </summary>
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

        /// <summary> 物品Id  </summary>
        private bool isInit_configid;
        private int _configid;
        public int configid
        {
            get
            {
                if (!isInit_configid) { isInit_configid = true; _configid = GetInt("configid"); }
                return _configid;
            }
        }

        /// <summary> 掉落的功能模块  </summary>
        private bool isInit_drops;
        private string _drops;
        public string drops
        {
            get
            {
                if (!isInit_drops) { isInit_drops = true; _drops = GetString("drops"); }
                return _drops;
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
