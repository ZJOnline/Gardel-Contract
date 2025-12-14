using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_ActivityBossConfig : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 战斗id  </summary>
        private bool isInit_fightmakeid;
        private int _fightmakeid;
        public int fightmakeid
        {
            get
            {
                if (!isInit_fightmakeid) { isInit_fightmakeid = true; _fightmakeid = GetInt("fightmakeid"); }
                return _fightmakeid;
            }
        }

        /// <summary> 可挑战次数  </summary>
        private bool isInit_times;
        private int _times;
        public int times
        {
            get
            {
                if (!isInit_times) { isInit_times = true; _times = GetInt("times"); }
                return _times;
            }
        }

        /// <summary> 购买消耗  </summary>
        private bool isInit_buyprice;
        private List<int> _buyprice;
        public List<int> buyprice
        {
            get
            {
                if (!isInit_buyprice) { isInit_buyprice = true; _buyprice = GetIntList("buyprice"); }
                return _buyprice;
            }
        }

        /// <summary> 开放等级  </summary>
        private bool isInit_unlocklevel;
        private int _unlocklevel;
        public int unlocklevel
        {
            get
            {
                if (!isInit_unlocklevel) { isInit_unlocklevel = true; _unlocklevel = GetInt("unlocklevel"); }
                return _unlocklevel;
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
