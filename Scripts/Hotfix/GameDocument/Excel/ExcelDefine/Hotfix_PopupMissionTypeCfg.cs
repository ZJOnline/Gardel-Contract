using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PopupMissionTypeCfg : HotfixConfigBase
    {
        /// <summary> 任务类型 * </summary>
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

        /// <summary> 下次弹窗间隔时间(s)  </summary>
        private bool isInit_nextpoptime;
        private int _nextpoptime;
        public int nextpoptime
        {
            get
            {
                if (!isInit_nextpoptime) { isInit_nextpoptime = true; _nextpoptime = GetInt("nextpoptime"); }
                return _nextpoptime;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "missiontype":
					return missiontype;
				default:
					return null;
			}
		}
    }
}
