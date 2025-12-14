using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MainLineNodeShowReward : HotfixConfigBase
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

        /// <summary> 展示奖励  </summary>
        private bool isInit_onshowreward;
        private List<int> _onshowreward;
        public List<int> onshowreward
        {
            get
            {
                if (!isInit_onshowreward) { isInit_onshowreward = true; _onshowreward = GetIntList("onshowreward"); }
                return _onshowreward;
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
