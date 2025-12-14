using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_DayDayRechargeConfig : HotfixConfigBase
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

        /// <summary> 每日免费奖励(rewardId)  </summary>
        private bool isInit_freereward;
        private List<int> _freereward;
        public List<int> freereward
        {
            get
            {
                if (!isInit_freereward) { isInit_freereward = true; _freereward = GetIntList("freereward"); }
                return _freereward;
            }
        }

        /// <summary> 充值奖励(rewardId，豪华大奖放最后)  </summary>
        private bool isInit_rechargereward;
        private List<int> _rechargereward;
        public List<int> rechargereward
        {
            get
            {
                if (!isInit_rechargereward) { isInit_rechargereward = true; _rechargereward = GetIntList("rechargereward"); }
                return _rechargereward;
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
