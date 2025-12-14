using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_TheWarTargetConfig : HotfixConfigBase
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

        /// <summary> 额外条件  </summary>
        private bool isInit_addtion;
        private int _addtion;
        public int addtion
        {
            get
            {
                if (!isInit_addtion) { isInit_addtion = true; _addtion = GetInt("addtion"); }
                return _addtion;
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

        /// <summary> 任务完成普通奖励  </summary>
        private bool isInit_finishnormalreward;
        private List<List<int>> _finishnormalreward;
        public List<List<int>> finishnormalreward
        {
            get
            {
                if (!isInit_finishnormalreward) { isInit_finishnormalreward = true; _finishnormalreward = GetIntList2("finishnormalreward"); }
                return _finishnormalreward;
            }
        }

        /// <summary> 任务完成远征奖励  </summary>
        private bool isInit_finishwarreward;
        private List<List<int>> _finishwarreward;
        public List<List<int>> finishwarreward
        {
            get
            {
                if (!isInit_finishwarreward) { isInit_finishwarreward = true; _finishwarreward = GetIntList2("finishwarreward"); }
                return _finishwarreward;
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
