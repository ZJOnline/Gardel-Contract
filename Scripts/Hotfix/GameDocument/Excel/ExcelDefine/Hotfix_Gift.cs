using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_Gift : HotfixConfigBase
    {
        /// <summary> id * </summary>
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

        /// <summary> 礼包类型  </summary>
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

        /// <summary> 购买消耗  </summary>
        private bool isInit_consume;
        private List<int> _consume;
        public List<int> consume
        {
            get
            {
                if (!isInit_consume) { isInit_consume = true; _consume = GetIntList("consume"); }
                return _consume;
            }
        }

        /// <summary> 任务奖励  </summary>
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
        private bool isInit_limit;
        private int _limit;
        public int limit
        {
            get
            {
                if (!isInit_limit) { isInit_limit = true; _limit = GetInt("limit"); }
                return _limit;
            }
        }

        /// <summary> vip经验  </summary>
        private bool isInit_vipexp;
        private int _vipexp;
        public int vipexp
        {
            get
            {
                if (!isInit_vipexp) { isInit_vipexp = true; _vipexp = GetInt("vipexp"); }
                return _vipexp;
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
