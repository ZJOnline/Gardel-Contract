using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MistMonsterFightConfig : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 怪物fightMakeId  </summary>
        public List<int> fightmakeid;
        /// <summary> 怪物战斗奖励  </summary>
        public List<List<int>> battlereward;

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
