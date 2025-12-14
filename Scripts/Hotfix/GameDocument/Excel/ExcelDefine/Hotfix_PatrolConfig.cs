using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PatrolConfig : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 开启巡逻队消耗  </summary>
        private bool isInit_patrolconsume;
        private List<int> _patrolconsume;
        public List<int> patrolconsume
        {
            get
            {
                if (!isInit_patrolconsume) { isInit_patrolconsume = true; _patrolconsume = GetIntList("patrolconsume"); }
                return _patrolconsume;
            }
        }

        /// <summary> 激怒增加贪婪值  </summary>
        private bool isInit_irritategreed;
        private int _irritategreed;
        public int irritategreed
        {
            get
            {
                if (!isInit_irritategreed) { isInit_irritategreed = true; _irritategreed = GetInt("irritategreed"); }
                return _irritategreed;
            }
        }

        /// <summary> 探索事件1贪婪值变化  </summary>
        private bool isInit_explore1greed;
        private int _explore1greed;
        public int explore1greed
        {
            get
            {
                if (!isInit_explore1greed) { isInit_explore1greed = true; _explore1greed = GetInt("explore1greed"); }
                return _explore1greed;
            }
        }

        /// <summary> 探索事件2贪婪值变化  </summary>
        private bool isInit_explore2greed;
        private int _explore2greed;
        public int explore2greed
        {
            get
            {
                if (!isInit_explore2greed) { isInit_explore2greed = true; _explore2greed = GetInt("explore2greed"); }
                return _explore2greed;
            }
        }

        /// <summary> 探索事件3贪婪值变化  </summary>
        private bool isInit_explore3greed;
        private int _explore3greed;
        public int explore3greed
        {
            get
            {
                if (!isInit_explore3greed) { isInit_explore3greed = true; _explore3greed = GetInt("explore3greed"); }
                return _explore3greed;
            }
        }

        /// <summary> 失败重新挑战消耗时光卷轴  </summary>
        private bool isInit_challengeagain;
        private List<int> _challengeagain;
        public List<int> challengeagain
        {
            get
            {
                if (!isInit_challengeagain) { isInit_challengeagain = true; _challengeagain = GetIntList("challengeagain"); }
                return _challengeagain;
            }
        }

        /// <summary> 时光卷轴价格（钻石）  </summary>
        private bool isInit_timeroll;
        private List<int> _timeroll;
        public List<int> timeroll
        {
            get
            {
                if (!isInit_timeroll) { isInit_timeroll = true; _timeroll = GetIntList("timeroll"); }
                return _timeroll;
            }
        }

        /// <summary> 探索事件1  </summary>
        private bool isInit_expolre1;
        private List<List<int>> _expolre1;
        public List<List<int>> expolre1
        {
            get
            {
                if (!isInit_expolre1) { isInit_expolre1 = true; _expolre1 = GetIntList2("expolre1"); }
                return _expolre1;
            }
        }

        /// <summary> 探索事件2  </summary>
        private bool isInit_expolre2;
        private List<List<int>> _expolre2;
        public List<List<int>> expolre2
        {
            get
            {
                if (!isInit_expolre2) { isInit_expolre2 = true; _expolre2 = GetIntList2("expolre2"); }
                return _expolre2;
            }
        }

        /// <summary> 探索事件3  </summary>
        private bool isInit_expolre3;
        private List<List<int>> _expolre3;
        public List<List<int>> expolre3
        {
            get
            {
                if (!isInit_expolre3) { isInit_expolre3 = true; _expolre3 = GetIntList2("expolre3"); }
                return _expolre3;
            }
        }

        /// <summary> 每日最大重生次数  </summary>
        private bool isInit_reborntime;
        private int _reborntime;
        public int reborntime
        {
            get
            {
                if (!isInit_reborntime) { isInit_reborntime = true; _reborntime = GetInt("reborntime"); }
                return _reborntime;
            }
        }

        /// <summary> 探索事件标题  </summary>
        private bool isInit_titles;
        private List<int> _titles;
        public List<int> titles
        {
            get
            {
                if (!isInit_titles) { isInit_titles = true; _titles = GetIntList("titles"); }
                return _titles;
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
