using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PopupMission : HotfixConfigBase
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

        /// <summary> 任务类型  </summary>
        private bool isInit_missiontype;
        private int _missiontype;
        public int missiontype
        {
            get
            {
                if (!isInit_missiontype) { isInit_missiontype = true; _missiontype = GetInt("missiontype"); }
                return _missiontype;
            }
        }

        /// <summary> productId  </summary>
        private bool isInit_productid;
        private int _productid;
        public int productid
        {
            get
            {
                if (!isInit_productid) { isInit_productid = true; _productid = GetInt("productid"); }
                return _productid;
            }
        }

        /// <summary> 超值返利(显示)  </summary>
        private bool isInit_rabate;
        private int _rabate;
        public int rabate
        {
            get
            {
                if (!isInit_rabate) { isInit_rabate = true; _rabate = GetInt("rabate"); }
                return _rabate;
            }
        }

        /// <summary> 购买奖励  </summary>
        private bool isInit_reward;
        private List<List<int>> _reward;
        public List<List<int>> reward
        {
            get
            {
                if (!isInit_reward) { isInit_reward = true; _reward = GetIntList2("reward"); }
                return _reward;
            }
        }

        /// <summary> 限购次数  </summary>
        private bool isInit_limitbuy;
        private int _limitbuy;
        public int limitbuy
        {
            get
            {
                if (!isInit_limitbuy) { isInit_limitbuy = true; _limitbuy = GetInt("limitbuy"); }
                return _limitbuy;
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

        /// <summary> 价格  </summary>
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
