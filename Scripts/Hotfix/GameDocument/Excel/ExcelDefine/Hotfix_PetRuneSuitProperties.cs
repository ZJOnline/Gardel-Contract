using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetRuneSuitProperties : HotfixConfigBase
    {
        /// <summary> 套装ID * </summary>
        private bool isInit_suitid;
        private int _suitid;
        public int suitid
        {
            get
            {
                if (!isInit_suitid) { isInit_suitid = true; _suitid = GetInt("suitid"); }
                return _suitid;
            }
        }

        /// <summary> 套装名  </summary>
        private bool isInit_suitname;
        private int _suitname;
        public int suitname
        {
            get
            {
                if (!isInit_suitname) { isInit_suitname = true; _suitname = GetInt("suitname"); }
                return _suitname;
            }
        }

        /// <summary> 套装品质  </summary>
        private bool isInit_suitrarity;
        private int _suitrarity;
        public int suitrarity
        {
            get
            {
                if (!isInit_suitrarity) { isInit_suitrarity = true; _suitrarity = GetInt("suitrarity"); }
                return _suitrarity;
            }
        }

        /// <summary> 套装属性  </summary>
        private bool isInit_suitproperties;
        private List<List<int>> _suitproperties;
        public List<List<int>> suitproperties
        {
            get
            {
                if (!isInit_suitproperties) { isInit_suitproperties = true; _suitproperties = GetIntList2("suitproperties"); }
                return _suitproperties;
            }
        }

        /// <summary> buffID  </summary>
        private bool isInit_buffid;
        private List<List<int>> _buffid;
        public List<List<int>> buffid
        {
            get
            {
                if (!isInit_buffid) { isInit_buffid = true; _buffid = GetIntList2("buffid"); }
                return _buffid;
            }
        }

        /// <summary> 战力加成  </summary>
        private bool isInit_fightadd;
        private List<List<int>> _fightadd;
        public List<List<int>> fightadd
        {
            get
            {
                if (!isInit_fightadd) { isInit_fightadd = true; _fightadd = GetIntList2("fightadd"); }
                return _fightadd;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "suitid":
					return suitid;
				default:
					return null;
			}
		}
    }
}
