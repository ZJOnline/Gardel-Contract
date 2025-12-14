using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PatrolMissionConfig : HotfixConfigBase
    {
        /// <summary> Mission表id * </summary>
        private bool isInit_missionid;
        private int _missionid;
        public int missionid
        {
            get
            {
                if (!isInit_missionid) { isInit_missionid = true; _missionid = GetInt("missionid"); }
                return _missionid;
            }
        }

        /// <summary> 限时(分)  </summary>
        private bool isInit_limittime;
        private int _limittime;
        public int limittime
        {
            get
            {
                if (!isInit_limittime) { isInit_limittime = true; _limittime = GetInt("limittime"); }
                return _limittime;
            }
        }

        /// <summary> 奖励提高千分比  </summary>
        private bool isInit_rewarduprate;
        private int _rewarduprate;
        public int rewarduprate
        {
            get
            {
                if (!isInit_rewarduprate) { isInit_rewarduprate = true; _rewarduprate = GetInt("rewarduprate"); }
                return _rewarduprate;
            }
        }

        /// <summary> 任务介绍  </summary>
        private bool isInit_introduce;
        private int _introduce;
        public int introduce
        {
            get
            {
                if (!isInit_introduce) { isInit_introduce = true; _introduce = GetInt("introduce"); }
                return _introduce;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "missionid":
					return missionid;
				default:
					return null;
			}
		}
    }
}
