using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistBusinessManReward : HotfixConfigBase
    {
        /// <summary> id * </summary>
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

        /// <summary> 完成奖励  </summary>
        private bool isInit_finishreward;
        private List<List<int>> _finishreward;
        public List<List<int>> finishreward
        {
            get
            {
                if (!isInit_finishreward) { isInit_finishreward = true; _finishreward = GetIntList2("finishreward"); }
                return _finishreward;
            }
        }

        /// <summary> 失败保底奖励  </summary>
        private bool isInit_failedreward;
        private List<List<int>> _failedreward;
        public List<List<int>> failedreward
        {
            get
            {
                if (!isInit_failedreward) { isInit_failedreward = true; _failedreward = GetIntList2("failedreward"); }
                return _failedreward;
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
