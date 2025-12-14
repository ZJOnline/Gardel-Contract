using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_LoadingBgRandom : HotfixConfigBase
    {
        /// <summary> Id * </summary>
        private bool isInit_id;
        private int _id;
        public int id
        {
            get
            {
                if (!isInit_id) { isInit_id = true; _id = GetInt("id"); }
                return _id;
            }
        }

        /// <summary> 随机图片  </summary>
        private bool isInit_loadingbg;
        private List<string> _loadingbg;
        public List<string> loadingbg
        {
            get
            {
                if (!isInit_loadingbg) { isInit_loadingbg = true; _loadingbg = GetStringList("loadingbg"); }
                return _loadingbg;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "id":
					return id;
				default:
					return null;
			}
		}
    }
}
