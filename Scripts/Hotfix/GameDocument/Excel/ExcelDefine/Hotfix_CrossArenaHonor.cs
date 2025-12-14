using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrossArenaHonor : HotfixConfigBase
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

        /// <summary> 大类  </summary>
        private bool isInit_bigtype;
        private int _bigtype;
        public int bigtype
        {
            get
            {
                if (!isInit_bigtype) { isInit_bigtype = true; _bigtype = GetInt("bigtype"); }
                return _bigtype;
            }
        }

        /// <summary> 参数  </summary>
        private bool isInit_parm;
        private int _parm;
        public int parm
        {
            get
            {
                if (!isInit_parm) { isInit_parm = true; _parm = GetInt("parm"); }
                return _parm;
            }
        }

        /// <summary> 奖励  </summary>
        private bool isInit_award;
        private List<List<int>> _award;
        public List<List<int>> award
        {
            get
            {
                if (!isInit_award) { isInit_award = true; _award = GetIntList2("award"); }
                return _award;
            }
        }

        /// <summary> 任务系统里的任务类型  </summary>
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

        /// <summary> 详情  </summary>
        private bool isInit_desc;
        private int _desc;
        public int desc
        {
            get
            {
                if (!isInit_desc) { isInit_desc = true; _desc = GetInt("desc"); }
                return _desc;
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
