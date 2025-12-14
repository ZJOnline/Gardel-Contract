using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrazyDuelFloor : HotfixConfigBase
    {
        /// <summary> floor * </summary>
        private bool isInit_floor;
        private int _floor;
        public int floor
        {
            get
            {
                if (!isInit_floor) { isInit_floor = true; _floor = GetInt("floor"); }
                return _floor;
            }
        }

        /// <summary> 战斗胜利奖励  </summary>
        private bool isInit_fightreward;
        private List<List<int>> _fightreward;
        public List<List<int>> fightreward
        {
            get
            {
                if (!isInit_fightreward) { isInit_fightreward = true; _fightreward = GetIntList2("fightreward"); }
                return _fightreward;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "floor":
					return floor;
				default:
					return null;
			}
		}
    }
}
