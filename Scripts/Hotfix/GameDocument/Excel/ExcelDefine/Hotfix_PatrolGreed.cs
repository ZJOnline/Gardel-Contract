using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PatrolGreed : HotfixConfigBase
    {
        /// <summary> 贪婪值 * </summary>
        private bool isInit_greed;
        private int _greed;
        public int greed
        {
            get
            {
                if (!isInit_greed) { isInit_greed = true; _greed = GetInt("greed"); }
                return _greed;
            }
        }

        /// <summary> 收益提升*1000  </summary>
        private bool isInit_earn;
        private int _earn;
        public int earn
        {
            get
            {
                if (!isInit_earn) { isInit_earn = true; _earn = GetInt("earn"); }
                return _earn;
            }
        }

        /// <summary> 怪物增强buffId  </summary>
        private bool isInit_strengthen;
        private int _strengthen;
        public int strengthen
        {
            get
            {
                if (!isInit_strengthen) { isInit_strengthen = true; _strengthen = GetInt("strengthen"); }
                return _strengthen;
            }
        }

        /// <summary> 难度  </summary>
        private bool isInit_difficulty;
        private int _difficulty;
        public int difficulty
        {
            get
            {
                if (!isInit_difficulty) { isInit_difficulty = true; _difficulty = GetInt("difficulty"); }
                return _difficulty;
            }
        }

        /// <summary> 千分比战力加成  </summary>
        private bool isInit_abilityaddtion;
        private int _abilityaddtion;
        public int abilityaddtion
        {
            get
            {
                if (!isInit_abilityaddtion) { isInit_abilityaddtion = true; _abilityaddtion = GetInt("abilityaddtion"); }
                return _abilityaddtion;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "greed":
					return greed;
				default:
					return null;
			}
		}
    }
}
