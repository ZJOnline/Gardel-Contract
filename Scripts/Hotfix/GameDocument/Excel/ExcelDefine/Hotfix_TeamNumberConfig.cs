using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TeamNumberConfig : HotfixConfigBase
    {
        /// <summary> 小队编号 * </summary>
        private bool isInit_teamnum;
        private int _teamnum;
        public int teamnum
        {
            get
            {
                if (!isInit_teamnum) { isInit_teamnum = true; _teamnum = GetInt("teamnum"); }
                return _teamnum;
            }
        }

        /// <summary> 小队名字  </summary>
        private bool isInit_teamname;
        private int _teamname;
        public int teamname
        {
            get
            {
                if (!isInit_teamname) { isInit_teamname = true; _teamname = GetInt("teamname"); }
                return _teamname;
            }
        }

        /// <summary>   </summary>
        private bool isInit_teamtypenum;
        private int _teamtypenum;
        public int teamtypenum
        {
            get
            {
                if (!isInit_teamtypenum) { isInit_teamtypenum = true; _teamtypenum = GetInt("teamtypenum"); }
                return _teamtypenum;
            }
        }

        /// <summary>   </summary>
        private bool isInit_battlesubtypeenum;
        private List<int> _battlesubtypeenum;
        public List<int> battlesubtypeenum
        {
            get
            {
                if (!isInit_battlesubtypeenum) { isInit_battlesubtypeenum = true; _battlesubtypeenum = GetIntList("battlesubtypeenum"); }
                return _battlesubtypeenum;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "teamnum":
					return teamnum;
				default:
					return null;
			}
		}
    }
}
