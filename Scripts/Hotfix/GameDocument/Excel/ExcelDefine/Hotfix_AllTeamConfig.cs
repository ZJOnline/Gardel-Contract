using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_AllTeamConfig : HotfixConfigBase
    {
        /// <summary> 队伍编号 * </summary>
        private bool isInit_teamtype;
        private int _teamtype;
        public int teamtype
        {
            get
            {
                if (!isInit_teamtype) { isInit_teamtype = true; _teamtype = GetInt("teamtype"); }
                return _teamtype;
            }
        }

        /// <summary> 队伍名字  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 包含的小队编号  </summary>
        private bool isInit_teamnumbers;
        private List<int> _teamnumbers;
        public List<int> teamnumbers
        {
            get
            {
                if (!isInit_teamnumbers) { isInit_teamnumbers = true; _teamnumbers = GetIntList("teamnumbers"); }
                return _teamnumbers;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "teamtype":
					return teamtype;
				default:
					return null;
			}
		}
    }
}
