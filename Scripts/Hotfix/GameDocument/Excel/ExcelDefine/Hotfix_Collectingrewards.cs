using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_Collectingrewards : HotfixConfigBase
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

        /// <summary> 解锁条件  </summary>
        private bool isInit_count;
        private int _count;
        public int count
        {
            get
            {
                if (!isInit_count) { isInit_count = true; _count = GetInt("count"); }
                return _count;
            }
        }

        /// <summary> 解锁奖励  </summary>
        private bool isInit_awards;
        private List<List<int>> _awards;
        public List<List<int>> awards
        {
            get
            {
                if (!isInit_awards) { isInit_awards = true; _awards = GetIntList2("awards"); }
                return _awards;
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
