using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MainLineQuickOnHook : HotfixConfigBase
    {
        /// <summary> 次数 * </summary>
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

        /// <summary> 获得奖励时长  </summary>
        private bool isInit_time;
        private int _time;
        public int time
        {
            get
            {
                if (!isInit_time) { isInit_time = true; _time = GetInt("time"); }
                return _time;
            }
        }

        /// <summary> 消耗  </summary>
        private bool isInit_consumes;
        private List<int> _consumes;
        public List<int> consumes
        {
            get
            {
                if (!isInit_consumes) { isInit_consumes = true; _consumes = GetIntList("consumes"); }
                return _consumes;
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
