using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TimeLimitActivityTask : HotfixConfigBase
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

        /// <summary> 任务类型  </summary>
        private bool isInit_missiontype;
        private int _missiontype;
        public int missiontype
        {
            get
            {
                if (!isInit_missiontype) { isInit_missiontype = true; _missiontype = GetInt("missiontype"); }
                return _missiontype;
            }
        }

        /// <summary> 任务目标次数  </summary>
        private bool isInit_targetcount;
        private int _targetcount;
        public int targetcount
        {
            get
            {
                if (!isInit_targetcount) { isInit_targetcount = true; _targetcount = GetInt("targetcount"); }
                return _targetcount;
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
