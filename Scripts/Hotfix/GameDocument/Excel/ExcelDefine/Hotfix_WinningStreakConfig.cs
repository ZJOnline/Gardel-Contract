using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_WinningStreakConfig : HotfixConfigBase
    {
        /// <summary> 获胜数量 * </summary>
        private bool isInit_wincount;
        private int _wincount;
        public int wincount
        {
            get
            {
                if (!isInit_wincount) { isInit_wincount = true; _wincount = GetInt("wincount"); }
                return _wincount;
            }
        }

        /// <summary> 连胜名字  </summary>
        private bool isInit_name;
        private int _name;
        public int name
        {
            get
            {
                if (!isInit_name) { isInit_name = true; _name = GetInt("name"); }
                return _name;
            }
        }

        /// <summary> 连胜图标  </summary>
        private bool isInit_icon;
        private string _icon;
        public string icon
        {
            get
            {
                if (!isInit_icon) { isInit_icon = true; _icon = GetString("icon"); }
                return _icon;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "wincount":
					return wincount;
				default:
					return null;
			}
		}
    }
}
