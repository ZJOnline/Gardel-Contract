using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistSeasonConfig : HotfixConfigBase
    {
        /// <summary> 赛季id * </summary>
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

        /// <summary> 名称  </summary>
        private bool isInit_name;
        private string _name;
        public string name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetString("name"); }
                return _name;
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
