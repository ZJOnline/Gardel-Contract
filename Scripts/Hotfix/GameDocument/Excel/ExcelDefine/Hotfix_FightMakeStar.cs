using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightMakeStar : HotfixConfigBase
    {
        /// <summary> 副本id * </summary>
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

        /// <summary> 评星条件  </summary>
        private bool isInit_starcondition;
        private List<int> _starcondition;
        public List<int> starcondition
        {
            get
            {
                if (!isInit_starcondition) { isInit_starcondition = true; _starcondition = GetIntList("starcondition"); }
                return _starcondition;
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
