using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_NoviceCredit : HotfixConfigBase
    {
        /// <summary> 积分 * </summary>
        private bool isInit_points;
        private int _points;
        public int points
        {
            get
            {
                if (!isInit_points) { isInit_points = true; _points = GetInt("points"); }
                return _points;
            }
        }

        /// <summary> 奖励  </summary>
        private bool isInit_award;
        private List<int> _award;
        public List<int> award
        {
            get
            {
                if (!isInit_award) { isInit_award = true; _award = GetIntList("award"); }
                return _award;
            }
        }

        /// <summary> 预制皮肤  </summary>
        private bool isInit_prefabskin;
        private string _prefabskin;
        public string prefabskin
        {
            get
            {
                if (!isInit_prefabskin) { isInit_prefabskin = true; _prefabskin = GetString("prefabskin"); }
                return _prefabskin;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "points":
					return points;
				default:
					return null;
			}
		}
    }
}
