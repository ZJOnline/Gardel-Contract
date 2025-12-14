using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_NewForeignInvasionConfig : HotfixConfigBase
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

        /// <summary> 排行榜刷新间隔  </summary>
        private bool isInit_rankingrefreshinterval;
        private int _rankingrefreshinterval;
        public int rankingrefreshinterval
        {
            get
            {
                if (!isInit_rankingrefreshinterval) { isInit_rankingrefreshinterval = true; _rankingrefreshinterval = GetInt("rankingrefreshinterval"); }
                return _rankingrefreshinterval;
            }
        }

        /// <summary> 恢复消耗  </summary>
        private bool isInit_restoreconsume;
        private List<List<int>> _restoreconsume;
        public List<List<int>> restoreconsume
        {
            get
            {
                if (!isInit_restoreconsume) { isInit_restoreconsume = true; _restoreconsume = GetIntList2("restoreconsume"); }
                return _restoreconsume;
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
