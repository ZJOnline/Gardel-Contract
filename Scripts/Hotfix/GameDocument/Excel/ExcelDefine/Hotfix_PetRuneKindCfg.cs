using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetRuneKindCfg : HotfixConfigBase
    {
        /// <summary> 符文种类 * </summary>
        private bool isInit_runekind;
        private int _runekind;
        public int runekind
        {
            get
            {
                if (!isInit_runekind) { isInit_runekind = true; _runekind = GetInt("runekind"); }
                return _runekind;
            }
        }

        /// <summary> 符文套装id  </summary>
        private bool isInit_suitids;
        private List<int> _suitids;
        public List<int> suitids
        {
            get
            {
                if (!isInit_suitids) { isInit_suitids = true; _suitids = GetIntList("suitids"); }
                return _suitids;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "runekind":
					return runekind;
				default:
					return null;
			}
		}
    }
}
