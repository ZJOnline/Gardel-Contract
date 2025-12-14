using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MatchArenaDanConfig : HotfixConfigBase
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

        /// <summary> 段位奖励  </summary>
        private bool isInit_danrewards;
        private List<List<int>> _danrewards;
        public List<List<int>> danrewards
        {
            get
            {
                if (!isInit_danrewards) { isInit_danrewards = true; _danrewards = GetIntList2("danrewards"); }
                return _danrewards;
            }
        }

        /// <summary> 段位  </summary>
        private bool isInit_danname;
        private int _danname;
        public int danname
        {
            get
            {
                if (!isInit_danname) { isInit_danname = true; _danname = GetInt("danname"); }
                return _danname;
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
