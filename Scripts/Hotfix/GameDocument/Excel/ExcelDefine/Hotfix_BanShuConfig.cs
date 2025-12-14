using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_BanShuConfig : HotfixConfigBase
    {
        /// <summary> 抽卡次数限制  </summary>
        private bool isInit_drawcardlimit;
        private int _drawcardlimit;
        public int drawcardlimit
        {
            get
            {
                if (!isInit_drawcardlimit) { isInit_drawcardlimit = true; _drawcardlimit = GetInt("drawcardlimit"); }
                return _drawcardlimit;
            }
        }

        /// <summary> 远古祭坛次数  </summary>
        private bool isInit_altarlimit;
        private int _altarlimit;
        public int altarlimit
        {
            get
            {
                if (!isInit_altarlimit) { isInit_altarlimit = true; _altarlimit = GetInt("altarlimit"); }
                return _altarlimit;
            }
        }

        /// <summary> 觉醒次数  </summary>
        private bool isInit_awakenlimit;
        private int _awakenlimit;
        public int awakenlimit
        {
            get
            {
                if (!isInit_awakenlimit) { isInit_awakenlimit = true; _awakenlimit = GetInt("awakenlimit"); }
                return _awakenlimit;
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
