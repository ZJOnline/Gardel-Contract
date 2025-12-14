using System.Collections.Generic;
using FightLogic_Model.Scripts.Core.Math.FixedPoint;

namespace HotfixExcel
{
    public class Hotfix_OfferReward : HotfixConfigBase
    {
        /// <summary> 品质3蓝 5紫 7橙 9红 * </summary>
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

        /// <summary> 可选boss组(Boss组ID,权重)  </summary>
        private bool isInit_boss;
        private List<List<int>> _boss;
        public List<List<int>> boss
        {
            get
            {
                if (!isInit_boss) { isInit_boss = true; _boss = GetIntList2("boss"); }
                return _boss;
            }
        }

        /// <summary> 推荐阵容  </summary>
        private bool isInit_recommendsquad;
        private List<List<int>> _recommendsquad;
        public List<List<int>> recommendsquad
        {
            get
            {
                if (!isInit_recommendsquad) { isInit_recommendsquad = true; _recommendsquad = GetIntList2("recommendsquad"); }
                return _recommendsquad;
            }
        }

        /// <summary> 持续时间(分)  </summary>
        private bool isInit_time;
        private int _time;
        public int time
        {
            get
            {
                if (!isInit_time) { isInit_time = true; _time = GetInt("time"); }
                return _time;
            }
        }

        /// <summary> 碎片可选奖励  </summary>
        private bool isInit_petreward;
        private List<List<int>> _petreward;
        public List<List<int>> petreward
        {
            get
            {
                if (!isInit_petreward) { isInit_petreward = true; _petreward = GetIntList2("petreward"); }
                return _petreward;
            }
        }

        /// <summary> 符文可选奖励  </summary>
        private bool isInit_runereward;
        private List<List<int>> _runereward;
        public List<List<int>> runereward
        {
            get
            {
                if (!isInit_runereward) { isInit_runereward = true; _runereward = GetIntList2("runereward"); }
                return _runereward;
            }
        }

        /// <summary> 宝石可选奖励  </summary>
        private bool isInit_gemreward;
        private List<List<int>> _gemreward;
        public List<List<int>> gemreward
        {
            get
            {
                if (!isInit_gemreward) { isInit_gemreward = true; _gemreward = GetIntList2("gemreward"); }
                return _gemreward;
            }
        }

        /// <summary> 其他可选奖励  </summary>
        private bool isInit_otherreward;
        private List<List<int>> _otherreward;
        public List<List<int>> otherreward
        {
            get
            {
                if (!isInit_otherreward) { isInit_otherreward = true; _otherreward = GetIntList2("otherreward"); }
                return _otherreward;
            }
        }

        /// <summary> 发布消耗  </summary>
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

        /// <summary> 接受消耗  </summary>
        private bool isInit_acceptconsume;
        private List<int> _acceptconsume;
        public List<int> acceptconsume
        {
            get
            {
                if (!isInit_acceptconsume) { isInit_acceptconsume = true; _acceptconsume = GetIntList("acceptconsume"); }
                return _acceptconsume;
            }
        }

        /// <summary> 挑战者奖励(只有两个)  </summary>
        private bool isInit_acceptreward;
        private List<List<int>> _acceptreward;
        public List<List<int>> acceptreward
        {
            get
            {
                if (!isInit_acceptreward) { isInit_acceptreward = true; _acceptreward = GetIntList2("acceptreward"); }
                return _acceptreward;
            }
        }

        /// <summary> 发布者奖励选择（悬赏界面预览，6个）  </summary>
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
