using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistIntegralReward : HotfixConfigBase
    {
        /// <summary> 序号 * </summary>
        private bool isInit_index;
        private int _index;
        public int index
        {
            get
            {
                if (!isInit_index) { isInit_index = true; _index = GetInt("index"); }
                return _index;
            }
        }

        /// <summary> 奖励达成积分  </summary>
        private bool isInit_rewardintegral;
        private int _rewardintegral;
        public int rewardintegral
        {
            get
            {
                if (!isInit_rewardintegral) { isInit_rewardintegral = true; _rewardintegral = GetInt("rewardintegral"); }
                return _rewardintegral;
            }
        }

        /// <summary> 奖励id  </summary>
        private bool isInit_rewardid;
        private int _rewardid;
        public int rewardid
        {
            get
            {
                if (!isInit_rewardid) { isInit_rewardid = true; _rewardid = GetInt("rewardid"); }
                return _rewardid;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "index":
					return index;
				default:
					return null;
			}
		}
    }
}
