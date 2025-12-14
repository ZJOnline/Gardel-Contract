using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ActivityBossConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 战斗id  </summary>
        public int fightmakeid;
        /// <summary> 可挑战次数  </summary>
        public int times;
        /// <summary> 购买消耗  </summary>
        public List<int> buyprice;
        /// <summary> 开放等级  </summary>
        public int unlocklevel;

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
