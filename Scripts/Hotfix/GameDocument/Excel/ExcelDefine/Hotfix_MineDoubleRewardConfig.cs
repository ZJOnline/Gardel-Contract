using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MineDoubleRewardConfig : HotfixConfigBase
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

        /// <summary> 奖励开启时间  </summary>
        private bool isInit_startime;
        private int _startime;
        public int startime
        {
            get
            {
                if (!isInit_startime) { isInit_startime = true; _startime = GetInt("startime"); }
                return _startime;
            }
        }

        /// <summary> 奖励关闭时间  </summary>
        private bool isInit_endtime;
        private int _endtime;
        public int endtime
        {
            get
            {
                if (!isInit_endtime) { isInit_endtime = true; _endtime = GetInt("endtime"); }
                return _endtime;
            }
        }

        /// <summary> 额外奖励千分比  </summary>
        private bool isInit_extrarewardrate;
        private int _extrarewardrate;
        public int extrarewardrate
        {
            get
            {
                if (!isInit_extrarewardrate) { isInit_extrarewardrate = true; _extrarewardrate = GetInt("extrarewardrate"); }
                return _extrarewardrate;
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
