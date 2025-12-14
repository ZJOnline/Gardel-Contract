using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class ActivityExtraConfig : ConfigBase
    {
        /// <summary> 编号 * </summary>
        public int id;
        /// <summary> 外敌入侵活动展示奖励(链接ReawrdConfig表)  </summary>
        public int showrewards_enemyintrusion;
        /// <summary> 刮刮乐概率公式配置  </summary>
        public List<List<int>> scratchoddconfig;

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
