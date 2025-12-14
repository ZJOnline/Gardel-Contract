using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_NewbeeConfig : HotfixConfigBase
    {
        /// <summary> 引导步骤 * </summary>
        private bool isInit_step;
        private int _step;
        public int step
        {
            get
            {
                if (!isInit_step) { isInit_step = true; _step = GetInt("step"); }
                return _step;
            }
        }

        /// <summary> 是否是起头引导步骤  </summary>
        private bool isInit_isheadstep;
        private bool _isheadstep;
        public bool isheadstep
        {
            get
            {
                if (!isInit_isheadstep) { isInit_isheadstep = true; _isheadstep = GetBool("isheadstep"); }
                return _isheadstep;
            }
        }

        /// <summary> 引导Prefab  </summary>
        private bool isInit_prefabname;
        private string _prefabname;
        public string prefabname
        {
            get
            {
                if (!isInit_prefabname) { isInit_prefabname = true; _prefabname = GetString("prefabname"); }
                return _prefabname;
            }
        }

        /// <summary> 引导步骤后置 -1表示已完结  </summary>
        private bool isInit_nextstep;
        private int _nextstep;
        public int nextstep
        {
            get
            {
                if (!isInit_nextstep) { isInit_nextstep = true; _nextstep = GetInt("nextstep"); }
                return _nextstep;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "step":
					return step;
				default:
					return null;
			}
		}
    }
}
