using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ActivityExtraConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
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

        /// <summary> 外敌入侵活动展示奖励(链接ReawrdConfig表)  </summary>
        private bool isInit_showrewards_enemyintrusion;
        private int _showrewards_enemyintrusion;
        public int showrewards_enemyintrusion
        {
            get
            {
                if (!isInit_showrewards_enemyintrusion) { isInit_showrewards_enemyintrusion = true; _showrewards_enemyintrusion = GetInt("showrewards_enemyintrusion"); }
                return _showrewards_enemyintrusion;
            }
        }

        /// <summary> 刮刮乐概率公式配置  </summary>
        private bool isInit_scratchoddconfig;
        private List<List<int>> _scratchoddconfig;
        public List<List<int>> scratchoddconfig
        {
            get
            {
                if (!isInit_scratchoddconfig) { isInit_scratchoddconfig = true; _scratchoddconfig = GetIntList2("scratchoddconfig"); }
                return _scratchoddconfig;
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
