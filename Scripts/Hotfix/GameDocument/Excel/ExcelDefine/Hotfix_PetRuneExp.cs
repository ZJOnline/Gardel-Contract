using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PetRuneExp : HotfixConfigBase
    {
        /// <summary> 等级  </summary>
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

        /// <summary> 符文部位  </summary>
        private bool isInit_runetype;
        private int _runetype;
        public int runetype
        {
            get
            {
                if (!isInit_runetype) { isInit_runetype = true; _runetype = GetInt("runetype"); }
                return _runetype;
            }
        }

        /// <summary> 下级需求经验  </summary>
        private bool isInit_nextlvlexp;
        private int _nextlvlexp;
        public int nextlvlexp
        {
            get
            {
                if (!isInit_nextlvlexp) { isInit_nextlvlexp = true; _nextlvlexp = GetInt("nextlvlexp"); }
                return _nextlvlexp;
            }
        }

        /// <summary> 累计经验  </summary>
        private bool isInit_accumexp;
        private int _accumexp;
        public int accumexp
        {
            get
            {
                if (!isInit_accumexp) { isInit_accumexp = true; _accumexp = GetInt("accumexp"); }
                return _accumexp;
            }
        }

        /// <summary> 新增词条  </summary>
        private bool isInit_newproperties;
        private int _newproperties;
        public int newproperties
        {
            get
            {
                if (!isInit_newproperties) { isInit_newproperties = true; _newproperties = GetInt("newproperties"); }
                return _newproperties;
            }
        }

        /// <summary> 稀有度  </summary>
        private bool isInit_rarity;
        private int _rarity;
        public int rarity
        {
            get
            {
                if (!isInit_rarity) { isInit_rarity = true; _rarity = GetInt("rarity"); }
                return _rarity;
            }
        }

        /// <summary> 符文对应基础属性  </summary>
        private bool isInit_baseproperties;
        private List<List<int>> _baseproperties;
        public List<List<int>> baseproperties
        {
            get
            {
                if (!isInit_baseproperties) { isInit_baseproperties = true; _baseproperties = GetIntList2("baseproperties"); }
                return _baseproperties;
            }
        }

        /// <summary> 符文副属性  </summary>
        private bool isInit_exbaseproperties;
        private List<List<int>> _exbaseproperties;
        public List<List<int>> exbaseproperties
        {
            get
            {
                if (!isInit_exbaseproperties) { isInit_exbaseproperties = true; _exbaseproperties = GetIntList2("exbaseproperties"); }
                return _exbaseproperties;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
