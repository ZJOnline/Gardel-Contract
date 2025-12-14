using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FeatsRewardConfig : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
        private bool isInit_id;
        private int _id;
        public int id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetInt("id"); }
                return _id;
            }
        }

        /// <summary> 奖励数量范围  </summary>
        private bool isInit_featsneed;
        private int _featsneed;
        public int featsneed
        {
            get
            {
                if (!isInit_featsneed) { isInit_featsneed = true; _featsneed = GetInt("featsneed"); }
                return _featsneed;
            }
        }

        /// <summary> 任务类型0活跃功勋 1无尽尖塔 2虚空秘境  </summary>
        private bool isInit_type;
        private int _type;
        public int type
        {
            get
            {
                if (!isInit_type) { isInit_type = true; _type = GetInt("type"); }
                return _type;
            }
        }

        /// <summary>
        ///基础奖励
        ///只能配2个奖励，UI写死了
        /// </summary>
        private bool isInit_basicreward;
        private int _basicreward;
        public int basicreward
        {
            get
            {
                if (!isInit_basicreward) { isInit_basicreward = true; _basicreward = GetInt("basicreward"); }
                return _basicreward;
            }
        }

        /// <summary>
        ///高级奖励：
        ///灵活配置多个，ui可变换，结果需检查
        /// </summary>
        private bool isInit_advancedreward;
        private int _advancedreward;
        public int advancedreward
        {
            get
            {
                if (!isInit_advancedreward) { isInit_advancedreward = true; _advancedreward = GetInt("advancedreward"); }
                return _advancedreward;
            }
        }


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
