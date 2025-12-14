using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_LoadingBgTipConfig : HotfixConfigBase
    {
        /// <summary> 背景图 * </summary>
        private bool isInit_loadingbg;
        private string _loadingbg;
        public string loadingbg
        {
            get
            {
                if (!isInit_loadingbg) { isInit_loadingbg = true; _loadingbg = GetString("loadingbg"); }
                return _loadingbg;
            }
        }

        /// <summary> 随机Tips(为0表示不显示tips)  </summary>
        private bool isInit_randomtipsid;
        private int _randomtipsid;
        public int randomtipsid
        {
            get
            {
                if (!isInit_randomtipsid) { isInit_randomtipsid = true; _randomtipsid = GetInt("randomtipsid"); }
                return _randomtipsid;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "loadingbg":
					return loadingbg;
				default:
					return null;
			}
		}
    }
}
