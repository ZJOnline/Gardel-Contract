using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class FeatsRewardConfig : ConfigBase
    {
        /// <summary> 主键 * </summary>
        public int id;
        /// <summary> 奖励数量范围  </summary>
        public int featsneed;
        /// <summary> 任务类型0活跃功勋 1无尽尖塔 2虚空秘境  </summary>
        public int type;
        /// <summary>
        ///基础奖励
        ///只能配2个奖励，UI写死了
        /// </summary>
        public int basicreward;
        /// <summary>
        ///高级奖励：
        ///灵活配置多个，ui可变换，结果需检查
        /// </summary>
        public int advancedreward;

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
