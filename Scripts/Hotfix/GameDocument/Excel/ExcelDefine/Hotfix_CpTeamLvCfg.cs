using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_CpTeamLvCfg : HotfixConfigBase
    {
        /// <summary> 等级区间id * </summary>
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

        /// <summary> 等级下限  </summary>
        private bool isInit_levell;
        private int _levell;
        public int levell
        {
            get
            {
                if (!isInit_levell) { isInit_levell = true; _levell = GetInt("levell"); }
                return _levell;
            }
        }

        /// <summary> 等级上限  </summary>
        private bool isInit_levelh;
        private int _levelh;
        public int levelh
        {
            get
            {
                if (!isInit_levelh) { isInit_levelh = true; _levelh = GetInt("levelh"); }
                return _levelh;
            }
        }

        /// <summary> 区间名字  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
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
