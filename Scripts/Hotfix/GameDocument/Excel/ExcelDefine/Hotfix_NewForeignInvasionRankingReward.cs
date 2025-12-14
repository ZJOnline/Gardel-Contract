using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_NewForeignInvasionRankingReward : HotfixConfigBase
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

        /// <summary> 开始名次  </summary>
        private bool isInit_startranking;
        private int _startranking;
        public int startranking
        {
            get
            {
                if (!isInit_startranking) { isInit_startranking = true; _startranking = GetInt("startranking"); }
                return _startranking;
            }
        }

        /// <summary> 结束名次  </summary>
        private bool isInit_endranking;
        private int _endranking;
        public int endranking
        {
            get
            {
                if (!isInit_endranking) { isInit_endranking = true; _endranking = GetInt("endranking"); }
                return _endranking;
            }
        }

        /// <summary> 排行奖励  </summary>
        private bool isInit_rewards;
        private List<List<int>> _rewards;
        public List<List<int>> rewards
        {
            get
            {
                if (!isInit_rewards) { isInit_rewards = true; _rewards = GetIntList2("rewards"); }
                return _rewards;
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
