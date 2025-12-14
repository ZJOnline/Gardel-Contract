using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ZeroCostPurchaseCfg : HotfixConfigBase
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

        /// <summary> 购买需求  </summary>
        private bool isInit_consume;
        private List<int> _consume;
        public List<int> consume
        {
            get
            {
                if (!isInit_consume) { isInit_consume = true; _consume = GetIntList("consume"); }
                return _consume;
            }
        }

        /// <summary> 返还奖励  </summary>
        private bool isInit_delayreward;
        private List<List<int>> _delayreward;
        public List<List<int>> delayreward
        {
            get
            {
                if (!isInit_delayreward) { isInit_delayreward = true; _delayreward = GetIntList2("delayreward"); }
                return _delayreward;
            }
        }

        /// <summary> 即得奖励  </summary>
        private bool isInit_instantreward;
        private List<int> _instantreward;
        public List<int> instantreward
        {
            get
            {
                if (!isInit_instantreward) { isInit_instantreward = true; _instantreward = GetIntList("instantreward"); }
                return _instantreward;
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
