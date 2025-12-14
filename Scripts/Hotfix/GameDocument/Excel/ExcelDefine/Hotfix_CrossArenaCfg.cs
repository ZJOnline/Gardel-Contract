using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrossArenaCfg : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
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

        /// <summary> 所有任务  </summary>
        private bool isInit_mission;
        private List<int> _mission;
        public List<int> mission
        {
            get
            {
                if (!isInit_mission) { isInit_mission = true; _mission = GetIntList("mission"); }
                return _mission;
            }
        }

        /// <summary> 积分奖励  </summary>
        private bool isInit_awardgrade;
        private List<int> _awardgrade;
        public List<int> awardgrade
        {
            get
            {
                if (!isInit_awardgrade) { isInit_awardgrade = true; _awardgrade = GetIntList("awardgrade"); }
                return _awardgrade;
            }
        }

        /// <summary> 每周宝箱可领数量  </summary>
        private bool isInit_weekboxgetnum;
        private int _weekboxgetnum;
        public int weekboxgetnum
        {
            get
            {
                if (!isInit_weekboxgetnum) { isInit_weekboxgetnum = true; _weekboxgetnum = GetInt("weekboxgetnum"); }
                return _weekboxgetnum;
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
