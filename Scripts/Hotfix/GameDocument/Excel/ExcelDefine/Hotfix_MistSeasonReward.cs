using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistSeasonReward : HotfixConfigBase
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

        /// <summary> 全区奖励id  </summary>
        private bool isInit_allzonerewardid;
        private int _allzonerewardid;
        public int allzonerewardid
        {
            get
            {
                if (!isInit_allzonerewardid) { isInit_allzonerewardid = true; _allzonerewardid = GetInt("allzonerewardid"); }
                return _allzonerewardid;
            }
        }

        /// <summary> 全服奖励id  </summary>
        private bool isInit_allserverrewardid;
        private int _allserverrewardid;
        public int allserverrewardid
        {
            get
            {
                if (!isInit_allserverrewardid) { isInit_allserverrewardid = true; _allserverrewardid = GetInt("allserverrewardid"); }
                return _allserverrewardid;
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
