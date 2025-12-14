using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class GrowthFundConfig : ConfigBase
    {
        /// <summary> 成长基金id * </summary>
        public int id;
        /// <summary> 玩家达成等级  </summary>
        public int targetplayerlv;
        /// <summary> 奖励(Reward表ID)  </summary>
        public int reward;
        /// <summary> 任务  </summary>
        public int describ;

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
