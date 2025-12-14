using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CpTeamCfg : HotfixConfigBase
    {
        /// <summary> 难度 * </summary>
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

        /// <summary> 难度分数  </summary>
        private bool isInit_diffcultscore;
        private List<List<int>> _diffcultscore;
        public List<List<int>> diffcultscore
        {
            get
            {
                if (!isInit_diffcultscore) { isInit_diffcultscore = true; _diffcultscore = GetIntList2("diffcultscore"); }
                return _diffcultscore;
            }
        }

        /// <summary> 每周免费次数  </summary>
        private bool isInit_freetimes;
        private int _freetimes;
        public int freetimes
        {
            get
            {
                if (!isInit_freetimes) { isInit_freetimes = true; _freetimes = GetInt("freetimes"); }
                return _freetimes;
            }
        }

        /// <summary> 购买复活消耗  </summary>
        private bool isInit_buyreviceconsume;
        private List<int> _buyreviceconsume;
        public List<int> buyreviceconsume
        {
            get
            {
                if (!isInit_buyreviceconsume) { isInit_buyreviceconsume = true; _buyreviceconsume = GetIntList("buyreviceconsume"); }
                return _buyreviceconsume;
            }
        }

        /// <summary> 购买每周玩法次数的消耗  </summary>
        private bool isInit_buygameplayconsume;
        private List<int> _buygameplayconsume;
        public List<int> buygameplayconsume
        {
            get
            {
                if (!isInit_buygameplayconsume) { isInit_buygameplayconsume = true; _buygameplayconsume = GetIntList("buygameplayconsume"); }
                return _buygameplayconsume;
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
