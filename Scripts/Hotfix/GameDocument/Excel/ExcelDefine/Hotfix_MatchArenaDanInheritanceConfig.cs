using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MatchArenaDanInheritanceConfig : HotfixConfigBase
    {
        /// <summary> 编号 * </summary>
        private bool isInit_curdan;
        private int _curdan;
        public int curdan
        {
            get
            {
                if (!isInit_curdan) { isInit_curdan = true; _curdan = GetInt("curdan"); }
                return _curdan;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "curdan":
					return curdan;
				default:
					return null;
			}
		}
    }
}
