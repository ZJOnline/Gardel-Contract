using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrazyDuelDan : HotfixConfigBase
    {
        /// <summary> dan * </summary>
        private bool isInit_dan;
        private int _dan;
        public int dan
        {
            get
            {
                if (!isInit_dan) { isInit_dan = true; _dan = GetInt("dan"); }
                return _dan;
            }
        }

        /// <summary> buff库  </summary>
        private bool isInit_buffpool;
        private List<int> _buffpool;
        public List<int> buffpool
        {
            get
            {
                if (!isInit_buffpool) { isInit_buffpool = true; _buffpool = GetIntList("buffpool"); }
                return _buffpool;
            }
        }

        /// <summary> buff数  </summary>
        private bool isInit_buffnum;
        private int _buffnum;
        public int buffnum
        {
            get
            {
                if (!isInit_buffnum) { isInit_buffnum = true; _buffnum = GetInt("buffnum"); }
                return _buffnum;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "dan":
					return dan;
				default:
					return null;
			}
		}
    }
}
