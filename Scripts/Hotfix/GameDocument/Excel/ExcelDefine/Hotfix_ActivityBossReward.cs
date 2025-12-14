using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ActivityBossReward : HotfixConfigBase
    {
        /// <summary> 道具ID  </summary>
        private bool isInit_reward;
        private List<int> _reward;
        public List<int> reward
        {
            get
            {
                if (!isInit_reward) { isInit_reward = true; _reward = GetIntList("reward"); }
                return _reward;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
