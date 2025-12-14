using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_DailyMission : HotfixConfigBase
    {
        /// <summary> 序号 * </summary>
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

        /// <summary> 任务描述  </summary>
        private bool isInit_missiondesc;
        private int _missiondesc;
        public int missiondesc
        {
            get
            {
                if (!isInit_missiondesc) { isInit_missiondesc = true; _missiondesc = GetInt("missiondesc"); }
                return _missiondesc;
            }
        }

        /// <summary> 描述2  </summary>
        private bool isInit_desc2;
        private int _desc2;
        public int desc2
        {
            get
            {
                if (!isInit_desc2) { isInit_desc2 = true; _desc2 = GetInt("desc2"); }
                return _desc2;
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

        /// <summary> 任务完成奖励  </summary>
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
