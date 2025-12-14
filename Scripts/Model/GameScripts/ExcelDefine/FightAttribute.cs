using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FightAttribute : ConfigBase
    {
        /// <summary> 属性Id * </summary>
        public int id;
        /// <summary> 是否是百比值  </summary>
        public int ispersent;
        /// <summary> 玩家基础属性  </summary>
        public Fix64 playerdefault;
        /// <summary> 变化时是否飘字  </summary>
        public bool isshowchange;
        /// <summary> 是否有最小百分比加成限制  </summary>
        public bool islimitminpersent;
        /// <summary> 最小加成百分比  </summary>
        public int minpersent;
        /// <summary> 是否有最大百分比加成限制  </summary>
        public bool islimitmaxpersent;
        /// <summary> Boss是否有最大百分比加成限制  </summary>
        public bool islimitmaxpersent_boss;
        /// <summary> 最大加成百分比  </summary>
        public int maxpersent;
        /// <summary> 是否有最小值限制  </summary>
        public bool islimitminvalue;
        /// <summary> 最小值  </summary>
        public int minvalue;
        /// <summary> 是否有最大值限制  </summary>
        public bool islimitmaxvalue;
        /// <summary> 最大值  </summary>
        public int maxvalue;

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
