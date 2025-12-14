using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistGhostRankReward : HotfixConfigBase
    {
        /// <summary> 名次 * </summary>
        private bool isInit_rank;
        private int _rank;
        public int rank
        {
            get
            {
                if (!isInit_rank) { isInit_rank = true; _rank = GetInt("rank"); }
                return _rank;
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
				case "rank":
					return rank;
				default:
					return null;
			}
		}
    }
}
