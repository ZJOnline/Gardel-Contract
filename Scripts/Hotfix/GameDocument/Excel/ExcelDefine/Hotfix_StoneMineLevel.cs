using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_StoneMineLevel : HotfixConfigBase
    {
        /// <summary> level * </summary>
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

        /// <summary> 提升效率(千分之)  </summary>
        private bool isInit_improveefficiency;
        private List<List<int>> _improveefficiency;
        public List<List<int>> improveefficiency
        {
            get
            {
                if (!isInit_improveefficiency) { isInit_improveefficiency = true; _improveefficiency = GetIntList2("improveefficiency"); }
                return _improveefficiency;
            }
        }

        /// <summary> 升级消耗  </summary>
        private bool isInit_upconsume;
        private List<List<int>> _upconsume;
        public List<List<int>> upconsume
        {
            get
            {
                if (!isInit_upconsume) { isInit_upconsume = true; _upconsume = GetIntList2("upconsume"); }
                return _upconsume;
            }
        }

        /// <summary> 生产次数上限  </summary>
        private bool isInit_producetime;
        private List<List<int>> _producetime;
        public List<List<int>> producetime
        {
            get
            {
                if (!isInit_producetime) { isInit_producetime = true; _producetime = GetIntList2("producetime"); }
                return _producetime;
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
