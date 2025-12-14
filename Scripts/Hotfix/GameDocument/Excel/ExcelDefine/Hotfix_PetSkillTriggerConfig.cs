using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetSkillTriggerConfig : HotfixConfigBase
    {
        /// <summary> 技能触发器id * </summary>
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

        /// <summary> 触发概率  </summary>
        private bool isInit_odds;
        private int _odds;
        public int odds
        {
            get
            {
                if (!isInit_odds) { isInit_odds = true; _odds = GetInt("odds"); }
                return _odds;
            }
        }

        /// <summary> 最大触发次数  </summary>
        private bool isInit_maxtimes;
        private int _maxtimes;
        public int maxtimes
        {
            get
            {
                if (!isInit_maxtimes) { isInit_maxtimes = true; _maxtimes = GetInt("maxtimes"); }
                return _maxtimes;
            }
        }

        /// <summary> 触发冷却  </summary>
        private bool isInit_cd;
        private float _cd;
        public float cd
        {
            get
            {
                if (!isInit_cd) { isInit_cd = true; _cd = GetFloat("cd"); }
                return _cd;
            }
        }

        /// <summary> 触发条件  </summary>
        private bool isInit_condition;
        private List<int> _condition;
        public List<int> condition
        {
            get
            {
                if (!isInit_condition) { isInit_condition = true; _condition = GetIntList("condition"); }
                return _condition;
            }
        }

        /// <summary> 触发效果类型  </summary>
        private bool isInit_triggertype;
        private int _triggertype;
        public int triggertype
        {
            get
            {
                if (!isInit_triggertype) { isInit_triggertype = true; _triggertype = GetInt("triggertype"); }
                return _triggertype;
            }
        }

        /// <summary> 触发效果参数  </summary>
        private bool isInit_triggerparam;
        private List<List<float>> _triggerparam;
        public List<List<float>> triggerparam
        {
            get
            {
                if (!isInit_triggerparam) { isInit_triggerparam = true; _triggerparam = GetFloatList2("triggerparam"); }
                return _triggerparam;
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
