using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_PayRewardConfig : HotfixConfigBase
    {
        /// <summary> 主键 * </summary>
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

        /// <summary> 充值钻石要求  </summary>
        private bool isInit_diamondneed;
        private int _diamondneed;
        public int diamondneed
        {
            get
            {
                if (!isInit_diamondneed) { isInit_diamondneed = true; _diamondneed = GetInt("diamondneed"); }
                return _diamondneed;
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
