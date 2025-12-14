using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightEnemyRandom : ConfigBase
    {
        /// <summary> FightMakeId * </summary>
        public int id;
        /// <summary> 模板Id(FightEnemyTemplate)  </summary>
        public int templateid;
        /// <summary> 等级   </summary>
        public int level;
        /// <summary> 品质  </summary>
        public int rarity;
        /// <summary> 进化等级  </summary>
        public int evolution;
        /// <summary> 生成阵容  </summary>
        public List<int> enemy;
        /// <summary> Boss位置  </summary>
        public int bossindex;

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
