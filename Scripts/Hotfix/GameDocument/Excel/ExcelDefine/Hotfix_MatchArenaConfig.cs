using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MatchArenaConfig : HotfixConfigBase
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

        /// <summary> 匹配赛每日开启时间段  </summary>
        private bool isInit_matchtimescope;
        private List<List<int>> _matchtimescope;
        public List<List<int>> matchtimescope
        {
            get
            {
                if (!isInit_matchtimescope) { isInit_matchtimescope = true; _matchtimescope = GetIntList2("matchtimescope"); }
                return _matchtimescope;
            }
        }

        /// <summary> 排位赛每日开启时间段  </summary>
        private bool isInit_timescope;
        private List<List<int>> _timescope;
        public List<List<int>> timescope
        {
            get
            {
                if (!isInit_timescope) { isInit_timescope = true; _timescope = GetIntList2("timescope"); }
                return _timescope;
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
