using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MatchArenaSeasonConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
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

        /// <summary> 开启时间  </summary>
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

        /// <summary> 赛季跨服排行榜结算奖励  </summary>
        private bool isInit_crossrankingrewards;
        private List<int> _crossrankingrewards;
        public List<int> crossrankingrewards
        {
            get
            {
                if (!isInit_crossrankingrewards) { isInit_crossrankingrewards = true; _crossrankingrewards = GetIntList("crossrankingrewards"); }
                return _crossrankingrewards;
            }
        }

        /// <summary> 赛季限定显示特效  </summary>
        private bool isInit_limitrewardeffect;
        private string _limitrewardeffect;
        public string limitrewardeffect
        {
            get
            {
                if (!isInit_limitrewardeffect) { isInit_limitrewardeffect = true; _limitrewardeffect = GetString("limitrewardeffect"); }
                return _limitrewardeffect;
            }
        }

        /// <summary> 赛季限定图片名字  </summary>
        private bool isInit_limitrewardname;
        private string _limitrewardname;
        public string limitrewardname
        {
            get
            {
                if (!isInit_limitrewardname) { isInit_limitrewardname = true; _limitrewardname = GetString("limitrewardname"); }
                return _limitrewardname;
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
