using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class MainLineQuickOnHook : ConfigBase
    {
        /// <summary> 次数 * </summary>
        public int id;
        /// <summary> 获得奖励时长  </summary>
        public int time;
        /// <summary> 消耗  </summary>
        public List<int> consumes;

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
