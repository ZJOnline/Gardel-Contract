using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_FightEffectSkin : HotfixConfigBase
    {
        /// <summary> 特效名 * </summary>
        private bool isInit_effectname;
        private string _effectname;
        public string effectname
        {
            get
            {
                if (!isInit_effectname) { isInit_effectname = true; _effectname = GetString("effectname"); }
                return _effectname;
            }
        }

        /// <summary> 特效皮肤后缀  </summary>
        private bool isInit_postfix;
        private List<int> _postfix;
        public List<int> postfix
        {
            get
            {
                if (!isInit_postfix) { isInit_postfix = true; _postfix = GetIntList("postfix"); }
                return _postfix;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "effectname":
					return effectname;
				default:
					return null;
			}
		}
    }
}
