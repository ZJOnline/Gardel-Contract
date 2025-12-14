using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistBox : HotfixConfigBase
    {
        /// <summary> 宝箱奖励Id * </summary>
        private bool isInit_rewardid;
        private int _rewardid;
        public int rewardid
        {
            get
            {
                if (!isInit_rewardid) { isInit_rewardid = true; _rewardid = GetInt("rewardid"); }
                return _rewardid;
            }
        }

        /// <summary> 宝箱名字  </summary>
        private bool isInit_boxname;
        private int _boxname;
        public int boxname
        {
            get
            {
                if (!isInit_boxname) { isInit_boxname = true; _boxname = GetInt("boxname"); }
                return _boxname;
            }
        }

        /// <summary> 宝箱地图资源  </summary>
        private bool isInit_boxeffectprefab;
        private string _boxeffectprefab;
        public string boxeffectprefab
        {
            get
            {
                if (!isInit_boxeffectprefab) { isInit_boxeffectprefab = true; _boxeffectprefab = GetString("boxeffectprefab"); }
                return _boxeffectprefab;
            }
        }

        /// <summary> 品质  </summary>
        private bool isInit_qualitylevel;
        private int _qualitylevel;
        public int qualitylevel
        {
            get
            {
                if (!isInit_qualitylevel) { isInit_qualitylevel = true; _qualitylevel = GetInt("qualitylevel"); }
                return _qualitylevel;
            }
        }

        /// <summary> 小地图显示图片  </summary>
        private bool isInit_miniicon;
        private string _miniicon;
        public string miniicon
        {
            get
            {
                if (!isInit_miniicon) { isInit_miniicon = true; _miniicon = GetString("miniicon"); }
                return _miniicon;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "rewardid":
					return rewardid;
				default:
					return null;
			}
		}
    }
}
