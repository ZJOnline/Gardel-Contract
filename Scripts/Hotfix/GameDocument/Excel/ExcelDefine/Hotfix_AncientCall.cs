using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_AncientCall : HotfixConfigBase
    {
        /// <summary> 奖励品质  </summary>
        private bool isInit_quality;
        private int _quality;
        public int quality
        {
            get
            {
                if (!isInit_quality) { isInit_quality = true; _quality = GetInt("quality"); }
                return _quality;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				default:
					return null;
			}
		}
    }
}
