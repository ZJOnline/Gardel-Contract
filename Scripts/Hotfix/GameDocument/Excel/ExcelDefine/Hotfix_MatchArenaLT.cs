using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MatchArenaLT : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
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

        /// <summary> 连胜BUFF  </summary>
        private bool isInit_winbuff;
        private List<int> _winbuff;
        public List<int> winbuff
        {
            get
            {
                if (!isInit_winbuff) { isInit_winbuff = true; _winbuff = GetIntList("winbuff"); }
                return _winbuff;
            }
        }

        /// <summary> 任务Id  </summary>
        private bool isInit_missionlist;
        private List<int> _missionlist;
        public List<int> missionlist
        {
            get
            {
                if (!isInit_missionlist) { isInit_missionlist = true; _missionlist = GetIntList("missionlist"); }
                return _missionlist;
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
