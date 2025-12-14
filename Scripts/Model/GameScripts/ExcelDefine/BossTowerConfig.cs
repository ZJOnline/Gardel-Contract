using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class BossTowerConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 解锁等级  </summary>
        public int unlevel;
        /// <summary> 地狱怪物首通奖励  </summary>
        public int unbeatablefirstreward;
        /// <summary> 地狱怪物阵容ID  </summary>
        public int unbeatablefightmakeid;
        /// <summary> 通关次数限制  </summary>
        public int passlimit;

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
