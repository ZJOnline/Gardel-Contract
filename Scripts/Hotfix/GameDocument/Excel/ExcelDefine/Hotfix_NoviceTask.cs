using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_NoviceTask : HotfixConfigBase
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

        /// <summary> 开放领取  </summary>
        private bool isInit_openday;
        private int _openday;
        public int openday
        {
            get
            {
                if (!isInit_openday) { isInit_openday = true; _openday = GetInt("openday"); }
                return _openday;
            }
        }

        /// <summary> 任务可完成期限  </summary>
        private bool isInit_closeday;
        private int _closeday;
        public int closeday
        {
            get
            {
                if (!isInit_closeday) { isInit_closeday = true; _closeday = GetInt("closeday"); }
                return _closeday;
            }
        }

        /// <summary> 展示结束时间  </summary>
        private bool isInit_enddisplay;
        private int _enddisplay;
        public int enddisplay
        {
            get
            {
                if (!isInit_enddisplay) { isInit_enddisplay = true; _enddisplay = GetInt("enddisplay"); }
                return _enddisplay;
            }
        }

        /// <summary> 任务名称  </summary>
        private bool isInit_missionname;
        private int _missionname;
        public int missionname
        {
            get
            {
                if (!isInit_missionname) { isInit_missionname = true; _missionname = GetInt("missionname"); }
                return _missionname;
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

        /// <summary> 任务完成积分奖励  </summary>
        private bool isInit_pointreward;
        private int _pointreward;
        public int pointreward
        {
            get
            {
                if (!isInit_pointreward) { isInit_pointreward = true; _pointreward = GetInt("pointreward"); }
                return _pointreward;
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
