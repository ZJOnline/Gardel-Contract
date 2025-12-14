using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrazyDuelFloor : ConfigBase
    {
        /// <summary> floor * </summary>
        public int floor;
        /// <summary> 战斗胜利奖励  </summary>
        public List<List<int>> fightreward;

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
