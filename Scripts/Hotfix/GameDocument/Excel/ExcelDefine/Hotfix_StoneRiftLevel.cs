using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_StoneRiftLevel : HotfixConfigBase
    {
        /// <summary> 难度 * </summary>
        private bool isInit_level;
        private int _level;
        public int level
        {
            get
            {
                if (!isInit_level) { isInit_level = true; _level = GetInt("level"); }
                return _level;
            }
        }

        /// <summary> 升级到下一级经验  </summary>
        private bool isInit_upexp;
        private int _upexp;
        public int upexp
        {
            get
            {
                if (!isInit_upexp) { isInit_upexp = true; _upexp = GetInt("upexp"); }
                return _upexp;
            }
        }

        /// <summary> 货币A上限  </summary>
        private bool isInit_currencyamax;
        private int _currencyamax;
        public int currencyamax
        {
            get
            {
                if (!isInit_currencyamax) { isInit_currencyamax = true; _currencyamax = GetInt("currencyamax"); }
                return _currencyamax;
            }
        }

        /// <summary> 解锁科技  </summary>
        private bool isInit_unlockscience;
        private List<int> _unlockscience;
        public List<int> unlockscience
        {
            get
            {
                if (!isInit_unlockscience) { isInit_unlockscience = true; _unlockscience = GetIntList("unlockscience"); }
                return _unlockscience;
            }
        }

        /// <summary> 产出提升  </summary>
        private bool isInit_outputup;
        private int _outputup;
        public int outputup
        {
            get
            {
                if (!isInit_outputup) { isInit_outputup = true; _outputup = GetInt("outputup"); }
                return _outputup;
            }
        }

        /// <summary> 催化消耗  </summary>
        private bool isInit_recoveryconsume;
        private List<int> _recoveryconsume;
        public List<int> recoveryconsume
        {
            get
            {
                if (!isInit_recoveryconsume) { isInit_recoveryconsume = true; _recoveryconsume = GetIntList("recoveryconsume"); }
                return _recoveryconsume;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "level":
					return level;
				default:
					return null;
			}
		}
    }
}
