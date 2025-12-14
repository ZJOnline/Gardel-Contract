using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_BuffTriggerTarget : HotfixConfigBase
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

        /// <summary> 筛选条件  </summary>
        private bool isInit_condition;
        private List<List<int>> _condition;
        public List<List<int>> condition
        {
            get
            {
                if (!isInit_condition) { isInit_condition = true; _condition = GetIntList2("condition"); }
                return _condition;
            }
        }

        /// <summary> 优先级  </summary>
        private bool isInit_priority;
        private List<int> _priority;
        public List<int> priority
        {
            get
            {
                if (!isInit_priority) { isInit_priority = true; _priority = GetIntList("priority"); }
                return _priority;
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
