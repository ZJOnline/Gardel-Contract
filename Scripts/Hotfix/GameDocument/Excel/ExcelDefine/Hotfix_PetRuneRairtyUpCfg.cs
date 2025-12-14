using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetRuneRairtyUpCfg : HotfixConfigBase
    {
        /// <summary> id * </summary>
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

        /// <summary> 符文种类  </summary>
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

        /// <summary> 升级前的符文品质  </summary>
        private bool isInit_rairty;
        private int _rairty;
        public int rairty
        {
            get
            {
                if (!isInit_rairty) { isInit_rairty = true; _rairty = GetInt("rairty"); }
                return _rairty;
            }
        }

        /// <summary> 升级消耗  </summary>
        private bool isInit_consumes;
        private List<List<int>> _consumes;
        public List<List<int>> consumes
        {
            get
            {
                if (!isInit_consumes) { isInit_consumes = true; _consumes = GetIntList2("consumes"); }
                return _consumes;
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
