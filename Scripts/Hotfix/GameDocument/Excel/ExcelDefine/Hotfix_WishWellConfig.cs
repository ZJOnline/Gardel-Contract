using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_WishWellConfig : HotfixConfigBase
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

        /// <summary> 开始时间(第几天)  </summary>
        private bool isInit_startday;
        private int _startday;
        public int startday
        {
            get
            {
                if (!isInit_startday) { isInit_startday = true; _startday = GetInt("startday"); }
                return _startday;
            }
        }

        /// <summary> 领取时间(第几天)  </summary>
        private bool isInit_claimday;
        private int _claimday;
        public int claimday
        {
            get
            {
                if (!isInit_claimday) { isInit_claimday = true; _claimday = GetInt("claimday"); }
                return _claimday;
            }
        }

        /// <summary> 可选奖励(RewardId)  </summary>
        private bool isInit_rewardoptions;
        private int _rewardoptions;
        public int rewardoptions
        {
            get
            {
                if (!isInit_rewardoptions) { isInit_rewardoptions = true; _rewardoptions = GetInt("rewardoptions"); }
                return _rewardoptions;
            }
        }

        /// <summary> 补领价格  </summary>
        private bool isInit_makeupprice;
        private List<int> _makeupprice;
        public List<int> makeupprice
        {
            get
            {
                if (!isInit_makeupprice) { isInit_makeupprice = true; _makeupprice = GetIntList("makeupprice"); }
                return _makeupprice;
            }
        }

        /// <summary> 补签价格  </summary>
        private bool isInit_replenishsignprice;
        private List<int> _replenishsignprice;
        public List<int> replenishsignprice
        {
            get
            {
                if (!isInit_replenishsignprice) { isInit_replenishsignprice = true; _replenishsignprice = GetIntList("replenishsignprice"); }
                return _replenishsignprice;
            }
        }

        /// <summary> 愿望描述  </summary>
        private bool isInit_describ;
        private int _describ;
        public int describ
        {
            get
            {
                if (!isInit_describ) { isInit_describ = true; _describ = GetInt("describ"); }
                return _describ;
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
