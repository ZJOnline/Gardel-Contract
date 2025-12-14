using System.Collections.Generic;
using ExcelModelBase;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace Excel
{
    public class CpTeamCfg : ConfigBase
    {
        /// <summary> 难度 * </summary>
        public int id;
        /// <summary> 难度分数  </summary>
        public List<List<int>> diffcultscore;
        /// <summary> 每周免费次数  </summary>
        public int freetimes;
        /// <summary> 购买复活消耗  </summary>
        public List<int> buyreviceconsume;
        /// <summary> 购买每周玩法次数的消耗  </summary>
        public List<int> buygameplayconsume;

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
