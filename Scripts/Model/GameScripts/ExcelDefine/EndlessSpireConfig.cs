using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class EndlessSpireConfig : ConfigBase
    {
        /// <summary> 塔层ID * </summary>
        public int spirelv;
        /// <summary> 怪物阵容ID  </summary>
        public int monsterteamid;
        /// <summary> 该层楼的皮肤预制  </summary>
        public int skinprefab;
        /// <summary> 等级限制  </summary>
        public int lvlimit;
        /// <summary> 跳过需要的层数  </summary>
        public int jumpbattlelvl;

		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "spirelv":
					return spirelv;
				default:
					return null;
			}
		}
    }
}
