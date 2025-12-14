using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MonsterDifficulty : ConfigBase
    {
        /// <summary> 主线关卡id * </summary>
        public int id;
        /// <summary> 秘境探索扫荡奖励  </summary>
        public List<List<int>> patrolsweepreward;
        /// <summary> 秘境探索战斗事件固定奖励  </summary>
        public List<List<int>> patrolfixedbastardreward;
        /// <summary> 秘境探索BOSS固定奖励  </summary>
        public List<List<int>> patrolfixedbossreward;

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
