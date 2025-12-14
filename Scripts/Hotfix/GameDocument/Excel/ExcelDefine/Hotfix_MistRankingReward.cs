using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistRankingReward : HotfixConfigBase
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

        /// <summary> 排名类型  </summary>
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

        /// <summary> 奖励名次  </summary>
        private bool isInit_rewardrank;
        private List<int> _rewardrank;
        public List<int> rewardrank
        {
            get
            {
                if (!isInit_rewardrank) { isInit_rewardrank = true; _rewardrank = GetIntList("rewardrank"); }
                return _rewardrank;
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
				case "id":
					return id;
				default:
					return null;
			}
		}
    }
}
