using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_LoadingSubStyle : HotfixConfigBase
    {
        /// <summary> 子类型 * </summary>
        private bool isInit_substyle;
        private int _substyle;
        public int substyle
        {
            get
            {
                if (!isInit_substyle) { isInit_substyle = true; _substyle = GetInt("substyle"); }
                return _substyle;
            }
        }

        /// <summary>
        ///随机loading背景图配置Id
        ///(LoadingBgRandom配置)
        /// </summary>
        private bool isInit_loadingbgrandomid;
        private int _loadingbgrandomid;
        public int loadingbgrandomid
        {
            get
            {
                if (!isInit_loadingbgrandomid) { isInit_loadingbgrandomid = true; _loadingbgrandomid = GetInt("loadingbgrandomid"); }
                return _loadingbgrandomid;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "substyle":
					return substyle;
				default:
					return null;
			}
		}
    }
}
