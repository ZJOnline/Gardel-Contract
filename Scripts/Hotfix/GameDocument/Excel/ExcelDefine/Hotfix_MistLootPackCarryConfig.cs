using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_MistLootPackCarryConfig : HotfixConfigBase
    {
        /// <summary> ID * </summary>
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

        /// <summary> 奖励类型  </summary>
        private bool isInit_rewardtype;
        private int _rewardtype;
        public int rewardtype
        {
            get
            {
                if (!isInit_rewardtype) { isInit_rewardtype = true; _rewardtype = GetInt("rewardtype"); }
                return _rewardtype;
            }
        }

        /// <summary> 奖励id（item）  </summary>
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

        /// <summary> 每日获得上限(精炼石填-1,读PlayerLevel表的值,无限制填0)  </summary>
        private bool isInit_carrylimit;
        private List<List<int>> _carrylimit;
        public List<List<int>> carrylimit
        {
            get
            {
                if (!isInit_carrylimit) { isInit_carrylimit = true; _carrylimit = GetIntList2("carrylimit"); }
                return _carrylimit;
            }
        }

        /// <summary> 点金所需点金石数量  </summary>
        private bool isInit_needalchemynum;
        private List<int> _needalchemynum;
        public List<int> needalchemynum
        {
            get
            {
                if (!isInit_needalchemynum) { isInit_needalchemynum = true; _needalchemynum = GetIntList("needalchemynum"); }
                return _needalchemynum;
            }
        }

        /// <summary> 仅迷雾森林用  </summary>
        private bool isInit_onlyuseinmist;
        private bool _onlyuseinmist;
        public bool onlyuseinmist
        {
            get
            {
                if (!isInit_onlyuseinmist) { isInit_onlyuseinmist = true; _onlyuseinmist = GetBool("onlyuseinmist"); }
                return _onlyuseinmist;
            }
        }

        /// <summary> 掉落特效  </summary>
        private bool isInit_droprewardeffect;
        private string _droprewardeffect;
        public string droprewardeffect
        {
            get
            {
                if (!isInit_droprewardeffect) { isInit_droprewardeffect = true; _droprewardeffect = GetString("droprewardeffect"); }
                return _droprewardeffect;
            }
        }

        /// <summary> 掉落图片  </summary>
        private bool isInit_droprewardimg;
        private string _droprewardimg;
        public string droprewardimg
        {
            get
            {
                if (!isInit_droprewardimg) { isInit_droprewardimg = true; _droprewardimg = GetString("droprewardimg"); }
                return _droprewardimg;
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
