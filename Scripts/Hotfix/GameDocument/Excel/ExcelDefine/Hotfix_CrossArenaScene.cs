using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CrossArenaScene : HotfixConfigBase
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

        /// <summary> 排队个数  </summary>
        private bool isInit_queuenum;
        private int _queuenum;
        public int queuenum
        {
            get
            {
                if (!isInit_queuenum) { isInit_queuenum = true; _queuenum = GetInt("queuenum"); }
                return _queuenum;
            }
        }

        /// <summary> 道场解锁特权等级  </summary>
        private bool isInit_honorlv;
        private int _honorlv;
        public int honorlv
        {
            get
            {
                if (!isInit_honorlv) { isInit_honorlv = true; _honorlv = GetInt("honorlv"); }
                return _honorlv;
            }
        }

        /// <summary> 上擂消耗  </summary>
        private bool isInit_uptablexh;
        private List<int> _uptablexh;
        public List<int> uptablexh
        {
            get
            {
                if (!isInit_uptablexh) { isInit_uptablexh = true; _uptablexh = GetIntList("uptablexh"); }
                return _uptablexh;
            }
        }

        /// <summary> 擂台准备时间S  </summary>
        private bool isInit_readytime;
        private int _readytime;
        public int readytime
        {
            get
            {
                if (!isInit_readytime) { isInit_readytime = true; _readytime = GetInt("readytime"); }
                return _readytime;
            }
        }

        /// <summary> 结算时间S  </summary>
        private bool isInit_settletime;
        private int _settletime;
        public int settletime
        {
            get
            {
                if (!isInit_settletime) { isInit_settletime = true; _settletime = GetInt("settletime"); }
                return _settletime;
            }
        }

        /// <summary> 两玩家打雷估计时间  </summary>
        private bool isInit_vstime;
        private int _vstime;
        public int vstime
        {
            get
            {
                if (!isInit_vstime) { isInit_vstime = true; _vstime = GetInt("vstime"); }
                return _vstime;
            }
        }

        /// <summary> 积分系数  </summary>
        private bool isInit_graderate;
        private int _graderate;
        public int graderate
        {
            get
            {
                if (!isInit_graderate) { isInit_graderate = true; _graderate = GetInt("graderate"); }
                return _graderate;
            }
        }

        /// <summary> 任务积分系数  </summary>
        private bool isInit_taskgraderate;
        private int _taskgraderate;
        public int taskgraderate
        {
            get
            {
                if (!isInit_taskgraderate) { isInit_taskgraderate = true; _taskgraderate = GetInt("taskgraderate"); }
                return _taskgraderate;
            }
        }

        /// <summary> 连胜积分  </summary>
        private bool isInit_wingradecot;
        private List<int> _wingradecot;
        public List<int> wingradecot
        {
            get
            {
                if (!isInit_wingradecot) { isInit_wingradecot = true; _wingradecot = GetIntList("wingradecot"); }
                return _wingradecot;
            }
        }

        /// <summary> 积分奖励  </summary>
        private bool isInit_awardgrade;
        private List<int> _awardgrade;
        public List<int> awardgrade
        {
            get
            {
                if (!isInit_awardgrade) { isInit_awardgrade = true; _awardgrade = GetIntList("awardgrade"); }
                return _awardgrade;
            }
        }

        /// <summary> 擂台名字  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 资源图  </summary>
        private bool isInit_resimg;
        private string _resimg;
        public string resimg
        {
            get
            {
                if (!isInit_resimg) { isInit_resimg = true; _resimg = GetString("resimg"); }
                return _resimg;
            }
        }

        /// <summary> 背景资源  </summary>
        private bool isInit_bgres;
        private string _bgres;
        public string bgres
        {
            get
            {
                if (!isInit_bgres) { isInit_bgres = true; _bgres = GetString("bgres"); }
                return _bgres;
            }
        }

        /// <summary> 道场进阶BOSS  </summary>
        private bool isInit_boss;
        private int _boss;
        public int boss
        {
            get
            {
                if (!isInit_boss) { isInit_boss = true; _boss = GetInt("boss"); }
                return _boss;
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
