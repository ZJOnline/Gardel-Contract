using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistRankingCfg : HotfixConfigBase
    {
        /// <summary> 序号 * </summary>
        private bool isInit_type;
        private int _type;
        public int type
        {
            get
            {
                if (!isInit_type) { isInit_type = true; _type = GetInt("type"); }
                return _type;
            }
        }

        /// <summary> 排行榜名字  </summary>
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

        /// <summary> 数量单位名称  </summary>
        private bool isInit_numbername;
        private int _numbername;
        public int numbername
        {
            get
            {
                if (!isInit_numbername) { isInit_numbername = true; _numbername = GetInt("numbername"); }
                return _numbername;
            }
        }


		public override object GetKey(string keyName)
		{
			switch(keyName)
			{
				case "type":
					return type;
				default:
					return null;
			}
		}
    }
}
