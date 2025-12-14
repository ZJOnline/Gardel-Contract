using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TimeLimitGiftConfig : HotfixConfigBase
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

        /// <summary> 超值率  </summary>
        private bool isInit_rate;
        private int _rate;
        public int rate
        {
            get
            {
                if (!isInit_rate) { isInit_rate = true; _rate = GetInt("rate"); }
                return _rate;
            }
        }

        /// <summary> 类型  </summary>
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

        /// <summary> 礼包价格原价  </summary>
        private bool isInit_discount;
        private List<int> _discount;
        public List<int> discount
        {
            get
            {
                if (!isInit_discount) { isInit_discount = true; _discount = GetIntList("discount"); }
                return _discount;
            }
        }

        /// <summary> 礼包价格  </summary>
        private bool isInit_price;
        private List<int> _price;
        public List<int> price
        {
            get
            {
                if (!isInit_price) { isInit_price = true; _price = GetIntList("price"); }
                return _price;
            }
        }

        /// <summary> 礼包奖励  </summary>
        private bool isInit_reward;
        private int _reward;
        public int reward
        {
            get
            {
                if (!isInit_reward) { isInit_reward = true; _reward = GetInt("reward"); }
                return _reward;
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
