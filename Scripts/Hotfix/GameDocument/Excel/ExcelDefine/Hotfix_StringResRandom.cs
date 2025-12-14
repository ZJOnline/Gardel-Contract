using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_StringResRandom : HotfixConfigBase
    {
        /// <summary> 随机组ID * </summary>
        private bool isInit_groupid;
        private int _groupid;
        public int groupid
        {
            get
            {
                if (!isInit_groupid) { isInit_groupid = true; _groupid = GetInt("groupid"); }
                return _groupid;
            }
        }

        /// <summary> 随机字符串ID集合  </summary>
        private bool isInit_randomstring;
        private List<int> _randomstring;
        public List<int> randomstring
        {
            get
            {
                if (!isInit_randomstring) { isInit_randomstring = true; _randomstring = GetIntList("randomstring"); }
                return _randomstring;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "groupid":
					return groupid;
				default:
					return null;
			}
		}
    }
}
