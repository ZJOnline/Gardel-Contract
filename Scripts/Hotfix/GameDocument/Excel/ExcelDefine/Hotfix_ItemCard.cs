using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ItemCard : HotfixConfigBase
    {
        /// <summary> 礼包ID * </summary>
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

        /// <summary> 购买品项Id  </summary>
        private bool isInit_rechargeproductid;
        private int _rechargeproductid;
        public int rechargeproductid
        {
            get
            {
                if (!isInit_rechargeproductid) { isInit_rechargeproductid = true; _rechargeproductid = GetInt("rechargeproductid"); }
                return _rechargeproductid;
            }
        }

        /// <summary> 购买奖励  </summary>
        private bool isInit_buyreward;
        private int _buyreward;
        public int buyreward
        {
            get
            {
                if (!isInit_buyreward) { isInit_buyreward = true; _buyreward = GetInt("buyreward"); }
                return _buyreward;
            }
        }

        /// <summary> 奖励  </summary>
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
