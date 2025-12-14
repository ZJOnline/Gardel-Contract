using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class BuffCondition : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 生效种族  </summary>
        public int pettype;
        /// <summary> 生效职业  </summary>
        public int petclass;
        /// <summary> 前几个上场的宠物生效  </summary>
        public int onbattleindex;
        /// <summary> 释放者唯一  </summary>
        public bool uniqueattacker;
        /// <summary> 是否只能对Boss生效  </summary>
        public bool isonlyboss;
        /// <summary> 多少秒内只能添加一次buff  </summary>
        public int cd;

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
