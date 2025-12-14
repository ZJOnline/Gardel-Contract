using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ShuraArenaPlayerScoreTen : HotfixConfigBase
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

        /// <summary> areaId  </summary>
        private bool isInit_areaid;
        private int _areaid;
        public int areaid
        {
            get
            {
                if (!isInit_areaid) { isInit_areaid = true; _areaid = GetInt("areaid"); }
                return _areaid;
            }
        }

        /// <summary> section  </summary>
        private bool isInit_section;
        private List<int> _section;
        public List<int> section
        {
            get
            {
                if (!isInit_section) { isInit_section = true; _section = GetIntList("section"); }
                return _section;
            }
        }

        /// <summary> dailyReward  </summary>
        private bool isInit_dailyreward;
        private List<List<int>> _dailyreward;
        public List<List<int>> dailyreward
        {
            get
            {
                if (!isInit_dailyreward) { isInit_dailyreward = true; _dailyreward = GetIntList2("dailyreward"); }
                return _dailyreward;
            }
        }

        /// <summary> weeklyReward  </summary>
        private bool isInit_weeklyreward;
        private List<List<int>> _weeklyreward;
        public List<List<int>> weeklyreward
        {
            get
            {
                if (!isInit_weeklyreward) { isInit_weeklyreward = true; _weeklyreward = GetIntList2("weeklyreward"); }
                return _weeklyreward;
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
