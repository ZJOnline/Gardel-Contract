using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistTimeLimitMission : HotfixConfigBase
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

        /// <summary> 每日开始时间  </summary>
        private bool isInit_startmin;
        private int _startmin;
        public int startmin
        {
            get
            {
                if (!isInit_startmin) { isInit_startmin = true; _startmin = GetInt("startmin"); }
                return _startmin;
            }
        }

        /// <summary> 每日结束时间  </summary>
        private bool isInit_endmin;
        private int _endmin;
        public int endmin
        {
            get
            {
                if (!isInit_endmin) { isInit_endmin = true; _endmin = GetInt("endmin"); }
                return _endmin;
            }
        }

        /// <summary> 任务列表  </summary>
        private bool isInit_missionlist;
        private List<int> _missionlist;
        public List<int> missionlist
        {
            get
            {
                if (!isInit_missionlist) { isInit_missionlist = true; _missionlist = GetIntList("missionlist"); }
                return _missionlist;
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

        /// <summary> 活动展示奖励  </summary>
        private bool isInit_displayrewards;
        private int _displayrewards;
        public int displayrewards
        {
            get
            {
                if (!isInit_displayrewards) { isInit_displayrewards = true; _displayrewards = GetInt("displayrewards"); }
                return _displayrewards;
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

        /// <summary> 对应迷雾森林开放层数  </summary>
        private bool isInit_openlevel;
        private List<int> _openlevel;
        public List<int> openlevel
        {
            get
            {
                if (!isInit_openlevel) { isInit_openlevel = true; _openlevel = GetIntList("openlevel"); }
                return _openlevel;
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
