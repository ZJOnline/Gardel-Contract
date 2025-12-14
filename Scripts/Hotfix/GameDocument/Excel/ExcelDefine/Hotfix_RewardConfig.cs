using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_RewardConfig : HotfixConfigBase
    {
        /// <summary> 奖励id * </summary>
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

        /// <summary> 展示奖励  </summary>
        private bool isInit_showreward;
        private List<List<int>> _showreward;
        public List<List<int>> showreward
        {
            get
            {
                if (!isInit_showreward) { isInit_showreward = true; _showreward = GetIntList2("showreward"); }
                return _showreward;
            }
        }

        /// <summary> 随机奖励  </summary>
        private bool isInit_randomreward;
        private List<List<int>> _randomreward;
        public List<List<int>> randomreward
        {
            get
            {
                if (!isInit_randomreward) { isInit_randomreward = true; _randomreward = GetIntList2("randomreward"); }
                return _randomreward;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "rewardid":
					return rewardid;
				default:
					return null;
			}
		}
    }
}
