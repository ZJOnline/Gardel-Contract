using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_DailyFirstRecharge : HotfixConfigBase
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

        /// <summary> 额外探宝次数奖励的天数  </summary>
        private bool isInit_extratimesday;
        private List<int> _extratimesday;
        public List<int> extratimesday
        {
            get
            {
                if (!isInit_extratimesday) { isInit_extratimesday = true; _extratimesday = GetIntList("extratimesday"); }
                return _extratimesday;
            }
        }

        /// <summary> 宝塔奖励  </summary>
        private bool isInit_towerreward;
        private List<List<int>> _towerreward;
        public List<List<int>> towerreward
        {
            get
            {
                if (!isInit_towerreward) { isInit_towerreward = true; _towerreward = GetIntList2("towerreward"); }
                return _towerreward;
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
