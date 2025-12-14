using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PatrolBuffDetail : HotfixConfigBase
    {
        /// <summary> 对应战斗buffConfig * </summary>
        private bool isInit_buffid;
        private int _buffid;
        public int buffid
        {
            get
            {
                if (!isInit_buffid) { isInit_buffid = true; _buffid = GetInt("buffid"); }
                return _buffid;
            }
        }

        /// <summary> 己方/敌方效果  </summary>
        private bool isInit_buffcamp;
        private int _buffcamp;
        public int buffcamp
        {
            get
            {
                if (!isInit_buffcamp) { isInit_buffcamp = true; _buffcamp = GetInt("buffcamp"); }
                return _buffcamp;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "buffid":
					return buffid;
				default:
					return null;
			}
		}
    }
}
