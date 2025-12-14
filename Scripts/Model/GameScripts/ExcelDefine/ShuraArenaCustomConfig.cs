using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ShuraArenaCustomConfig : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 挑战位fightmakeid  </summary>
        public int custom;
        /// <summary> 头像框  </summary>
        public int avatar;
        /// <summary> 每日结算奖励  </summary>
        public int reward;
        /// <summary> buff加成  </summary>
        public int buff;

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
