using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CpTeamRewardCfg : HotfixConfigBase
    {
        /// <summary> id * </summary>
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

        /// <summary> 分数  </summary>
        private bool isInit_needscore;
        private int _needscore;
        public int needscore
        {
            get
            {
                if (!isInit_needscore) { isInit_needscore = true; _needscore = GetInt("needscore"); }
                return _needscore;
            }
        }

        /// <summary> 固定奖励  </summary>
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

        /// <summary> 道场等级  </summary>
        private bool isInit_scenceid;
        private int _scenceid;
        public int scenceid
        {
            get
            {
                if (!isInit_scenceid) { isInit_scenceid = true; _scenceid = GetInt("scenceid"); }
                return _scenceid;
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
