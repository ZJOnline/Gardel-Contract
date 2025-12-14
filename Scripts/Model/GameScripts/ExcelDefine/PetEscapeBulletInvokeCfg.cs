using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PetEscapeBulletInvokeCfg : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> 区间时间(秒)  </summary>
        public List<int> rangetime;
        /// <summary> 发射时间间隔(毫秒)  </summary>
        public int invokeinterval;
        /// <summary> 发射点  </summary>
        public List<int> invokepoints;
        /// <summary> 随机发射点数量  </summary>
        public int invokepointnum;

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
