using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_RandomName : HotfixConfigBase
    {
        /// <summary> 位置 * </summary>
        private bool isInit_pos;
        private int _pos;
        public int pos
        {
            get
            {
                if (!isInit_pos) { isInit_pos = true; _pos = GetInt("pos"); }
                return _pos;
            }
        }

        /// <summary> 客户端名字字符串ID  </summary>
        private bool isInit_clientnamestrid;
        private List<int> _clientnamestrid;
        public List<int> clientnamestrid
        {
            get
            {
                if (!isInit_clientnamestrid) { isInit_clientnamestrid = true; _clientnamestrid = GetIntList("clientnamestrid"); }
                return _clientnamestrid;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "pos":
					return pos;
				default:
					return null;
			}
		}
    }
}
