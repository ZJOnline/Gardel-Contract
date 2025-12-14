using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class PrivilegedCardCfg : ConfigBase
    {
        /// <summary> 不要改id * </summary>
        public int id;
        /// <summary> 购买即得奖励  </summary>
        public List<List<int>> instantreward;
        /// <summary> 增加对应功能使用次数  </summary>
        public List<List<int>> addcount;
        /// <summary> 购买品项Id  </summary>
        public int rechargeproductid;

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
