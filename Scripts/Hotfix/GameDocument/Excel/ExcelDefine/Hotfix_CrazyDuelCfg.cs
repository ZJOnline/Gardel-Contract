using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrazyDuelCfg : HotfixConfigBase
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

        /// <summary> buff池子  </summary>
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

        /// <summary> 楼层对应buff条数  </summary>
        private bool isInit_floorbuffsize;
        private List<List<int>> _floorbuffsize;
        public List<List<int>> floorbuffsize
        {
            get
            {
                if (!isInit_floorbuffsize) { isInit_floorbuffsize = true; _floorbuffsize = GetIntList2("floorbuffsize"); }
                return _floorbuffsize;
            }
        }

        /// <summary> 刷新荣誉等级解锁  </summary>
        private bool isInit_refreshunlockgradelv;
        private int _refreshunlockgradelv;
        public int refreshunlockgradelv
        {
            get
            {
                if (!isInit_refreshunlockgradelv) { isInit_refreshunlockgradelv = true; _refreshunlockgradelv = GetInt("refreshunlockgradelv"); }
                return _refreshunlockgradelv;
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
