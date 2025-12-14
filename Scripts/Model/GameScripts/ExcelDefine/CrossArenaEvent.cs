using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrossArenaEvent : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 类型  </summary>
        public int type;
        /// <summary> 执行类型  </summary>
        public int exetype;
        /// <summary> 战斗ID  </summary>
        public int fightmakeid;
        /// <summary> 奖励  </summary>
        public List<List<int>> award;
        /// <summary> 奖励2（二选一奖励）  </summary>
        public List<List<int>> award2;
        /// <summary> 事件标题  </summary>
        public int title;
        /// <summary> 事件描述  </summary>
        public int desc;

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
