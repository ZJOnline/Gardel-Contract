using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CrazyDuelCfg : ConfigBase
    {
        /// <summary> id * </summary>
        public int id;
        /// <summary> buff池子  </summary>
        public List<int> buffpool;
        /// <summary> 楼层对应buff条数  </summary>
        public List<List<int>> floorbuffsize;
        /// <summary> 刷新荣誉等级解锁  </summary>
        public int refreshunlockgradelv;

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
