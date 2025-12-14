using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TrainingLuckCard : HotfixConfigBase
    {
        /// <summary> 类型 * </summary>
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

        /// <summary> 1次消耗  </summary>
        private bool isInit_cost1;
        private List<int> _cost1;
        public List<int> cost1
        {
            get
            {
                if (!isInit_cost1) { isInit_cost1 = true; _cost1 = GetIntList("cost1"); }
                return _cost1;
            }
        }

        /// <summary> 3次消耗  </summary>
        private bool isInit_cost3;
        private List<int> _cost3;
        public List<int> cost3
        {
            get
            {
                if (!isInit_cost3) { isInit_cost3 = true; _cost3 = GetIntList("cost3"); }
                return _cost3;
            }
        }

        /// <summary> 描述  </summary>
        private bool isInit_desc;
        private int _desc;
        public int desc
        {
            get
            {
                if (!isInit_desc) { isInit_desc = true; _desc = GetInt("desc"); }
                return _desc;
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
