using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_GloryRoadConfig : HotfixConfigBase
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

        /// <summary> 红包掉落持续时间  </summary>
        private bool isInit_redbagdropduration;
        private int _redbagdropduration;
        public int redbagdropduration
        {
            get
            {
                if (!isInit_redbagdropduration) { isInit_redbagdropduration = true; _redbagdropduration = GetInt("redbagdropduration"); }
                return _redbagdropduration;
            }
        }

        /// <summary> 红包最大个数  </summary>
        private bool isInit_redbagmaxcount;
        private int _redbagmaxcount;
        public int redbagmaxcount
        {
            get
            {
                if (!isInit_redbagmaxcount) { isInit_redbagmaxcount = true; _redbagmaxcount = GetInt("redbagmaxcount"); }
                return _redbagmaxcount;
            }
        }

        /// <summary> 竞猜评论长度限制  </summary>
        private bool isInit_betflymsgmaxweight;
        private int _betflymsgmaxweight;
        public int betflymsgmaxweight
        {
            get
            {
                if (!isInit_betflymsgmaxweight) { isInit_betflymsgmaxweight = true; _betflymsgmaxweight = GetInt("betflymsgmaxweight"); }
                return _betflymsgmaxweight;
            }
        }

        /// <summary> 弹幕发送间隔时间  </summary>
        private bool isInit_commentsendinterval;
        private int _commentsendinterval;
        public int commentsendinterval
        {
            get
            {
                if (!isInit_commentsendinterval) { isInit_commentsendinterval = true; _commentsendinterval = GetInt("commentsendinterval"); }
                return _commentsendinterval;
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
