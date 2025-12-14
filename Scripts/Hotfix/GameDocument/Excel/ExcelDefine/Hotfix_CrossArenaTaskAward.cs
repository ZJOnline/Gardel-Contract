using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrossArenaTaskAward : HotfixConfigBase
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

        /// <summary> 任务ID  </summary>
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

        /// <summary> 道场ID  </summary>
        private bool isInit_sceneid;
        private int _sceneid;
        public int sceneid
        {
            get
            {
                if (!isInit_sceneid) { isInit_sceneid = true; _sceneid = GetInt("sceneid"); }
                return _sceneid;
            }
        }

        /// <summary> 进度  </summary>
        private bool isInit_plan;
        private int _plan;
        public int plan
        {
            get
            {
                if (!isInit_plan) { isInit_plan = true; _plan = GetInt("plan"); }
                return _plan;
            }
        }

        /// <summary> 前端展示积分  </summary>
        private bool isInit_show;
        private int _show;
        public int show
        {
            get
            {
                if (!isInit_show) { isInit_show = true; _show = GetInt("show"); }
                return _show;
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
