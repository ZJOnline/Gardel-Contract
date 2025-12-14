using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetRuneUpConsume : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
        private bool isInit_key;
        private int _key;
        public int key
        {
            get
            {
                if (!isInit_key) { isInit_key = true; _key = GetInt("key"); }
                return _key;
            }
        }

        /// <summary> 符文id  </summary>
        private bool isInit_runeid;
        private int _runeid;
        public int runeid
        {
            get
            {
                if (!isInit_runeid) { isInit_runeid = true; _runeid = GetInt("runeid"); }
                return _runeid;
            }
        }

        /// <summary> 符文等级  </summary>
        private bool isInit_runelvl;
        private int _runelvl;
        public int runelvl
        {
            get
            {
                if (!isInit_runelvl) { isInit_runelvl = true; _runelvl = GetInt("runelvl"); }
                return _runelvl;
            }
        }

        /// <summary> 升级消耗  </summary>
        private bool isInit_consume;
        private List<int> _consume;
        public List<int> consume
        {
            get
            {
                if (!isInit_consume) { isInit_consume = true; _consume = GetIntList("consume"); }
                return _consume;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "key":
					return key;
				default:
					return null;
			}
		}
    }
}
