using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistTimeLimitActivity : HotfixConfigBase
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

        /// <summary> 开始时间  </summary>
        private bool isInit_starttime;
        private string _starttime;
        public string starttime
        {
            get
            {
                if (!isInit_starttime) { isInit_starttime = true; _starttime = GetString("starttime"); }
                return _starttime;
            }
        }

        /// <summary> 结束时间  </summary>
        private bool isInit_endtime;
        private string _endtime;
        public string endtime
        {
            get
            {
                if (!isInit_endtime) { isInit_endtime = true; _endtime = GetString("endtime"); }
                return _endtime;
            }
        }

        /// <summary> 活动名称  </summary>
        private bool isInit_activityname;
        private int _activityname;
        public int activityname
        {
            get
            {
                if (!isInit_activityname) { isInit_activityname = true; _activityname = GetInt("activityname"); }
                return _activityname;
            }
        }

        /// <summary> 活动描述  </summary>
        private bool isInit_activitydes;
        private int _activitydes;
        public int activitydes
        {
            get
            {
                if (!isInit_activitydes) { isInit_activitydes = true; _activitydes = GetInt("activitydes"); }
                return _activitydes;
            }
        }

        /// <summary> 活动类型  </summary>
        private bool isInit_activitytype;
        private int _activitytype;
        public int activitytype
        {
            get
            {
                if (!isInit_activitytype) { isInit_activitytype = true; _activitytype = GetInt("activitytype"); }
                return _activitytype;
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
