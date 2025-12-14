using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ResourceCopy : ConfigBase
    {
        /// <summary> 序号 * </summary>
        public int id;
        /// <summary> 副本类型  </summary>
        public int type;
        /// <summary> 类型内关卡Id  </summary>
        public int typepassindex;
        /// <summary> 解锁等级  </summary>
        public int unlocklv;
        /// <summary> 阵容Id  </summary>
        public int fightmakeid;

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
