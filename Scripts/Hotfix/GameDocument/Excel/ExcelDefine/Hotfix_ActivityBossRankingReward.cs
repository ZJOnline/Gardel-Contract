using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ActivityBossRankingReward : HotfixConfigBase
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

        /// <summary> 奖励起始排名  </summary>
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

        /// <summary> 奖励结束排名  </summary>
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

        /// <summary> 日结算奖励  </summary>
        private bool isInit_dailyrewards;
        private int _dailyrewards;
        public int dailyrewards
        {
            get
            {
                if (!isInit_dailyrewards) { isInit_dailyrewards = true; _dailyrewards = GetInt("dailyrewards"); }
                return _dailyrewards;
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
