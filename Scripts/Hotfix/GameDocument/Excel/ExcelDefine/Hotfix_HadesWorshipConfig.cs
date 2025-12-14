using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_HadesWorshipConfig : HotfixConfigBase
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

        /// <summary> 供奉消耗  </summary>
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

        /// <summary> 供奉返还(以消耗的类型和ID为奖励）  </summary>
        private bool isInit_returnrewards;
        private List<List<int>> _returnrewards;
        public List<List<int>> returnrewards
        {
            get
            {
                if (!isInit_returnrewards) { isInit_returnrewards = true; _returnrewards = GetIntList2("returnrewards"); }
                return _returnrewards;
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
