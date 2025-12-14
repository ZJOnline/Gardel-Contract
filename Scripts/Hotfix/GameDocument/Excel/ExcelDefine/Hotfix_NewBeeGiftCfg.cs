using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_NewBeeGiftCfg : HotfixConfigBase
    {
        /// <summary> id * </summary>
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

        /// <summary> 标题  </summary>
        private bool isInit_titleicon;
        private string _titleicon;
        public string titleicon
        {
            get
            {
                if (!isInit_titleicon) { isInit_titleicon = true; _titleicon = GetString("titleicon"); }
                return _titleicon;
            }
        }

        /// <summary> 购买消耗  </summary>
        private bool isInit_consume;
        private List<int> _consume;
        public List<int> consume
        {
            get
            {
                if (!isInit_consume) { isInit_consume = true; _consume = GetIntList("consume"); }
                return _consume;
            }
        }

        /// <summary> 奖励  </summary>
        private bool isInit_reward;
        private List<List<int>> _reward;
        public List<List<int>> reward
        {
            get
            {
                if (!isInit_reward) { isInit_reward = true; _reward = GetIntList2("reward"); }
                return _reward;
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
