using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistCommonConfig : HotfixConfigBase
    {
        /// <summary> 层数 * </summary>
        private bool isInit_mistlevel;
        private int _mistlevel;
        public int mistlevel
        {
            get
            {
                if (!isInit_mistlevel) { isInit_mistlevel = true; _mistlevel = GetInt("mistlevel"); }
                return _mistlevel;
            }
        }

        /// <summary> 玩家等级区间  </summary>
        private bool isInit_entrancelevelsection;
        private List<int> _entrancelevelsection;
        public List<int> entrancelevelsection
        {
            get
            {
                if (!isInit_entrancelevelsection) { isInit_entrancelevelsection = true; _entrancelevelsection = GetIntList("entrancelevelsection"); }
                return _entrancelevelsection;
            }
        }

        /// <summary> 修正等级  </summary>
        private bool isInit_reviselevel;
        private int _reviselevel;
        public int reviselevel
        {
            get
            {
                if (!isInit_reviselevel) { isInit_reviselevel = true; _reviselevel = GetInt("reviselevel"); }
                return _reviselevel;
            }
        }

        /// <summary> boss活动排名奖励  </summary>
        private bool isInit_bossactivityrankreward;
        private List<List<int>> _bossactivityrankreward;
        public List<List<int>> bossactivityrankreward
        {
            get
            {
                if (!isInit_bossactivityrankreward) { isInit_bossactivityrankreward = true; _bossactivityrankreward = GetIntList2("bossactivityrankreward"); }
                return _bossactivityrankreward;
            }
        }

        /// <summary> 点金台配置  </summary>
        private bool isInit_alchemylist;
        private List<int> _alchemylist;
        public List<int> alchemylist
        {
            get
            {
                if (!isInit_alchemylist) { isInit_alchemylist = true; _alchemylist = GetIntList("alchemylist"); }
                return _alchemylist;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "mistlevel":
					return mistlevel;
				default:
					return null;
			}
		}
    }
}
